# Port the Bilanciai series to the next stable

Start with the [patch register](BILANCIAI_PATCHES.md) and the last published release tag. The tag identifies the packaged source. The release branch also contains the inventory and verification recorded after publication.

1. Fetch the official stable tag, record its exact commit, and create `bilanciai/<tag>` from it. Initialize the pinned submodules. Compare the new geometry, drawing, framebuffer and control implementations with each registered patch.
2. Replay the runtime and regression series in order with cherry-pick provenance. For an upstream equivalent, keep the applicable regression through the current API and record the upstream change. Preserve stable `Bilanciai-Patch` trailers and retired IDs.
3. Record the last ported runtime/test commit. Replay the packaging series in the manifest. Review desktop project selection, native input, designer build, generated NUKE parameter schema and the runtime paths checked by `Pack.ps1` if upstream moved a file.
4. Bring forward `build/Bilanciai/software.json`, the four `docs/BILANCIAI_*.md` guides and their linked release records from the previous release branch. These records are maintained separately from the source and test commits. In `software.json`, replace each replayed commit and prerequisite with its new SHA, retain its source SHA and update each patch decision. In `distribution.json`, set the official tag and commit, the last qualified runtime/test commit, and the fork revision (1 for a new upstream version). Keep previous release inventories and measurements intact.

On the new branch, read the series from the packaged source. Resolve each conflict against the actual upstream implementation.

```powershell
$sourceTag = 'bilanciai/12.2.2.2'
$series = git show "${sourceTag}:build/Bilanciai/software.json" | Out-String | ConvertFrom-Json
$runtime = @($series.series.commit)
git cherry-pick -x @runtime
```

After reviewing the runtime and resolving any conflicts, apply the packaging series.

```powershell
$packaging = @($series.packagingSeries.commit)
git cherry-pick -x @packaging
```

Use `git range-diff` on both series. The stroke cache and native-path lifetime guard belong together. The final two closed-hole cases and the framebuffer recovery test depend on their runtime fixes. Preserve upstream inline styling and embedded-control measurement when adapting the TextBlock layout reuse patch.

## Porting partial XShm presentation

Find both BIL-AVA-012 commits in the source manifest. Check whether the new upstream software XShm implementation already provides these behaviors. Carry the remaining changes and regression coverage. BIL-AVA-011 was the older private transport.

1. In `X11Window`, pass `UsePartialPresentation` to the eligible `UseXShmFramebuffer` surface. Forward the opt-in from `IFramebufferRenderTarget` through Skia's `FramebufferRenderTarget` and `DrawingContextImpl` to the lock's `IPartialPresentationFeature`. Other framebuffer targets default to false. A pixel-format conversion shim reports an untracked buffer so the compositor performs a full repair.
2. Use the pooled `X11ShmImage` as the stable buffer identity. The existing `PartialPresentationDirtyRectHistory` supplies two lists. Repair the acquired image with `bufferDirtyRects`, including updates missed while it was in flight. A new image gets a full repair. Submit only `frameDirtyRects` to the window. An intermediate compositor layer uses the same repair regions when copying to the output.
3. In `X11ShmFramebufferRenderTarget`, clip each presentation rectangle to the image. In `X11ShmImage.Put`, use the same source and destination pixel coordinates and request an MIT-SHM completion only for the last rectangle. Keep the image in flight until that event. Initial presentation and resize cover the full output. Empty damage recycles the image immediately. An abandoned frame discards its image. If a later put fails after earlier requests were queued, synchronize before freeing the image and invalidate the target.

On cb-next, compare full-frame and partial XShm on the same board with software rendering, a static dashboard and a changing weight. Warm up each process for 60 s and sample for 25 s at 24 Hz, alternating order across three pairs. Include full-window animation as a control. Compare whole-window pixels at fixed weights and after disjoint updates, movement, exposure and resize. Exercise two in-flight images, clipping, empty and cancelled frames. [Device setup, measurements and pixel checks](bilanciai-releases/12.2.1-xshm-dirty-rect.md)

### XShm lifetime

The server must process the attach before the client marks a segment for removal. Synchronize once on allocation, then request [deletion after the last detach](https://man7.org/linux/man-pages/man2/shmctl.2.html). This also covers exit before the last completion is drained. Leave the in-flight queue and completion handling unchanged.

Run [CheckXShmCleanup.sh](../build/Bilanciai/CheckXShmCleanup.sh) under Linux with a self-terminating client and X server in the same private IPC namespace. Use `sh CheckXShmCleanup.sh dotnet GpuBenchmark.dll --mode=x11-software --variant=partial --fps=24 --warmup=2 --seconds=4` and repeat with `--variant=xshm`. The check requires a segment attached by both sides and fails if any segment created by the client survives exit.

## Porting the raster cache

Replay BIL-AVA-013 after partial XShm presentation. Keep the cache on each eligible software target across drawing contexts and dispose it with the target. Preserve the upstream image-filter comparisons and the clip-sensitive tests. Run the [software raster and NextFramework comparisons](bilanciai-releases/12.2.1-software-raster.md) with the selected SkiaSharp binaries on the same board. In the packaging series include both surface owners and the cache in the qualified paths.

## Verify the port

Use the SDK selected by `global.json`. These commands run the Skia suite and the affected control classes on the current target framework.

```powershell
Remove-Item Env:AVALONIA_STROKE_CACHE -ErrorAction SilentlyContinue
dotnet run -c Release --project tests/Avalonia.Skia.UnitTests -p:AvsSkipBuildingLegacyTargetFrameworks=True
dotnet run -c Release --project tests/Avalonia.Base.UnitTests -p:AvsSkipBuildingLegacyTargetFrameworks=True -- --filter-class 'Avalonia.Base.UnitTests.Composition.PartialPresentationDirtyRectHistoryTests'
dotnet run -c Release --project tests/Avalonia.Controls.UnitTests -p:AvsSkipBuildingLegacyTargetFrameworks=True -- --filter-class 'Avalonia.Controls.UnitTests.TextBlockTests*' 'Avalonia.Controls.UnitTests.CarouselTests*' 'Avalonia.Controls.UnitTests.VirtualizingCarouselPanelTests*'
```

Build the desktop packages from a clean checkout. Check the final cohort, compare public lib/ref assemblies with the same official release using ApiCompat in strict mode, and verify assembly identities, dependency versions and native inputs. Record package SHA-256 values in the generated release manifest. [Packaging procedure](BILANCIAI_DISTRIBUTION.md)

For target qualification, use the independent harness on the authorized target. Keep the runtime/native inputs, scene, resolution, scale, pixel format and cadence fixed within each comparison. Run three alternating repetitions and capture settled visuals separately. Report client frame times including disposal, CPU and memory. Record hardware and consumer results for each new build. [Qualification record](BILANCIAI_QUALIFICATION.md)
