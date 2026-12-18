# Bilanciai desktop distribution for Avalonia 12.2.2

All **23 desktop packages at 12.2.2.1** were published on **2026-12-18**. The annotated tag [bilanciai/12.2.2.1](https://github.com/Soc-Coop-Bilanciai/Avalonia/tree/bilanciai/12.2.2.1) identifies the packaged commit `a5268be6498b1a967b0f1bf647295d8005a3d7ee`. An empty-cache restore from the corporate feed matched all 23 SHA-256 values. The local archive includes the 23 symbol packages. [Package inventory](bilanciai-releases/12.2.2.1.json) · [NuGet feed](https://artifacts.coopbilanciai.it/nuget/v3/index.json)

This release carries the [active patch series](BILANCIAI_PATCHES.md) from 12.2.1.3 onto official Avalonia 12.2.2. It includes the Avalonia-side raster optimizations and uses standard SkiaSharp packages. The [qualification record](BILANCIAI_QUALIFICATION.md) distinguishes results for this version from earlier measurements.

Revision **12.2.1.3** adds the per-target software raster cache for repeated shadows and opaque linear backgrounds and reads gradient stops in one pass. Eligible drawing contexts use it automatically. Avalonia.Skia declares SkiaSharp 3.119.4 as its minimum. Other dependencies can raise the resolved version. [Configuration and measurements](bilanciai-releases/12.2.1-software-raster.md)

Revision **12.2.1.2** adds partial presentation to the software XShm backend. On ARM64 weighing terminals, select `X11RenderingMode.Software` and set both `X11PlatformOptions.UseXShmFramebuffer` and `UsePartialPresentation` to true. Keep `UseRetainedFramebuffer = true` for the serial fallback. Applications that enable only XShm keep full-frame presentation. [Configuration and cb-next results](bilanciai-releases/12.2.1-xshm-dirty-rect.md)

## Build the desktop packages

Use a clean checkout with the pinned submodules, PowerShell 7 and the SDK from `global.json`. NUKE cleans build outputs and preserves prepared designer dependencies during the desktop build. By default the driver looks for Bun **1.3.4** in the NuGet cache. An existing Windows x64 executable can be supplied with `-BunExecutablePath` and is subject to the same SHA-256 check.

```powershell
git submodule update --init --recursive
$env:NUGET_PACKAGES = (dotnet nuget locals global-packages --list).Split(' ', 2)[1].Trim()
./build/Bilanciai/Pack.ps1
```

The driver uses the official Avalonia.Native **12.2.1** macOS dylib, checks its bytes in the final package, and validates source provenance and internal dependency versions. Only the NuGet version is overridden. Assembly identities, the DesignerSupport version, upstream SkiaSharp, HarfBuzzSharp and independently versioned dependencies follow the official release. The output is `artifacts/nuget`. [Distribution manifest](../build/Bilanciai/distribution.json) · [Build driver](../build/Bilanciai/Pack.ps1)

## Publish and verify

1. Use the generated `artifacts/nuget/bilanciai-release.json` to identify the exact package files and the packaged source (`forkCommit`). Compare the public API and identities of each `lib/` and `ref/` assembly with the matching official package. Preserve the packages, symbols and manifest together.
2. Tag `forkCommit` with the annotated `bilanciai/<four-part version>` tag and push the release branch and tag. Publish the inventory's `.nupkg` files to the corporate feed with `dotnet nuget push` and `--no-symbols`. For an interrupted upload, compare each existing package with its recorded SHA-256 before resuming.
3. Restore all inventory IDs at the exact version from the corporate source into an empty package cache with `--no-http-cache`. Check the 23 restored file hashes against the manifest. Commit that manifest under `docs/bilanciai-releases/<version>.json` and record the results on the release branch. [NuGet feed](https://artifacts.coopbilanciai.it/nuget/v3/index.json)

## Consumer versions

Restore the published packages from the corporate feed. Use the same properties for restore, build, test and publish.

| Consumer | Properties |
| --- | --- |
| NextFramework | `-p:AvaloniaPackageVersion=12.2.2.1` |
| ScreenKeyboard | `-p:AvaloniaPackageVersion=12.2.2.1` |

Earlier inventories identify the original package bytes. [12.2.1.3 archive](bilanciai-releases/12.2.1.3.json) · [12.2.1.2 archive](bilanciai-releases/12.2.1.2.json) · [12.2.1.1 archive](bilanciai-releases/12.2.1.1.json) · [12.2.0.1 archive](bilanciai-releases/12.2.0.1.json) · [12.1.5.2 archive](bilanciai-releases/12.1.5.2.json)
