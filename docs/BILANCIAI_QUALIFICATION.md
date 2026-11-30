# Bilanciai 12.2.0 qualification

Local verification on **2026-11-30** used Windows x64, SDK **11.0.100**, .NET **10.0.15** and Release builds. The last runtime change is `b56b72cc5` and the complete runtime/test series ends at `52e5b19c5`. Both submodules matched the official tag's gitlinks. [Source manifest](../build/Bilanciai/software.json)

| Check | Result |
| --- | --- |
| Complete Skia suite, net10.0, default-enabled stroke cache | 856 passed, 3 skipped, 0 failed |
| Focused Controls, net10.0 | 143 passed, 0 failed across TextBlock, Carousel and VirtualizingCarouselPanel, including their nested classes |
| Official desktop packaging pipeline | 23 final NuGets at 12.2.0.1 from `036ab8b23b84dc25b246d8c273587c8d01755d83`, including Fluent2 |
| Strict ApiCompat against the corresponding official 12.2.0 NuGets | All 91 lib/ref assembly assets passed without suppressions. Names, versions, cultures and public key tokens also matched. |
| Desktop package provenance and closure | The driver verified the packaged commit, matching fork dependencies, pinned Bun and byte equality with the official macOS dylib. |

The three Skia skips are one profiling-only text test and two platform-font cases for Linux and macOS. Coverage includes 22 software stroke cases, eight shadow comparisons, three framebuffer ownership/recovery cases and the public stream-geometry measurement regression. The two test projects built with zero warnings and errors.

The desktop build ran in a clean clone. NUKE reported a suppressed in-process MSBuild registration warning for `System.Runtime 11.0.0.0`. The external SDK build, pack, merge and reference-assembly generation completed. The generated `artifacts/nuget/bilanciai-release.json` records the exact package and input hashes. [Desktop distribution](BILANCIAI_DISTRIBUTION.md)

## Target and consumer coverage

Hardware frame timing, target pixel captures, physical display output and NextFramework/ScreenKeyboard runtime acceptance remain pending for 12.2.0. The unit suites ran on net10.0. net8.0 coverage here consists of packaging and public API comparisons.

The prior cb-next performance measurements and visual captures belong to the 12.1.5 runtime. Their original commits, benchmark conditions and results are archived with that branch. [12.1.5 qualification](https://github.com/Soc-Coop-Bilanciai/Avalonia/blob/4eafe47437ac3d3ea88ff62b465caf9afc7a4c77/docs/BILANCIAI_QUALIFICATION.md)
