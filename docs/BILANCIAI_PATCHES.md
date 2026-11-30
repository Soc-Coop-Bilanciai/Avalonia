# Bilanciai patch register for Avalonia 12.2.0

The branch `bilanciai/12.2.0` starts at official tag `12.2.0` (`5d9e6d1b0e87337f74f233bead580db186412357`). The source for this port is `bilanciai/12.1.5` at `4eafe47437ac3d3ea88ff62b465caf9afc7a4c77`. The upstream renderer uses SkiaSharp **3.119.4** and HarfBuzzSharp **8.3.1.3**.

| Patch ID | Decision on 12.2.0 | Reason |
| --- | --- | --- |
| BIL-AVA-001 | Adapt | Cache up to four stroke outlines per immutable Skia geometry. The geometry lock protects both drawing and eviction. An edit creates a new geometry with its own cache. |
| BIL-AVA-002 | Retain tests only | Upstream image blur preserves the expected shadow falloff. All eight fidelity cases still apply. |
| BIL-AVA-003 | Retire | Tiled repaint and its fixed halo lacked general pixel parity. |
| BIL-AVA-004 | Retire | Frame timing belongs in the independent harness, which can include target delivery. |
| BIL-AVA-005 | Retire | Upstream and application timers own frame cadence. The fork's ARM defaults and renderer self-tests stay retired. |
| BIL-AVA-006 | Adapt | Keep desktop packaging, designer cleanup and patch provenance. Include the new Fluent2 theme and follow the current locations of renderer dependency declarations. |
| BIL-AVA-007 | Carry with 001 and as a separate framebuffer fix | Drawing holds the cached path until Skia consumes it. Framebuffer acquisition releases its lock when drawing-context creation fails. |
| BIL-AVA-008 | Runtime superseded, retain regression coverage | Closing a stream edit publishes a fresh geometry. The public regression checks contour length, a point and a segment after measuring the empty geometry. [Upstream PR #22247](https://github.com/AvaloniaUI/Avalonia/pull/22247) |
| BIL-AVA-009 | Carry | Reuse the TextBlock layout when effective constraints agree and alignment permits it. Upstream font-variation invalidation continues to apply. |
| BIL-AVA-010 | Carry | Release removed own-containers, allow reinsertion and cancel stale carousel transitions and gestures. |
| BIL-AVA-011 | Retire | The experimental X11 SHM backend remains outside the selected series. |

## Cherry-pick order

| Change | 12.1.5 source | 12.2.0 port |
| --- | --- | --- |
| TextBlock layout reuse | `0e5dc8ae4` | `ed829660a` |
| Stroke cache and path lifetime | `84613f03d` | `26c527653` |
| Framebuffer cleanup | `ec6cc08c7` | `af3efa184` |
| Shadow fidelity tests | `04930d18e` | `eb443010e` |
| Carousel ownership and cancellation | `bd8cb4dfe` | `b56b72cc5` |
| Geometry measurements after an edit | `6d20d22ca` | `b41d0a2ff` |
| Closed-hole strokes and framebuffer recovery tests | `a3ecab8df` | `52e5b19c5` |
| Desktop packaging | `811e903b5` | `c3c719c67` |
| Designer cleanup and NUKE schema | `f77959b2d` | `036ab8b23` |

The stroke fast path accepts known CPU surfaces, a finite native width above one pixel, undashed strokes and a unit linear transform with identity perspective. Translation is supported. Other strokes use the native path. Bounds and hit testing continue to use the upstream implementation. A fresh process with `AVALONIA_STROKE_CACHE=0` disables the optimization.

The machine-readable series contains full commit IDs and dependencies. The qualification and distribution guides record the results for this base. [Source manifest](../build/Bilanciai/software.json) · [Qualification](BILANCIAI_QUALIFICATION.md) · [Desktop distribution](BILANCIAI_DISTRIBUTION.md) · [Next port](BILANCIAI_SOFTWARE_PORT.md)
