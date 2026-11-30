# Bilanciai desktop distribution for Avalonia 12.2.0

**12.2.0.1** was published to the Bilanciai NuGet feed on **2026-11-30**. The tag `bilanciai/12.2.0.1` identifies the packaged source at `ccd38b90ac1e18ddf8b5a5778fcc21c10b1de0df`. A NuGet restore from an empty package cache with the HTTP cache disabled retrieved all 23 packages from the corporate feed. Every SHA-256 matched the archived manifest. [NuGet feed](https://artifacts.coopbilanciai.it/nuget/v3/index.json) · [12.2.0.1 package inventory](bilanciai-releases/12.2.0.1.json)

The driver overrides `PackageVersion` and keeps upstream assembly versions and signing, including the DesignerSupport version exception. SkiaSharp and HarfBuzzSharp use the versions selected by upstream. [Distribution manifest](../build/Bilanciai/distribution.json) · [Patch register](BILANCIAI_PATCHES.md)

## Build the desktop packages

Use a clean checkout with the pinned submodules, PowerShell 7, the SDK in `global.json` and the prepared NuGet cache. NUKE's Clean target removes build outputs. The desktop configuration preserves the designer's prepared `node_modules` and regenerates the designer assets.

```powershell
git submodule update --init --recursive
$env:NUGET_PACKAGES = (dotnet nuget locals global-packages --list).Split(' ', 2)[1].Trim()
pwsh -NoProfile -Command {
    Remove-Item Env:NUGET_API_KEY -ErrorAction SilentlyContinue
    ./build/Bilanciai/Pack.ps1
}
```

By default the driver uses the cached Windows x64 Bun **1.3.4** executable. Pass `-BunExecutablePath` to select an existing copy. The driver checks its SHA-256 and uses the official **Avalonia.Native 12.2.0** package for the macOS dylib. It verifies source provenance, internal dependency versions and the bytes of the delivered dylib. [Desktop build driver](../build/Bilanciai/Pack.ps1)

The official `CreateNugetPackages` target packs the desktop projects, merges intermediate packages and generates reference assemblies. The final directory is `artifacts/nuget`. Its `bilanciai-release.json` records the exact packaged commit, patch IDs, input hashes and each final package's SHA-256.

The cohort contains **23 packages**, including the new `Avalonia.Themes.Fluent2`. The driver lists all expected IDs. Browser, mobile, WinUI and SingleProject are outside the desktop traversal. Independently versioned dependencies follow upstream, including `Avalonia.BuildServices` **12.0.0**.

## Consumer versions

For a local acceptance build, point restore at the generated packages. For a published release, use the existing corporate feed and source mappings. Pass the same version properties to restore, build, test and publish.

| Consumer | Properties |
| --- | --- |
| NextFramework | `-p:AvaloniaUpstreamVersion=12.2.0 -p:AvaloniaForkRevision=1` |
| ScreenKeyboard | `-p:AvaloniaPackageVersion=12.2.0.1` |

Verify the selected managed and native assets in an isolated cache for the intended RID. The previously inspected NextFramework SVG graph could select Skia 4 and HarfBuzz 14 independently of Avalonia. Check the consumer's current dependencies before attributing any runtime result to this renderer. [12.1.5 consumer evidence](https://github.com/Soc-Coop-Bilanciai/Avalonia/blob/4eafe47437ac3d3ea88ff62b465caf9afc7a4c77/docs/BILANCIAI_DISTRIBUTION.md)

The previous published revision has its own immutable package inventory. The 12.2.0 port records local qualification separately. [12.1.5.2 archive](bilanciai-releases/12.1.5.2.json) · [12.2.0 qualification](BILANCIAI_QUALIFICATION.md)
