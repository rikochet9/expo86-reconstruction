# Expo 86 reconstruction

## Parallel authoring

Each zone chat owns its zone prefab in `Assets/Data/Fairgrounds/` and the attractions and local paths assigned to that zone. Open the owning prefab in Prefab Mode. For an existing nested attraction, edit its source prefab directly. Edit the zone parent when adding or positioning an attraction. Keep reusable pavilion assets at their existing paths.

Infrastructure owns the shared shoreline, terrain and connecting paths in `SharedInfrastructure.prefab`, and roads, bridges and station approaches in `TransportApproaches.prefab`. Transportation owns `CrossZoneTransit.prefab` and the service prefabs for vehicles, tracks and stations. Keep each service's authoring tool and prefab under the same ownership. Integration owns the playable Expo86 scene, player, and connections between owners, including the monorail controller's links to station platforms. Coordinate endpoints and references before changing a connection.

Record new local evidence and progress in the corresponding file under `Research/Zones/`. Use the shared source register for site-wide evidence. Check the files a builder writes before running it concurrently with another chat.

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

Limit each inference to the portion the sources leave unresolved. Before calling the correction complete, compare the saved model with the evidence at a common scale and orientation. Check both the disputed feature and its neighbors for any visible detail lost or displaced by the correction.

## Verbatim historical text is preauthorized

Within an authorized task, add or correct player-facing text without separate wording approval when reliable historical evidence directly establishes the exact wording for that use. This exception overrides the usual requirement to show the proposed wording and wait for approval.

Record the source and preserve the wording as documented. The usual approval rule still applies to new copy, paraphrases, translations and inferred or illegible portions unless already authorized.
