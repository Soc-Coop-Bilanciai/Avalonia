using System;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Skia.Helpers;
using SkiaSharp;
using Xunit;

namespace Avalonia.Skia.UnitTests;

public class SoftwareRasterCacheTests : IDisposable
{
    private static readonly Vector Dpi = new(96, 96);
    private readonly SKBitmap _expected = new(400, 250, SKColorType.Bgra8888, SKAlphaType.Premul);
    private readonly SurfaceRenderTarget _target = new(new SurfaceRenderTarget.CreateInfo
    {
        Width = 400,
        Height = 250,
        Dpi = Dpi,
        Format = PixelFormat.Bgra8888
    });

    [Fact]
    public void Moving_Shadow_Matches_The_Uncached_Filter_Across_Clip_And_Opacity_Changes()
    {
        var shadow = new BoxShadow
        {
            Color = Color.FromArgb(197, 47, 108, 211),
            Blur = 4,
            OffsetY = 5
        };

        Check(0, 1);
        Check(12, 1);
        Check(0, 1, new Rect(237, 149, 49, 9));
        Check(0, 0.6);
        shadow.Blur = 12;
        Check(0, 0.6);
        shadow.Color = Colors.DarkRed;
        Check(0, 0.6);
        shadow.Spread = 2;
        Check(0.5, 1);

        void Check(double x, double opacity, Rect? clip = null)
        {
            CompareFrames(context =>
            {
                if (clip.HasValue)
                {
                    context.PushClip(clip.Value);
                }

                context.Transform = Matrix.CreateTranslation(x, 0);
                context.PushOpacity(opacity, null);
                context.DrawRectangle(null, null, new RoundedRect(new Rect(70, 44, 198, 108), 15),
                    new BoxShadows(shadow));
                context.PopOpacity();

                if (clip.HasValue)
                {
                    context.PopClip();
                }
            });
        }
    }

    [Fact]
    public void Gradient_Redraw_Tracks_Mutable_Stops_Direction_And_Opacity()
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = [new GradientStop(Colors.Aqua, 0), new GradientStop(Colors.DarkBlue, 1)]
        };
        var rect = new Rect(0, 0, 400, 250);
        void Draw(IDrawingContextImpl context) => context.DrawRectangle(brush, null, rect);

        CompareFrames(Draw);
        CompareFrames(context =>
        {
            context.PushClip(new Rect(3, 5, 160, 48));
            Draw(context);
            context.PopClip();
        });

        brush.GradientStops[0].Color = Colors.Red;
        CompareFrames(Draw);
        brush.EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative);
        CompareFrames(Draw);
        brush.Opacity = 0.6;
        CompareFrames(Draw);
        brush.Opacity = 1;
        brush.GradientStops[1].Offset = 0.7;
        CompareFrames(Draw);
    }

    private void CompareFrames(Action<IDrawingContextImpl> draw)
    {
        using var canvas = new SKCanvas(_expected);
        foreach (var background in new[] { Colors.Transparent, Colors.Coral, Color.FromArgb(97, 21, 71, 231) })
        {
            using (var reference = DrawingContextHelper.WrapSkiaCanvas(canvas, Dpi))
            {
                reference.Clear(background);
                draw(reference);
            }

            using (var actual = _target.CreateDrawingContext())
            {
                actual.Clear(background);
                draw(actual);
            }

            using var pixels = _target.Surface.PeekPixels();
            Assert.True(_expected.GetPixelSpan().SequenceEqual(pixels.GetPixelSpan()));
        }
    }

    public void Dispose()
    {
        _target.Dispose();
        _expected.Dispose();
    }
}
