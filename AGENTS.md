# Expo 86 reconstruction

## Maintain baked scene data

When your changes affect baked data, refresh it yourself before reporting completion. Check static geometry, placement, hierarchy, renderer membership, static flags and bake settings for occlusion changes. Check eligible shadow casters and sun direction for static sun changes. Coordinate with Integration across concurrent edits and batch one refresh against the final saved inputs. Run the affected authoring commands in CONTRIBUTING.md, sun first when both apply. Preserve unrelated edits and review generated diffs. Reopen the scene, verify references and test the affected approaches in Play Mode. Include updated outputs with their inputs at check-in. A warning or instructions for the user do not complete this work. If blocked, report the specific stale outputs and blocker.

## Parallel authoring

Each zone chat owns its zone prefab in `Assets/Data/Fairgrounds/` and the attractions and local paths assigned to that zone. Open the owning prefab in Prefab Mode. For an existing nested attraction, edit its source prefab directly. Edit the zone parent when adding or positioning an attraction. Keep reusable pavilion assets at their existing paths.

Infrastructure owns the shared shoreline, terrain and connecting paths in `SharedInfrastructure.prefab`, and roads, bridges and station approaches in `TransportApproaches.prefab`. Transportation owns `CrossZoneTransit.prefab` and the service prefabs for vehicles, tracks and stations. Keep each service's authoring tool and prefab under the same ownership. Integration owns the playable Expo86 scene, player, and connections between owners, including the monorail controller's links to station platforms. Coordinate endpoints and references before changing a connection.

### City districts

Open the district prefab under `Assets/Data/Fairgrounds/` in Prefab Mode for city work. The three district instances are placed in `TransportApproaches.prefab`. Use these boundaries when adding buildings, paving, or colliders.

| District prefab | District owns | Shared connection |
| --- | --- | --- |
| `MainTerminalDistrict.prefab` | Main and Terminal carriageways, sidewalks, crossing, station forecourt, Terminal industrial blocks, Thornton Park, railway headhouse, Station Street frontage and static CN yard | Quebec Street and the northern viaduct approaches stay with Infrastructure. Transportation owns the operating SkyTrain station and guideway. |
| `StadiumNortheastFalseCreek.prefab` | BC Place bowl, roof, exterior and perimeter plaza, stadium-side Beatty frontage, Robson Street, Griffiths Way, stadium parking, Beatty landmarks and Terry Fox Memorial | Infrastructure owns the continuous Pacific Boulevard corridor and the Stadium Gate footbridges, stairs and admission connection. |
| `YaletownDowntownSouth.prefab` | West Gate inland blocks and streets, Granville loop and Cambie approach parking, warehouse and Roundhouse frontage lots, and the Pacific Street frontage beneath the Granville approaches | Infrastructure owns bridge decks, ramps and landing ground. `GranvilleBridgeAuthor` rebuilds the bridge and the separate nested `GranvilleNorthFrontage.prefab` from shared survey coordinates. Coordinate before editing either generated asset. |

Record new local evidence and progress in the corresponding file under `Research/Zones/`. Use the shared source register for site-wide evidence. Check the files a builder writes before running it concurrently with another chat.

Give independently maintained landmarks their own source prefabs. Before extracting one, find its full assembly, including separate footprints, roofs, colliders, and attachments. Verify its scene placement and external bindings after extraction. Check which mesh files each editor will modify. Keep geometry specific to one assembly in that assembly's ownership, and coordinate edits to visibly reused meshes.

### Modeling for runtime rendering

Keep source parts editable. In the shared prefab, combine rigid parts that move together, share compatible materials, and are usually visible together. Keep independently moving parts, such as doors and articulated joints, on their own transforms. Keep transparent geometry separate where it needs independent sorting. Preserve colliders and gameplay references when combining render geometry.

Split large static structures into sections that can be culled independently, such as façade bays, terraces, or roof sections. Choose the section boundaries from normal player approaches. Reuse meshes and materials where the appearance calls for it.

Before placing many copies of an asset, review the prefab's renderer count, material slots, and triangle count at the intended viewing distances. For distant LODs, simplify the silhouette and reduce renderers and material slots where practical. For performance changes, compare actual draw counts and frame times along a representative route, and verify the affected gameplay in Play Mode.

### Look-at HUD coverage

Treat the look-at HUD label as part of authoring any new major structure, pavilion, attraction, landmark, concession stand, or washroom. Save its documented or approved display name with the existing `PavilionIdentity` component in the owning prefab. A short description is optional and follows the player-facing wording approval rule. If the identity is uncertain, record the gap and what would resolve it before treating the addition as complete.

Use normal capitalization for words in HUD labels, even when historical signage uses all caps. Preserve the conventional capitalization of acronyms, initialisms, and identifiers such as `UFO H2O` and `BCP 45`.

When replacing or reorganizing a labeled structure, carry its identity forward and recheck its visible surfaces and backing colliders. Use the existing targeting options to limit the label to the intended object. Check from normal player approaches that looking at the object shows the right name and looking at adjacent scenery or away clears it. Include those checks in the change's verification. If Play Mode is unavailable, verify the authored references and report the remaining runtime check.

## Screenshot storage

Save project review and QA captures directly in `Screenshots/Local/`. Reserve `Screenshots/Referenced/` for curated README images. Keep the `Screenshots/` root clear and keep generated screenshots out of `Research/SOURCES.md`.

## Cross-check research with independent sources

When researching a question, seek multiple independent sources that directly address it. Keep looking after the first relevant result. Reposts, crops, and quotations of the same original count as one source. Check what each source actually establishes and where the sources agree or conflict. If only one usable source turns up after a reasonable search, say so and identify what still needs corroboration.

## Historical evidence takes precedence over provisional geometry

When credible evidence of the site in 1986 conflicts with provisional geometry, correct the model. Never distort an evidenced feature to preserve an existing placement, avoid rework, or make a connection fit.

At the first conflict, pause edits that depend on the disputed placement. Identify the independent evidence for each feature involved, including the one already built. A working connection, a passing test or the amount of work invested gives a placement no historical weight. Never trim, omit or move a documented feature to clear an unsupported one.

Before editing, trace the affected feature and its connections to reliable reference points on both sides. Check the date, scale and alignment of the sources. Reassess any provisional geometry that depends on the disputed placement.

Correct affected geometry within the authorized scope and verify the result against the evidence across the full connection. If the correction requires changes outside that scope, explain the conflict and ask before proceeding. Do not shift the discrepancy into a neighboring feature.

Document the sources, what they establish and what remains inferred. If the evidence is inconclusive, keep the uncertainty explicit. Existing geometry alone is not historical evidence.

When period evidence leaves a feature unresolved, use later or present-day evidence as a documented hypothesis where it fits the established historical layout. Record the date and source, what the comparison supports, and which details are inferred. Revisit the inference when period evidence becomes available.

Limit each inference to the portion the sources leave unresolved. Before calling the correction complete, compare the saved model with the evidence at a common scale and orientation. Check both the disputed feature and its neighbors for any visible detail lost or displaced by the correction.

## Verbatim historical text is preauthorized

Within an authorized task, add or correct player-facing text without separate wording approval when reliable historical evidence directly establishes the exact wording for that use. This exception overrides the usual requirement to show the proposed wording and wait for approval.

Record the source and preserve the wording as documented. The usual approval rule still applies to new copy, paraphrases, translations and inferred or illegible portions unless already authorized.
