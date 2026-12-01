# Bilanciai desktop distribution for Avalonia 12.2.1

The local candidate **12.2.1.1** contains 23 desktop NuGets built from `72769e4432abfd5459ddfd6d069d3d6d59917f75`. The official build pipeline generated the reference assemblies and symbols. The package inventory records the package SHA-256 values, source commit, patch IDs and pinned inputs. [Candidate inventory](bilanciai-releases/12.2.1.1.json) · [Qualification](BILANCIAI_QUALIFICATION.md)

## Build the desktop packages

Use a clean checkout with the pinned submodules, PowerShell 7 and the SDK from `global.json`. NUKE cleans build outputs and preserves prepared designer dependencies during the desktop build. By default the driver looks for Bun **1.3.4** in the NuGet cache. An existing Windows x64 executable can be supplied with `-BunExecutablePath` and is subject to the same SHA-256 check.

```powershell
git submodule update --init --recursive
$env:NUGET_PACKAGES = (dotnet nuget locals global-packages --list).Split(' ', 2)[1].Trim()
./build/Bilanciai/Pack.ps1
```

The driver uses the official Avalonia.Native **12.2.1** macOS dylib, checks its bytes in the final package, and validates source provenance and internal dependency versions. Only the NuGet version is overridden. Assembly identities, the DesignerSupport version, upstream SkiaSharp, HarfBuzzSharp and independently versioned dependencies follow the official release. The output is `artifacts/nuget`. [Distribution manifest](../build/Bilanciai/distribution.json) · [Build driver](../build/Bilanciai/Pack.ps1)

## Consumer versions

Point a local restore at the candidate packages. Use the same properties for restore, build, test and publish.

| Consumer | Properties |
| --- | --- |
| NextFramework | `-p:AvaloniaUpstreamVersion=12.2.1 -p:AvaloniaForkRevision=1` |
| ScreenKeyboard | `-p:AvaloniaPackageVersion=12.2.1.1` |

The most recent published cohort used as the porting baseline is **12.2.0.1**. Its original inventory and the earlier 12.1.5.2 inventory remain available. [12.2.0.1 archive](bilanciai-releases/12.2.0.1.json) · [12.1.5.2 archive](bilanciai-releases/12.1.5.2.json)
