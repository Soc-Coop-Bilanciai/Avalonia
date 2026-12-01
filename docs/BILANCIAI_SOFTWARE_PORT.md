# Port the Bilanciai series to the next stable

Use the branch for the last supported upstream release and its patch register. The instructions below replay the current `bilanciai/12.2.1` series. [Patch decisions](BILANCIAI_PATCHES.md)

1. Fetch the official stable tag, record its exact commit, and create `bilanciai/<tag>` from it. Initialize the pinned submodules. Compare the new geometry, drawing, framebuffer and control implementations with each registered patch.
2. Replay the runtime and regression series in order with cherry-pick provenance. For an upstream equivalent, keep the applicable regression through the current API and record the upstream change. Preserve stable `Bilanciai-Patch` trailers and retired IDs.
3. Replay the two desktop packaging commits separately. Review desktop project selection, the final package list, native input, designer build and generated NUKE parameter schema against the new upstream release.
4. Update both manifests and the English guides for the new branch. The official README comes from the new tag. Historical release tags, manifests and measurements identify their original bytes.

Read the series directly from the source branch, including when the target branch is already checked out.

```powershell
$series = git show bilanciai/12.2.1:build/Bilanciai/software.json | Out-String | ConvertFrom-Json
$runtime = @($series.series.commit)
git cherry-pick -x @runtime
```

After reviewing the runtime and resolving any conflicts, apply the packaging series.

```powershell
$packaging = @($series.packagingSeries.commit)
git cherry-pick -x @packaging
```

Use `git range-diff` on both series. The stroke cache and native-path lifetime guard belong together. The final two closed-hole cases and the framebuffer recovery test depend on their runtime fixes. Preserve upstream inline styling and embedded-control measurement when adapting the TextBlock layout reuse patch.

## Verify the port

Use the SDK selected by `global.json`. These commands run the Skia suite and the affected control classes on the current target framework.

```powershell
Remove-Item Env:AVALONIA_STROKE_CACHE -ErrorAction SilentlyContinue
dotnet run -c Release --project tests/Avalonia.Skia.UnitTests -p:AvsSkipBuildingLegacyTargetFrameworks=True
dotnet run -c Release --project tests/Avalonia.Controls.UnitTests -p:AvsSkipBuildingLegacyTargetFrameworks=True -- --filter-class 'Avalonia.Controls.UnitTests.TextBlockTests*' 'Avalonia.Controls.UnitTests.CarouselTests*' 'Avalonia.Controls.UnitTests.VirtualizingCarouselPanelTests*'
```

Build the desktop packages from a clean checkout. Check the final cohort, compare public lib/ref assemblies with the same official release using ApiCompat in strict mode, and verify assembly identities, dependency versions and native inputs. Record package SHA-256 values in the generated release manifest. [Packaging procedure](BILANCIAI_DISTRIBUTION.md)

For target qualification, use the independent harness on the authorized target. Keep the runtime/native inputs, scene, resolution, scale, pixel format and cadence fixed within each comparison. Run three alternating repetitions and capture settled visuals separately. Report client frame times including disposal, CPU and memory. Record hardware and consumer results for each new build. [Qualification record](BILANCIAI_QUALIFICATION.md)
