using System;
using Avalonia.Media;
using SkiaSharp;

namespace Avalonia.Skia;

internal sealed class SoftwareRasterCache : IDisposable
{
    private readonly record struct ShadowKey(SKRectI Shape, SKSizeI Size, SKPoint Radius, float Sigma, SKColor Color);

    private readonly record struct GradientKey(SKSizeI Size, SKPoint Start, SKPoint End, Color From, Color To);

    // Keep at most one 3 MiB background and four 1 MiB shadows per software target.
    private GradientKey _gradientKey;
    private SKImage? _gradient;
    private (ShadowKey Key, SKImage? Image)[]? _shadows;
    private int _next;

    public bool TryDrawGradient(SKCanvas canvas, Rect rect, ILinearGradientBrush brush, SKPaint paint)
    {
        // Moving a shader to a different origin can change the last bit of its interpolation.
        if (rect.X != 0 || rect.Y != 0 || rect.Width != (int)rect.Width || rect.Height != (int)rect.Height
            || rect.Width * rect.Height is < 4096 or > 1024 * 768
            || !canvas.TotalMatrix.IsIdentity || !canvas.IsClipRect)
        {
            return false;
        }

        if (brush.Transform != null || brush.RelativeTransform != null
            || brush.SpreadMethod != GradientSpreadMethod.Pad || paint.Color.Alpha != 255
            || brush.GradientStops is not [{ Offset: 0, Color: { A: 255 } from }, { Offset: 1, Color: { A: 255 } to }])
        {
            return false;
        }

        var start = brush.StartPoint.ToPixels(rect).ToSKPoint();
        var end = brush.EndPoint.ToPixels(rect).ToSKPoint();
        if (!float.IsFinite(end.X - start.X) || !float.IsFinite(end.Y - start.Y) || start == end)
        {
            return false;
        }

        var size = new SKSizeI((int)rect.Width, (int)rect.Height);
        var key = new GradientKey(size, start, end, from, to);
        if (_gradientKey != key)
        {
            _gradient?.Dispose();
            _gradient = null;
            _gradientKey = key;
            return false;
        }

        if (_gradient == null)
        {
            // A small dirty rectangle should never trigger a full background render.
            if (!canvas.DeviceClipBounds.Contains(SKRectI.Create(size)))
            {
                return false;
            }

            var info = new SKImageInfo(size.Width, size.Height, SKColorType.Bgra8888, SKAlphaType.Opaque);
            using var surface = SKSurface.Create(info);
            if (surface == null)
            {
                return false;
            }

            surface.Canvas.DrawRect(0, 0, size.Width, size.Height, paint);
            _gradient = surface.Snapshot();
        }

        canvas.DrawImage(_gradient, 0, 0);
        return true;
    }

    public bool TryDrawShadow(
        SKCanvas canvas, SKRect rect, SKRoundRect? rounded, SKPoint radius, float sigma, SKPaint paint)
    {
        var matrix = canvas.TotalMatrix;
        if (matrix != SKMatrix.CreateTranslation((int)matrix.TransX, (int)matrix.TransY)
            || rect.Left != (int)rect.Left || rect.Top != (int)rect.Top
            || rect.Right != (int)rect.Right || rect.Bottom != (int)rect.Bottom)
        {
            return false;
        }

        var x = (int)matrix.TransX;
        var y = (int)matrix.TransY;
        var shape = SKRectI.Round(rect);
        shape.Offset(x, y);
        var bounds = shape;
        var padding = (int)Math.Ceiling(3 * sigma);
        bounds.Inflate(padding, padding);
        bounds = SKRectI.Intersect(bounds, canvas.DeviceClipBounds);
        if (bounds.IsEmpty || (long)bounds.Width * bounds.Height > 256 * 1024)
        {
            return false;
        }

        // Skia can crop the blur input at the clip. Keep that crop relative to the shape.
        shape.Offset(-bounds.Left, -bounds.Top);
        var key = new ShadowKey(shape, bounds.Size, radius, sigma, paint.Color);
        _shadows ??= new (ShadowKey, SKImage?)[4];
        foreach (ref var entry in _shadows.AsSpan())
        {
            if (entry.Key != key)
            {
                continue;
            }

            if (entry.Image == null)
            {
                var info = new SKImageInfo(bounds.Width, bounds.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
                using var surface = SKSurface.Create(info);
                if (surface == null)
                {
                    return false;
                }

                var target = surface.Canvas;
                target.Clear(SKColors.Transparent);
                target.Translate(x - bounds.Left, y - bounds.Top);
                if (rounded == null)
                {
                    target.DrawRect(rect, paint);
                }
                else
                {
                    target.DrawRoundRect(rounded, paint);
                }

                entry.Image = surface.Snapshot();
            }

            canvas.DrawImage(entry.Image, bounds.Left - x, bounds.Top - y);
            return true;
        }

        // Defer rasterization until the second draw so continuously changing blurs pay no extra pass.
        _shadows[_next].Image?.Dispose();
        _shadows[_next] = (key, null);
        _next = (_next + 1) % _shadows.Length;
        return false;
    }

    public void Dispose()
    {
        _gradient?.Dispose();
        foreach (var entry in _shadows.AsSpan())
        {
            entry.Image?.Dispose();
        }
    }
}
