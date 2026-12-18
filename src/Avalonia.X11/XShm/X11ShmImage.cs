using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Avalonia.Logging;
using Avalonia.Platform;
using System.Runtime.InteropServices;
using static Avalonia.X11.LibC;
using static Avalonia.X11.XLib;

namespace Avalonia.X11.XShm;

internal sealed unsafe class X11ShmImage : IDisposable, IPartialPresentationBuffer
{
    private readonly IntPtr _deferredDisplay;
    private XImage* _shmImage;
    private XShmSegmentInfo* _shmSegmentInfo;
    private readonly bool _removeOnDispose;
    private int _disposed;
    
    public X11ShmImage(PixelSize size, IntPtr deferredDisplay, IntPtr visual, int depth)
    {
        Debug.Assert(depth is 32, "The PixelFormat must be Bgra8888, so that the depth should be 32.");
        var mapLength = checked((nint)size.Width * ByteSizeOfPixel * size.Height);

        Size = size;
        _deferredDisplay = deferredDisplay;
        // The XShmSegmentInfo struct will be stored in XImage, and it must pin the address.
        _shmSegmentInfo = (XShmSegmentInfo*)Marshal.AllocHGlobal(Marshal.SizeOf<XShmSegmentInfo>());
        *_shmSegmentInfo = new XShmSegmentInfo { readOnly = 1 };

        const int ZPixmap = 2;
        _shmImage = XShmCreateImage(deferredDisplay, visual, (uint)depth, ZPixmap, IntPtr.Zero, _shmSegmentInfo,
            (uint)size.Width, (uint)size.Height);
        if (_shmImage == null)
        {
            Marshal.FreeHGlobal((IntPtr)_shmSegmentInfo);
            throw new InvalidOperationException("XShmCreateImage failed.");
        }

        const int ownerReadWrite = 0b110_000_000;
        var shmid = shmget(IPC_PRIVATE, mapLength, ownerReadWrite);
        _shmSegmentInfo->shmid = shmid;
        var shmaddr = shmid < 0 ? new IntPtr(-1) : shmat(shmid, IntPtr.Zero, 0);
        _shmSegmentInfo->shmaddr = shmaddr;
        if (shmaddr == new IntPtr(-1) || XShmAttach(deferredDisplay, _shmSegmentInfo) == 0)
        {
            if (shmaddr != new IntPtr(-1))
            {
                shmdt(shmaddr);
            }

            if (shmid >= 0)
            {
                shmctl(shmid, IPC_RMID, IntPtr.Zero);
            }

            XDestroyImage(_shmImage);
            Marshal.FreeHGlobal((IntPtr)_shmSegmentInfo);
            throw new InvalidOperationException("Failed to allocate or attach the XShm segment.");
        }

        _shmImage->data = shmaddr;
        // Wait for the server to attach before marking the segment for deletion on the last detach.
        XSync(deferredDisplay, false);
        _removeOnDispose = shmctl(shmid, IPC_RMID, IntPtr.Zero) != 0;
        if (_removeOnDispose)
        {
            Logger.TryGet(LogEventLevel.Warning, LogArea.X11Platform)?.Log(this,
                "Could not mark XShm segment for removal. Will retry on disposal.");
        }

        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this, "[X11ShmImage] CreateX11ShmImage Size={Size} shmid={Shmid:X} shmaddr={ShmAddr}", Size, shmid, shmaddr);
    }
    

    public IntPtr ShmAddr => _shmSegmentInfo->shmaddr;

    public const int ByteSizeOfPixel = 4;

    public PixelSize Size { get; }

    // The image is exclusively owned by its lock until submission, then by the X server until completion.
    public List<PixelRect> PresentationRects { get; } = new(1);

    public bool IsValid => _disposed == 0;

    public bool Equals(IPartialPresentationBuffer? other) => ReferenceEquals(this, other);

    public UIntPtr ShmSeg => _shmSegmentInfo->shmseg;

    /// <summary>
    /// Submits this image to the given window via XShmPutImage and requests a completion event. Returns
    /// false if the server rejected the request, in which case no completion event will be delivered.
    /// </summary>
    public bool Put(IntPtr windowXId, ReadOnlySpan<PixelRect> rects)
    {
        var gc = XCreateGC(_deferredDisplay, windowXId, 0, IntPtr.Zero);
        try
        {
            for (var i = 0; i < rects.Length; i++)
            {
                var rect = rects[i];
                // Requests on this connection are ordered. One completion fences all reads of this image.
                var status = XShmPutImage(_deferredDisplay, windowXId, gc, _shmImage,
                    rect.X, rect.Y, rect.X, rect.Y, (uint)rect.Width, (uint)rect.Height,
                    send_event: i == rects.Length - 1);
                if (status == 0)
                {
                    if (i > 0)
                    {
                        XSync(_deferredDisplay, false);
                    }

                    return false;
                }

                Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this, "XShmPutImage rect={Rect}", rect);
            }

            XFlush(_deferredDisplay);
            return true;
        }
        finally
        {
            XFreeGC(_deferredDisplay, gc);
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        XShmDetach(_deferredDisplay, _shmSegmentInfo);

        // XDestroyImage must not free a pointer returned by shmat.
        _shmImage->data = IntPtr.Zero;
        XDestroyImage(_shmImage);
        _shmImage = null;

        if (_removeOnDispose)
        {
            shmctl(_shmSegmentInfo->shmid, IPC_RMID, IntPtr.Zero);
        }

        shmdt(_shmSegmentInfo->shmaddr);

        Marshal.FreeHGlobal((IntPtr)_shmSegmentInfo);
        _shmSegmentInfo = null;

        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this, "[X11ShmImage] Dispose");
    }
}
