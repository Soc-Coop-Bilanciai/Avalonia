using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Skia;
using SkiaSharp;

namespace Avalonia.Benchmarks.Rendering;

internal static class SoftwareRaster
{
    private static readonly LinearGradientBrush Linear = new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
        GradientStops = [new GradientStop(Color.Parse("#192940"), 0), new GradientStop(Color.Parse("#111D30"), 1)]
    };

    private static readonly RadialGradientBrush Radial = new()
    {
        GradientStops = [new GradientStop(Colors.Cyan, 0), new GradientStop(Colors.Transparent, 1)]
    };

    private static readonly BoxShadows Shadow = new(new BoxShadow
    {
        OffsetY = 5,
        Blur = 4,
        Color = Color.FromArgb(128, 0, 0, 0)
    });

    public static void Run()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        using var target = new SurfaceRenderTarget(new SurfaceRenderTarget.CreateInfo
        {
            Width = 1024,
            Height = 600,
            Dpi = new Vector(96, 96),
            Format = PixelFormat.Bgra8888
        });

        Console.WriteLine($"SkiaSharp {typeof(SKCanvas).Assembly.GetName().Version}, native {SkiaSharpVersion.Native}");
        Console.WriteLine("scene,frames,mean_ms,p50_ms,p95_ms,cpu_ms,bytes_per_frame,rss_mib,sha256");
        Measure("solid", (context, phase) => Cards(context, Brushes.SlateBlue, default, phase));
        Measure("gradient", (context, phase) => Cards(context, Linear, default, phase));
        Measure("shadow", (context, phase) => Cards(context, Brushes.SlateBlue, Shadow, phase));
        Measure("cards", (context, phase) => Cards(context, Linear, Shadow, phase));
        Measure("clipped", (context, phase) =>
        {
            context.PushClip(new Rect(160 + phase % 40, 100, 160, 48));
            Cards(context, Linear, Shadow, phase);
            context.PopClip();
        });
        Measure("bar", (context, phase) =>
        {
            var shadow = new BoxShadow { Blur = 12, Color = Color.FromArgb(170, 0, 0, 0) };
            context.DrawRectangle(Linear, null, new Rect(0, phase % 32, 1024, 60), new BoxShadows(shadow));
        });
        Measure("linear", (context, _) => context.DrawRectangle(Linear, null, new Rect(0, 0, 1024, 600)));
        Measure("radial", (context, _) => context.DrawRectangle(Radial, null, new Rect(0, 0, 1024, 600)));
        Measure("changing-blur", (context, phase) =>
        {
            var shadow = new BoxShadow { Blur = 4 + phase % 24, Color = Color.FromArgb(128, 0, 0, 0) };
            context.DrawRectangle(Linear, null, new RoundedRect(new Rect(192, 150, 640, 300), 16),
                new BoxShadows(shadow));
        });
        Measure("changing-gradient", (context, phase) =>
        {
            Linear.GradientStops[0].Color = Color.FromRgb((byte)(phase % 251), 41, 64);
            context.DrawRectangle(Linear, null, new Rect(0, 0, 1024, 600));
        });

        void Measure(string name, Action<IDrawingContextImpl, int> draw)
        {
            void Frame(int phase)
            {
                using var context = target.CreateDrawingContext();
                context.Clear(Color.FromRgb((byte)(phase % 251), 45, 93));
                draw(context, phase);
            }

            var timer = Stopwatch.StartNew();
            int warmup = 0;
            do
            {
                Frame(warmup++);
            }
            while (warmup < 8 || timer.ElapsedMilliseconds < 500);

            using var process = Process.GetCurrentProcess();
            var samples = new double[4096];
            var cpu = process.TotalProcessorTime;
            var allocated = GC.GetAllocatedBytesForCurrentThread();
            timer.Restart();
            int count = 0;
            do
            {
                var start = Stopwatch.GetTimestamp();
                Frame(count);
                samples[count++] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            }
            while (count < samples.Length && (count < 40 || timer.ElapsedMilliseconds < 1500));

            timer.Stop();
            var bytes = (GC.GetAllocatedBytesForCurrentThread() - allocated) / count;
            process.Refresh();
            var cpuMs = (process.TotalProcessorTime - cpu).TotalMilliseconds / count;
            var rss = process.WorkingSet64 / 1048576d;
            Array.Sort(samples, 0, count);

            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach (var phase in new[] { 0, 1, 13, 31, 64, 199 })
            {
                Frame(phase);
                using var pixels = target.Surface.PeekPixels();
                hash.AppendData(pixels.GetPixelSpan());
            }

            Console.WriteLine($"{name},{count},{timer.Elapsed.TotalMilliseconds / count:F3}," +
                $"{samples[count / 2]:F3},{samples[(int)(count * 0.95)]:F3},{cpuMs:F3},{bytes},{rss:F1}," +
                Convert.ToHexString(hash.GetHashAndReset()));
        }
    }

    private static void Cards(IDrawingContextImpl context, IBrush brush, BoxShadows shadows, int phase)
    {
        for (var i = 0; i < 12; i++)
        {
            var rect = new Rect(48 + i % 4 * 232, 60 + i / 4 * 160, 198, 108);
            context.DrawRectangle(brush, null, new RoundedRect(rect, 10), shadows);
            context.DrawRectangle(Brushes.Cyan, null, new Rect(rect.X + 12, rect.Y + 92, 40 + phase % 128, 3));
        }
    }
}
