using System;
using System.Runtime.InteropServices;
using Avalonia.Platform;
using Avalonia.Platform.Surfaces;
using Xunit;

namespace Avalonia.Skia.UnitTests;

public class FramebufferFailureTests
{
    [Fact]
    public void Failed_Context_Creation_Releases_The_Framebuffer()
    {
        using var framebuffer = new TestFramebuffer(new PixelSize(0, 8));
        using var target = new FramebufferRenderTarget(framebuffer);
        Assert.Throws<ArgumentException>(() => target.CreateDrawingContext(default, out _));
        Assert.Equal(1, framebuffer.UnlockCount);
    }

    [Fact]
    public void Successful_Context_Owns_Exactly_One_Framebuffer_Unlock()
    {
        using var framebuffer = new TestFramebuffer(new PixelSize(8, 8));
        using var target = new FramebufferRenderTarget(framebuffer);
        using (target.CreateDrawingContext(default, out _))
            Assert.Equal(0, framebuffer.UnlockCount);
        Assert.Equal(1, framebuffer.UnlockCount);
    }

    [Fact]
    public void Failed_Context_Creation_Can_Be_Followed_By_Success_On_The_Same_Target()
    {
        using var framebuffer = new TestFramebuffer(new PixelSize(0, 8));
        using var target = new FramebufferRenderTarget(framebuffer);
        Assert.Throws<ArgumentException>(() => target.CreateDrawingContext(default, out _));
        Assert.Equal(1, framebuffer.UnlockCount);

        framebuffer.Size = new PixelSize(8, 8);
        using (var context = target.CreateDrawingContext(default, out _))
        {
            context.Clear(default);
            Assert.Equal(1, framebuffer.UnlockCount);
        }
        Assert.Equal(2, framebuffer.UnlockCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Partial_Presentation_Is_Exposed_Only_For_Opted_In_Framebuffers(bool enabled)
    {
        using var framebuffer = new TestFramebuffer(new PixelSize(8, 8)) { PartialPresentation = enabled };
        using var target = new FramebufferRenderTarget(framebuffer);

        Assert.Equal(enabled, target.Properties.SupportsPartialPresentation);

        using (var context = target.CreateDrawingContext(default, out _))
        {
            var feature = context.GetFeature<IPartialPresentationFeature>();
            if (enabled)
            {
                Assert.Same(framebuffer.LastLock, feature);
                feature!.Succeeded();
            }
            else
            {
                Assert.Null(feature);
            }
        }

        Assert.Equal(enabled, framebuffer.LastLock!.Completed);
        Assert.Equal(1, framebuffer.UnlockCount);
    }

    [Fact]
    public void Failed_Partial_Context_Does_Not_Mark_The_Lock_As_Completed()
    {
        using var framebuffer = new TestFramebuffer(new PixelSize(0, 8)) { PartialPresentation = true };
        using var target = new FramebufferRenderTarget(framebuffer);

        Assert.Throws<ArgumentException>(() => target.CreateDrawingContext(default, out _));

        Assert.False(framebuffer.LastLock!.Completed);
        Assert.Equal(1, framebuffer.UnlockCount);
    }

    private sealed class TestFramebufferLock(IntPtr address, PixelSize size, Action unlock)
        : LockedFramebuffer(address, size, 32, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul, unlock),
            IPartialPresentationFeature
    {
        public IPartialPresentationBuffer? Buffer => null;

        public bool Completed { get; private set; }

        public void SetDirtyRects(ReadOnlySpan<PixelRect> frameDirtyRects, ReadOnlySpan<PixelRect> bufferDirtyRects)
        {
        }

        public void Succeeded() => Completed = true;
    }

    private sealed class TestFramebuffer(PixelSize size) : IFramebufferPlatformSurface, IFramebufferRenderTarget
    {
        private GCHandle _pin = GCHandle.Alloc(new byte[256], GCHandleType.Pinned);

        public bool PartialPresentation { get; init; }

        bool IFramebufferRenderTarget.SupportsPartialPresentation => PartialPresentation;

        public TestFramebufferLock? LastLock { get; private set; }

        public bool RetainsFrameContents => true;

        public PixelSize Size { get; set; } = size;

        public int UnlockCount { get; private set; }

        public IFramebufferRenderTarget CreateFramebufferRenderTarget() => this;

        public ILockedFramebuffer Lock(IRenderTarget.RenderTargetSceneInfo sceneInfo, out FramebufferLockProperties properties)
        {
            properties = new FramebufferLockProperties(true);
            LastLock = new TestFramebufferLock(_pin.AddrOfPinnedObject(), Size, () => UnlockCount++);
            return LastLock;
        }

        public void Dispose() { if (_pin.IsAllocated) _pin.Free(); }
    }
}
