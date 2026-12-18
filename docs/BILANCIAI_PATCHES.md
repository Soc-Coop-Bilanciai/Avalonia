# Bilanciai patch register for Avalonia 12.2.1

The branch `bilanciai/12.2.1` starts at official tag `12.2.1` (`f82550b9cd828c89a362de308cf57e433b6f147f`). The source series is `bilanciai/12.2.0` at `e30961005f744c4091d80ceeb536aeacf3e98d92`. The renderer uses upstream SkiaSharp **3.119.4** and HarfBuzzSharp **8.3.1.3**. [Upstream release](https://github.com/AvaloniaUI/Avalonia/releases/tag/12.2.1)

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

| Change | Source | 12.2.1 port |
| --- | --- | --- |
| TextBlock layout reuse and embedded controls | `ed829660a` | `6fb2fb958` |
| Stroke cache and path lifetime | `26c527653` | `7f9fcb3d9` |
| Framebuffer cleanup | `af3efa184` | `ca1970a63` |
| Shadow fidelity tests | `eb443010e` | `6e25d2230` |
| Carousel ownership and cancellation | `b56b72cc5` | `0d4b0769c` |
| Geometry measurements after an edit | `b41d0a2ff` | `5346ed2d7` |
| Closed-hole strokes and framebuffer recovery | `52e5b19c5` | `eb593e254` |
| Partial XShm presentation and Skia lock regressions | cb-next trial `f742881df` | `ae7009439` |
| Software raster cache, gradient stops, pixel tests and benchmark | Added in 12.2.1.3 | `d35281dea` |
| Desktop packaging | `c3c719c67` | `3bd04145d` |
| Designer cleanup and NUKE schema | `036ab8b23` | `fccd4d9ff` |
| Verify qualified X11 sources during packaging | Added in 12.2.1.2 | `56d2177d1` |
| Verify raster cache and surface sources during packaging | Added in 12.2.1.3 | `b22fcee30` |

The table includes tests and packaging prerequisites. Follow the [port procedure](BILANCIAI_SOFTWARE_PORT.md) to replay the series. Publication records and hardware measurements stay with the build they describe.
