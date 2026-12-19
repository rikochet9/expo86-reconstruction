# Contributing to Expo 86

Pick a part of Expo 86 you’d like to bring to life. If you want ideas, the
[README](README.md#contribute) lists a few places to start.

## Document the evidence

Follow the zone links in [the register](Research/SOURCES.md) for local work. Record site-wide sources in the register itself. Include creator, date,
archive or publisher, stable link, page or frame, and reuse terms. Distinguish
design proposals from what visitors saw in 1986. Label each change as
documented, inferred or placeholder and explain uncertainty. For geometry,
give units, coordinate reference system or local origin and any error estimate.

Link to archival material unless its terms explicitly allow redistribution.
For third-party files, document permission for sharing, adaptation and
noncommercial reuse, including required credits. Keep restricted files outside Git.

## Refresh Expo86 visibility

After adding, moving, removing or reshaping static geometry, changing static
flags or changing occlusion settings, coordinate one bake after the merged
changes. Save the prefabs and scene, exit Prefab Mode, and open only Expo86
in Edit Mode. Run **Tools → Expo 86 → Bake Occlusion**. Unity can be busy
for several minutes. This replaces the visibility data and saves the scene
if it needs a new link. For changed static sun casters or sun direction,
run **Tools → Expo 86 → Bake Static Sun Shadows** first.

Run **Tools → Expo 86 → Check Occlusion** after reopening the scene. The
same check warns before Play Mode and builds. It compares Unity's saved
scene dependency hash, so unrelated asset or platform changes can also
trigger it. Review what changed. A warning never starts a bake or disables
culling. Unity's built-in Bake button does not update this project's record.

Walk the changed area in both directions in Play Mode. If scenery disappears,
compare the same view with Occlusion Culling temporarily unchecked on
Explorer's Eyes camera during play. Stop Play Mode to discard that change.
Check in the geometry, any changes to `Assets/Scenes/Expo86.unity`,
`Assets/Scenes/Expo86/OcclusionCullingData.asset` and
`ProjectSettings/ExpoOcclusion.txt` together.

## Screenshots

Save routine captures in `Screenshots/Local/` (ignored by Git). Move images
you select for the README to `Screenshots/Referenced/` and
commit them with the document that links to them.

## Submit a change

1. Create a branch from `main` and follow the [Unity setup](README.md#run-the-project).
2. Keep Unity assets with their `.meta` files. Exclude generated caches and logs.
3. Check the affected scene in Edit and Play Mode. For visual changes include
   a screenshot from the same viewpoint before and after. For research-only
   changes, verify the citations and calculations.
4. Open a pull request describing the change, evidence, checks and remaining
   uncertainties. Mention any checks you couldn't run.

By submitting original work you agree to license code under [MIT](LICENSE)
and original assets and research under [CC BY-NC 4.0](LICENSE-CONTENT.md).
Include the credit you want used for your contributions.
