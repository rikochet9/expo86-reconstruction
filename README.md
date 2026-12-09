# Expo 86 — Digital Reconstruction

A full-site, navigable historical reconstruction of the 1986 Vancouver world's fair.

## Initial direction
- Engine: Unity (recommended; keep data and research engine-independent where practical)
- Scope: the complete 1986 fairgrounds, not only surviving buildings
- Experience: first-person exploration, with later optional free-camera and exhibit interactions
- Historical target: the fair as it appeared during its 1986 operation

## First milestone
Establish a defensible, georeferenced site plan before detailed modeling. Build a greybox of the complete fairground footprint and major circulation routes, then validate it against archival maps and aerial photographs.

## Important historical caveat
Do not assume early master-plan drawings represent the final built fair. The Vancouver Archives notes that some Bruno Freschi archive plans show early versions that differ significantly from the realized site. Track each source's date and status.

## Suggested workflow
1. Build the source register in `Research/SOURCES.md`.
2. Collect the final official site map, aerial photographs, and surviving-as-built site plans.
3. Define a coordinate system and scale using known dimensions and landmarks.
4. Create a full-site greybox before detailed pavilion assets.
5. Model buildings in priority order, recording confidence and evidence for each.
6. Preserve provenance and usage/rights notes for every archival image or drawing.

## Repository structure
- `Research/` — sources, map notes, evidence, rights and confidence tracking
- `Planning/` — milestones, scope and decisions
- `Unity/Assets/Scripts/` — initial runtime scripts
- `Unity/Assets/Scenes/` — scenes to be created in Unity
- `Unity/Assets/Data/` — structured site data

## How to start in Codex
Open this folder as a project and give Codex the prompt in `CODEX_START_HERE.md`.

## Running the calibration milestone
Open the Unity folder in Unity 6000.4.6f1, open Assets/Scenes/Calibration.unity and press Play. Walk using WASD or arrow keys. Hold either Shift key while moving to run. Click in the Game view for mouse look and press Escape to release it. The 10 m strip runs along +Z. The block is 10 m east and 10 m north of the local origin. All geometry is synthetic.

Use Expo 86 > Import calibration fixture to update the three named primitives from Assets/Data/Calibration.json. Their transforms are importer-owned. The player and light are authored in the saved scene.

## Walkable eastern waterfront
Open Unity/Assets/Scenes/EasternWaterfront.unity and press Play to start on the southeastern quay facing the Expo Centre apron. The explorer uses the calibration scene controls. Pale edges follow the four July 1986 traces. Rust-coloured edges span two unresolved gaps so the walking surface stays continuous. The 5 m paving grid, 1.5 m water drop, wall widths and inland and water extents are greybox display choices. Leaving the patch and falling 5 m below the starting height returns the explorer to spawn. The original linework is an inactive editor overlay in the hierarchy. The historical site origin and vertical datum remain open.

The blue strip beside the Expo Centre follows the first 105 m of inferred pedestrian alignment heading north toward BC Place. The faceted dome and stepped base are a provisional exterior study. Continue past the apron along the blue strip to see the landmark from the route.
