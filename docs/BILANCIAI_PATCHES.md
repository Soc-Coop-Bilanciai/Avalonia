# Bilanciai patch register for Avalonia 12.2.2

The branch `bilanciai/12.2.2` starts at [official tag 12.2.2](https://github.com/AvaloniaUI/Avalonia/releases/tag/12.2.2) (`544998eebf83ef4682b3201b40118a5554f9a69d`). The source series is `bilanciai/12.2.1` at `b42b0546b8eb67f451bd9c94336c7950c508a868`. The fork keeps the upstream SkiaSharp 3.119.4 and HarfBuzzSharp 8.3.1.3 dependency declarations.

The port preserves the upstream fix for [path initialization before rendering and hit testing](https://github.com/AvaloniaUI/Avalonia/pull/22702). That change initializes the source paths. BIL-AVA-001 caches the stroked outlines and BIL-AVA-007 guards their lifetime. The X11 window and platform updates also coexist with BIL-AVA-012. No active patch has a complete upstream equivalent in this release.

## Active changes

The fork carries six runtime changes and one packaging change. The correctness fixes protect existing behavior. The performance optimizations have narrower eligibility rules and keep a direct rendering path. The [source manifest](../build/Bilanciai/software.json) gives the ordered commits and prerequisites.

| Patch ID | Purpose and reason to carry |
| --- | --- |
| BIL-AVA-001 | Keep up to four qualified software stroke outlines per immutable geometry. Drawing and eviction share its lock. |
| BIL-AVA-006 | Carry the official desktop packaging pipeline, designer cleanup and release provenance. |
| BIL-AVA-007 | Keep native paths alive while drawing cached strokes. Independently, release a framebuffer lock if context creation fails. |
| BIL-AVA-009 | Set the arranged constraint before remeasuring embedded controls. A change to a child's desired size invalidates the formatted lines even with the same outer constraint. Reuse the layout when the constraints, alignment and inline sizes permit it. Upstream still applies inline styles during measure. [Upstream measurement change](https://github.com/AvaloniaUI/Avalonia/pull/22960) |
| BIL-AVA-010 | Carry carousel container ownership, reinsertion and cancellation of stale transitions and gestures. |
| BIL-AVA-012 | Extend upstream software XShm with the existing partial-presentation option. The compositor repairs each pooled image by its age. X11 submits the current frame's clipped rectangles and requests one completion per image. [Porting contract](BILANCIAI_SOFTWARE_PORT.md#porting-partial-xshm-presentation) |
| BIL-AVA-013 | Cache repeated outer shadows and opaque linear backgrounds per software target. Preserve Skia image-filter pixels, the clip and the fallback for changing inputs. Read gradient stops in one pass. [Raster and NextFramework results](bilanciai-releases/12.2.1-software-raster.md) |

The stroke fast path accepts known CPU surfaces, a finite native width above one pixel, undashed strokes and a unit linear transform with identity perspective. Translation is supported. A fresh process with `AVALONIA_STROKE_CACHE=0` disables the optimization. The raster cache is separate and holds at most 7 MiB of pixels per eligible software target. Its gradient path is limited to opaque two-stop linear backgrounds at the origin. Its shadow path preserves the destination clip.

The [XShm lifetime fix](BILANCIAI_SOFTWARE_PORT.md#xshm-lifetime) in 12.2.2.2 extends BIL-AVA-012 to cover client exit in both full and partial presentation modes.

## Historical IDs

| Patch ID | What remains |
| --- | --- |
| BIL-AVA-002 | Eight regression cases for the original Skia image blur. The approximate mask changed pixels and stays retired. |
| BIL-AVA-003 | Tiled repaint stays retired. Its fixed halo lacked general pixel parity. |
| BIL-AVA-004 | Frame timing belongs in the benchmark. The runtime profiler stays retired. |
| BIL-AVA-005 | Upstream and the application own frame cadence. There is no fork-wide cap. |
| BIL-AVA-008 | Upstream replaces the geometry on edit. Retain the contour, point and segment regression tests. |
| BIL-AVA-011 | Avalonia provides the opt-in XShm transport. The old private backend stays retired. [X11 qualification](BILANCIAI_QUALIFICATION.md#x11-shared-memory) |

## Cherry-pick order

| Change | 12.2.1 source | 12.2.2 port |
| --- | --- | --- |
| TextBlock layout reuse and embedded controls | `6fb2fb958` | `ec0ade188` |
| Stroke cache and path lifetime | `7f9fcb3d9` | `552d61e15` |
| Framebuffer cleanup | `ca1970a63` | `777a359c9` |
| Shadow fidelity tests | `6e25d2230` | `0d4feb8d6` |
| Carousel ownership and cancellation | `0d4b0769c` | `52e377d90` |
| Geometry measurements after an edit | `5346ed2d7` | `2c4a4c20a` |
| Closed-hole strokes and framebuffer recovery | `eb593e254` | `fa0799e80` |
| Partial XShm presentation and Skia lock regressions | `ae7009439` | `cb3622d2c` |
| Software raster cache, gradient stops, pixel tests and benchmark | `d35281dea` | `c28784df1` |
| XShm segment lifetime and client exit check | Added in 12.2.2.2 | `b9db67a4b` |
| Desktop packaging | `3bd04145d` | `927b2833a` |
| Designer cleanup and NUKE schema | `fccd4d9ff` | `e600f52a1` |
| Verify qualified X11 sources during packaging | `56d2177d1` | `81fcae45e` |
| Verify raster cache and surface sources during packaging | `b22fcee30` | `4f63769c1` |
| Verify System V IPC bindings during packaging | Added in 12.2.2.2 | `70e279843` |

The table includes tests and packaging prerequisites. Follow the [port procedure](BILANCIAI_SOFTWARE_PORT.md) to replay the series. Publication records and hardware measurements stay with the build they describe.
