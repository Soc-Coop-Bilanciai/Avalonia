using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Avalonia.Logging;
using Avalonia.Platform;
using Avalonia.Platform.Surfaces;

namespace Avalonia.X11.XShm;

/// <summary>
/// Per-window XShm render target. Owns a small pool of reusable <see cref="X11ShmImage"/> buffers and
/// the in-flight counter used for backpressure. Completion events are routed back here by the shared
/// <see cref="X11DeferredDisplayDispatcher"/>.
/// </summary>
internal class X11ShmFramebufferRenderTarget : IFramebufferRenderTarget
{
    /// <summary>
    /// Maximum number of frames allowed to be in flight (submitted to the server, awaiting completion)
    /// before <see cref="Lock"/> blocks waiting for a slot to free up.
    /// </summary>
    private const int MaxInFlight = 2;

    public X11ShmFramebufferRenderTarget(IntPtr deferredDisplay, IntPtr windowXId, IntPtr visual, int depth,
        X11DeferredDisplayDispatcher dispatcher, bool usePartialPresentation)
    {
        _deferredDisplay = deferredDisplay;
        _windowXId = windowXId;
        _visual = visual;
        _depth = depth;
        _dispatcher = dispatcher;
        _usePartialPresentation = usePartialPresentation;
    }

    private readonly IntPtr _deferredDisplay;
    private readonly IntPtr _windowXId;
    private readonly IntPtr _visual;
    private readonly int _depth;
    private readonly X11DeferredDisplayDispatcher _dispatcher;
    private readonly bool _usePartialPresentation;

    private readonly Queue<X11ShmImage> _availableQueue = new();
    private PixelSize? _lastSize;
    private int _inFlight;
    private bool _isDisposed;
    private bool _needsFullPresentation;

    bool IFramebufferRenderTarget.SupportsPartialPresentation => _usePartialPresentation;

    public ILockedFramebuffer Lock(IRenderTarget.RenderTargetSceneInfo sceneInfo, out FramebufferLockProperties properties)
    {
        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this, "[X11ShmFramebufferRenderTarget] Lock");
        properties = default;

        // Attempt to handle any pending shm completion events
        _dispatcher.DrainPendingEvents();

        // Block until a free slot becomes available
        while (_inFlight >= MaxInFlight)
        {
            _dispatcher.DrainEventsBlockingAtMostOnce();
        }

        XLib.XGetGeometry(_deferredDisplay, _windowXId, out _, out _, out _, out var width, out var height,
            out _, out _);
        var size = new PixelSize(width, height);

        var image = GetOrCreateImage(size);
        return new X11ShmLockedFramebuffer(this, image);
    }

    private X11ShmImage GetOrCreateImage(PixelSize size)
    {
        if (_lastSize != size)
        {
            ClearAvailableQueue();
            _needsFullPresentation = true;
        }

        _lastSize = size;

        while (_availableQueue.TryDequeue(out var available))
        {
            if (available.Size == size)
            {
                Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this,
                    "[X11ShmFramebufferRenderTarget] Reuse X11ShmImage from available queue");
                return available;
            }

            available.Dispose();
        }

        return new X11ShmImage(size, _deferredDisplay, _visual, _depth);
    }

    /// <summary>
    /// Called when a frame has been submitted to the server (XShmPutImage). Increments the in-flight count.
    /// </summary>
    private void OnImageSubmitted()
    {
        _inFlight++;
        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this,
            "[X11ShmFramebufferRenderTarget] Submitted, InFlight={InFlight}", _inFlight);
    }

    /// <summary>
    /// Called when X server signals completion for one of our images.
    /// </summary>
    private void OnXShmCompletion(X11ShmImage image)
    {
        _inFlight--;
        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this,
            "[X11ShmFramebufferRenderTarget] Completion, InFlight={InFlight}", _inFlight);

        RecycleImage(image);
    }

    private void RecycleImage(X11ShmImage image)
    {
        // Drop buffers that no longer match the current size (or belong to a disposed target) instead of
        // returning them to the reuse pool.
        if (_isDisposed || image.Size != _lastSize)
        {
            image.Dispose();
            return;
        }

        _availableQueue.Enqueue(image);
    }

    private void ClearAvailableQueue()
    {
        while (_availableQueue.TryDequeue(out var image))
        {
            image.Dispose();
        }
    }

    public void Dispose()
    {
        Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this, "[X11ShmFramebufferRenderTarget] Dispose");
        _isDisposed = true;
        ClearAvailableQueue();
        // Images still in flight stay registered with the dispatcher and are disposed when their
        // completion is drained (see OnXShmCompletion).
    }

    private sealed class X11ShmLockedFramebuffer : ILockedFramebuffer, IPartialPresentationFeature
    {
        public X11ShmLockedFramebuffer(X11ShmFramebufferRenderTarget owner, X11ShmImage shmImage)
        {
            _owner = owner;
            _image = shmImage;
        }

        private readonly X11ShmFramebufferRenderTarget _owner;
        private readonly X11ShmImage _image;
        private bool _dirtyRectsSet;
        private bool _succeeded;
        private bool _disposed;

        public IntPtr Address => _image.ShmAddr;
        public PixelSize Size => _image.Size;
        public int RowBytes => _image.Size.Width * X11ShmImage.ByteSizeOfPixel;
        public Vector Dpi => new Vector(96, 96);
        public PixelFormat Format => PixelFormat.Bgra8888;
        public AlphaFormat AlphaFormat => AlphaFormat.Premul;

        public IPartialPresentationBuffer Buffer => _image;

        public void SetDirtyRects(ReadOnlySpan<PixelRect> frameDirtyRects, ReadOnlySpan<PixelRect> bufferDirtyRects)
        {
            _dirtyRectsSet = true;
            var rects = _image.PresentationRects;
            rects.Clear();
            var bounds = new PixelRect(Size);
            foreach (var rect in frameDirtyRects)
            {
                var clipped = rect.Intersect(bounds);
                if (clipped.Width > 0 && clipped.Height > 0)
                {
                    rects.Add(clipped);
                }
            }

            Logger.TryGet(LogEventLevel.Debug, LogArea.X11Platform)?.Log(this,
                "XShm damage: frame={Frame} buffer={Buffer}", frameDirtyRects.Length, bufferDirtyRects.Length);
        }

        public void Succeeded() => _succeeded = true;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            if (_owner._usePartialPresentation && !_succeeded)
            {
                _image.Dispose();
                return;
            }

            ReadOnlySpan<PixelRect> rects = _dirtyRectsSet && !_owner._needsFullPresentation
                ? CollectionsMarshal.AsSpan(_image.PresentationRects)
                : [new PixelRect(Size)];
            if (rects.IsEmpty)
            {
                _owner.RecycleImage(_image);
                return;
            }

            if (!_image.Put(_owner._windowXId, rects))
            {
                Logger.TryGet(LogEventLevel.Warning, LogArea.X11Platform)?.Log(this, "[X11ShmLockedFramebuffer] XShmPutImage failed, dropping image");
                _image.Dispose();
                if (_owner._usePartialPresentation)
                {
                    throw new RenderTargetCorruptedException("XShmPutImage failed during partial presentation.");
                }

                return;
            }

            _owner._needsFullPresentation = false;
            _owner._dispatcher.RegisterForShmCompletion(_image.ShmSeg, () => _owner.OnXShmCompletion(_image));
            _owner.OnImageSubmitted();
        }
    }
}
