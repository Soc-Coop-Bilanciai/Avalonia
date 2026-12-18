# Bilanciai 12.2.2 qualification

## 12.2.2.2 XShm lifetime fix

The [release inventory](bilanciai-releases/12.2.2.2.json) covers the 23 desktop packages built at `33a41d13e`. All 91 public implementation and reference assemblies retained their identities and passed strict ApiCompat against official 12.2.2. All 23 package hashes matched a fresh corporate feed restore. A net10.0 desktop consumer resolved ten fork packages at 12.2.2.2 and compiled the X11 options without warnings. The IL of all nine X11ShmImage methods in the net10.0 package matched the device-tested assembly.

On 2026-12-18, cb-next on BSP 0.78.0 ran the same readout benchmark with the published 12.2.2.1 assemblies, replacing only Avalonia.X11.dll for the candidate. A private Xwayland server remained alive across client exits. In A/B/B/A order per mode, the release left two unattached segments after each full-frame exit and one after each partial exit. The candidate left zero after all four normal exits and after a forced exit in each mode. The [lifetime check](BILANCIAI_SOFTWARE_PORT.md#xshm-lifetime) ran before the private IPC namespace was removed.

All six X11 damage stages matched across the two candidate modes. Two in-flight buffers, clipped disjoint damage, empty damage and cancellation also passed. RemoteAutoPilot run `19dea0e3-01a4-4772-98ea-6cdf0e2adce3` exited with code 0.

## 12.2.2.1 desktop port

The build starts at official `12.2.2` (`544998eebf83ef4682b3201b40118a5554f9a69d`). The nine runtime and test commits and four packaging commits match their 12.2.1.3 source patches by stable Git patch ID. The last runtime commit is `c28784df18e4934e2b3f41bb2b526197587efa86`. See the [register](BILANCIAI_PATCHES.md) and [source manifest](../build/Bilanciai/software.json).

On Windows x64, SDK 11.0.101 and .NET 10.0.16, the Release build passed 904 Skia tests with 11 skips, 154 TextBlock and carousel tests and seven compositor damage-history tests.

The [packaged commit](bilanciai-releases/12.2.2.1.json) is `a5268be64`. All 91 public implementation and reference assemblies retained their identities and passed strict ApiCompat against official 12.2.2. All 23 package hashes matched a fresh corporate feed restore. A net10.0 desktop consumer resolved ten fork packages and compiled the three X11 options without warnings.

A separate Release publish of NexT at `15d921b2867946b7b26ec06fdd9fe396d9d7fc24` used the local release packages with `-p:AvaloniaPackageVersion=12.2.2.1` for Linux ARM64, self-contained composite ReadyToRun. All twelve resolved fork packages matched the release manifest. The application retained standard SkiaSharp 4.151.1 and HarfBuzzSharp 14.4.0 via its SVG dependencies. CS9057 prevented the existing icon inventory generator from running due to a Roslyn version mismatch. This was a build check. The complete application was neither deployed nor run.

On cb-next with BSP 0.78.0, all ten raster scenes matched 12.2.1.3. On 12.2.2.1, the full and partial XShm paths matched in eight fixed-phase captures and six damage stages. Partial presentation reduced median system CPU on readout updates from 18.06% to 12.20% at about 23.72 FPS. Both paths left one or two unattached SHM segments after exit in the isolated test namespace. [Device report and trial data](bilanciai-releases/12.2.2.1-x11.md)

The following historical records apply to the named builds only.

## 12.2.1.3 software raster cache

The [cb-next raster trials](bilanciai-releases/12.2.1-software-raster.md) compare repeated shadows and gradients against the 12.2.1.2 baseline. The [NextFramework dashboard on X11](bilanciai-releases/12.2.1-software-raster.md#nextframework-on-x11) improved from 10.46 to 15.41 FPS. The weight readout held 23.7 FPS with 35% fewer managed bytes allocated per frame. All eight captures matched at both Skia and X11 level.

The renderer at `d35281dea` passed the Skia suite (893 passed, 11 skipped), the affected Controls tests (154 passed) and compositor damage history (7 passed) on Windows x64, .NET 10.0.16. Those tests and the standalone benchmark used SkiaSharp 3.119.4. The full NexT dependency graph resolved SkiaSharp 4.151.1 through its SVG dependencies. Both use the standard SkiaSharp native packages.

The clean build at `c1e2e0d7c` produced 23 packages with SDK 11.0.101. All 91 public implementation and reference assemblies retained their identities and passed strict ApiCompat against official 12.2.1. A fresh restore from the corporate feed matched every package hash. A net10.0 desktop consumer compiled the terminal X11 options and resolved ten fork packages at 12.2.1.3. [Published inventory](bilanciai-releases/12.2.1.3.json)

On 2026-12-18, another empty-cache restore from the corporate feed matched all 23 archived SHA-256 values and the annotated tag still resolved to the packaged commit. The documentation review left those published bytes unchanged.

## 12.2.1.2 partial XShm presentation

The integrated commit `ae7009439` has the same Git tree as the measured commit `f742881df`. On cb-next, a changing weight readout used **11.01%** of total four-core CPU with partial XShm presentation, down from **17.59%** with full-frame XShm. The median throughput was 23.74 and 23.76 FPS respectively. All eight fixed-phase full-window captures matched. The full-screen animated control used about 36% CPU in both modes. These trials used a private Xwayland display on the board. Physical-panel latency and a full production shift remain unmeasured. [Configuration, procedure and results](bilanciai-releases/12.2.1-xshm-dirty-rect.md) · [Individual trials](bilanciai-releases/12.2.1-xshm-dirty-rect.csv)

The integrated source passed the Skia suite (891 passed, 11 skipped), the affected Controls tests (154 passed) and the compositor damage-history tests (7 passed) on Windows x64, net10.0. A replay of the eight runtime/test commits and three packaging commits from the official 12.2.1 tag reproduced the integrated runtime, tests and packaging code. [Replay instructions](BILANCIAI_SOFTWARE_PORT.md)

The clean desktop build at `227f42751` produced 23 NuGets. All 91 public implementation and reference assemblies passed strict ApiCompat against official 12.2.1 and retained their assembly identities. A fresh restore from the corporate feed matched the SHA-256 for all 23 published packages. A separate net10.0 consumer compiled the three terminal X11 options through `Avalonia.Desktop`, resolving all ten fork packages it used at 12.2.1.2. [Release inventory](bilanciai-releases/12.2.1.2.json)

## 12.2.1.1 full-frame XShm baseline

Release **12.2.1.1** was built from `72769e4432abfd5459ddfd6d069d3d6d59917f75` on 2026-12-01. The runtime and regression series ends at `eb593e254`. Both submodules match the official 12.2.1 gitlinks. [Patch register](BILANCIAI_PATCHES.md) · [Package inventory](bilanciai-releases/12.2.1.1.json)

| Release check | Result |
| --- | --- |
| Skia, Release, Windows x64, net10.0, stroke cache enabled | 888 passed, 11 skipped, 0 failed. The skips cover platform/font availability and one profiling-only test. |
| TextBlock, Carousel and VirtualizingCarouselPanel, including nested test classes | 154 passed, 0 failed. An embedded control can resize between measure and arrange and can read the current text width during remeasurement. |
| Desktop packaging in a clean clone | 23 NuGets, SDK 11.0.100. The driver verified package closure, commit provenance, Bun and the official macOS dylib. |
| Strict ApiCompat and assembly identities against official 12.2.1 packages | All 91 lib/ref assets matched across the 23 package IDs. The comparison used the same asset paths and no suppressions. |

## X11 shared memory

NextFramework selects software rendering on ARM64 and sets `UseRetainedFramebuffer = true`. With the upstream opt-in set to true, a 32-bit TrueColor window on an X server advertising MIT-SHM takes the shared-memory surface ahead of the serial framebuffer. EGL and GLX keep priority when enabled. If the visual or extension check fails, the serial framebuffer still honors the retained setting. An allocation or attachment failure after selection has no automatic switch back to that surface. [12.2 release notes](https://avaloniaui.net/blog/release-12-2) · [Surface selection](../src/Avalonia.X11/X11Window.cs) · [SHM image allocation](../src/Avalonia.X11/XShm/X11ShmImage.cs)

In 12.2.1.1 Skia draws to a CPU surface in premultiplied BGRA8888. It recreates the drawing surface when the framebuffer address changes. The stroke cache belongs to the geometry, and the fork's lock cleanup applies to either framebuffer. On full-frame SHM, disposing a lock submits its buffer, so a failed drawing-context creation can also submit an unfinished frame. The target reports no retained content. The compositor therefore normally keeps an intermediate layer and blits it to the output, while SHM avoids sending the image bytes through the X socket and allows up to two submissions in flight. [Full-frame Skia framebuffer](https://github.com/Soc-Coop-Bilanciai/Avalonia/blob/bilanciai/12.2.1.1/src/Skia/Avalonia.Skia/FramebufferRenderTarget.cs) · [Full-frame SHM target](https://github.com/Soc-Coop-Bilanciai/Avalonia/blob/bilanciai/12.2.1.1/src/Avalonia.X11/XShm/X11ShmFramebufferRenderTarget.cs)

### Device and workload

The development cb-next ran Yocto on an i.MX8M Mini, ARM64, .NET 10.0.15. Its normal X display advertised MIT-SHM 1.2 and a 32-bit TrueColor visual. Measurements used a private Xwayland 23.2.5 display on the same board, backed by Weston 12.0.4 with Pixman. This exercised the X server and kept the physical panel available.

The dashboard came from the NextFramework software benchmark at `a081f1405d33f9a4d16db59f69166ff52b708624`. One workload animated the full dashboard. The other held it still and updated a 160 × 48 weight readout. Both requested 24 updates per second at 1024 × 600, scale 1, using the candidate NuGets and their pinned ARM64 native dependencies. Both set `RenderingMode = [X11RenderingMode.Software]` and `UseRetainedFramebuffer = true`. The only A/B switch was `UseXShmFramebuffer`. Each pair ran in a fresh process in A/B, B/A, A/B order, with three seconds of warm-up and ten seconds of measurement per process.

The frame interval runs between successive Skia draw callbacks and includes the preceding frame's disposal and any wait for a free buffer. Panel presentation latency is outside this measurement. Fixed-phase captures ran separately with diagnostic logging. They checked Skia pixels, server-side window pixels via `XGetImage`, and actual SHM submission and completion events.

### Results

The table gives the median of three runs per mode. System CPU is the percentage of total capacity across all four cores. Xwayland CPU is the percentage of one core. All 12 timed trials used Skia CPU raster and completed without application errors. [Per-run measurements](bilanciai-releases/12.2.1.1-x11.csv)

| Scene | Transport | System CPU | Xwayland CPU | FPS | Frame interval p95 (ms) | App CPU (ms/frame) | App RSS (MiB) |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Weight readout | Retained | 46.75% | 21.3% | 23.76 | 55.0 | 55.8 | 108.3 |
| Weight readout | XShm | 45.28% | 10.0% | 23.71 | 54.4 | 58.8 | 118.3 |
| Animated dashboard | Retained | 64.54% | 7.2% | 7.99 | 141.7 | 274.8 | 117.8 |
| Animated dashboard | XShm | 65.42% | 3.6% | 8.09 | 137.7 | 278.8 | 121.8 |

Both transports produced identical pixels in the two fixed-phase scenes, including the final X window at depth 32. The SHA-256 values of its pixels were `6F878A15BF509C5EC2EDF1E022BFDE31519BB5393B8764FD8EE6011FB409C562` for the dashboard and `A7AAA4BEE70F279785F0A78FF6E7844CC2561AE25D0D3F32AAF09B4AEAC0FFC0` for the readout. A separate dashboard capture with official 12.2.1 packages also matched the fork's Skia PNG byte for byte.

**Enable `UseXShmFramebuffer = true` for ARM64 weighing terminals using the X11 software renderer.** Keep `UseRetainedFramebuffer = true` for windows that fall back to the serial framebuffer during surface selection. On cb-next, XShm used less total CPU in all three paired weight-readout trials. The median fell by 1.48 percentage points at about 24 FPS, with approximately 10 MiB more application RSS. The full-dashboard animation showed a 0.88-point increase in median system CPU even though Xwayland itself used less CPU in both scenes.

The standard weighing application starts once per terminal power cycle and runs until shutdown. After normal process exit, all eight fork SHM runs (including captures) left one or two unattached System V segments of 2,457,600 bytes each. All eight retained runs left zero. A normal exit with the official 12.2.1 packages also left one segment. The runner removed the unused segments owned by each trial process. Repeated application restarts within the same boot could accumulate these segments. A terminal reboot clears them. [Linux IPC namespace lifetime](https://man7.org/linux/man-pages/man7/ipc_namespaces.7.html)

The upstream target defers disposal of in-flight buffers until a completion event is drained. Draining normally happens on the next framebuffer lock, which may never occur after the last window closes. The image marks its segment for removal during disposal. This is consistent with the residual segments observed at exit. [SHM target disposal](../src/Avalonia.X11/XShm/X11ShmFramebufferRenderTarget.cs) · [SHM image disposal](../src/Avalonia.X11/XShm/X11ShmImage.cs)

The ten-second trials do not establish memory behavior over a full power cycle. Physical-panel timing and end-to-end acceptance in the complete NextFramework and ScreenKeyboard applications remain open. The 12.2.0 and 12.1.5 qualification records apply to their original builds.
