# Expo 86 — Digital Reconstruction

Explore Vancouver’s 1986 world’s fair on foot. The goal is to reconstruct the
complete fairgrounds as visitors experienced them, including the routes between
pavilions. The walkable greybox follows False Creek from the Purple Zone and
Expo Centre through East Gate and Highway 86, past BC Place and Cambie Bridge
to the Roundhouse.

![Eastern False Creek with the Expo Centre, East Gate, Highway 86 and BC Place around the basin](Screenshots/Referenced/EasternBasinOverview.jpg)

*The Expo Centre dome sits in the foreground. Follow the curved shoreline past East Gate to Highway 86, with BC Place across the basin.*

![The Expo Centre dome and stepped terraces seen from the plaza](Screenshots/Referenced/ExpoCentrePlaza.jpg)

*At plaza level, the stairs wrap around the base of the dome. The white blocks along the route mark provisional pavilion footprints.*

## Highway 86

![Cars and a submarine tower on the rolling Highway 86 deck beside the elevated monorail](Screenshots/Referenced/Highway86Roadway.jpg)

In SITE’s Highway 86 installation, the road dips into the water and rises
again with cars, boats and aircraft arranged along it. Look across the pool
for the aircraft, then follow the roadway to find the submarine tower and
the small tricycle beside it.

![Looking along Highway 86 past Land Plaza and the monorail toward East Gate and the Expo Centre](Screenshots/Referenced/Highway86Waterfront.jpg)

*Looking back toward the dome, the monorail crosses Highway 86 beside the circular Land Plaza.*

From East Gate Monorail Station, follow the waterfront west to pass beneath
Highway 86. To start at the exhibit itself, open `Assets/Scenes/Highway86Test.unity`
and press **Play**. Both scenes share the same model.

The roadway profile and vehicle spacing are estimates. The [placement notes](Research/SOURCES.md#highway-86-vehicle-placement-evidence)
show which 1986 photographs informed each grouping.

## Across False Creek

![Full extent of the waterfront model from the Roundhouse on the left to the Expo Centre on the right](Screenshots/Referenced/FalseCreekOverview.jpg)

*Cambie Bridge crosses the water on the left. The white roof of BC Place marks the stadium approach near the middle. The edges of the model show where reconstruction currently stops.*

All inline views come from the same `EasternWaterfront.unity` scene.

## Run the project

1. Clone the repository with `git clone https://github.com/rikochet9/expo86-reconstruction.git`.
2. Install Unity **6000.4.6f1** in Unity Hub. Add the cloned project's **Expo 86 - Unity**
   folder and open it. Allow the first import and package resolution to finish.
3. Open `Assets/Scenes/EasternWaterfront.unity` and press **Play**.
   Click the Game view to look around. Move with **WASD** or the arrow keys,
   hold **Shift** to run, hold **Space** for jetpack thrust and press **Esc**
   to release the mouse.

### Ride the monorail

![Visitor view beneath the curved monorail guideway approaching East Gate Station](Screenshots/Referenced/EastGateGuideway.jpg)

In `EasternWaterfront`, ten nine-coach trains share the circuit. One starts at
East Gate with its doors open. Step aboard and move clear of the doorway.
Trains cruise at 20 km/h, wait 31 seconds at each stop and hold their doors if blocked.
Expect a train about every two minutes at East Gate during uninterrupted service.
The table follows the train that starts there for one 20-minute circuit,
excluding pauses and delays.

| Stop | Elapsed ride time |
| --- | ---: |
| East Gate | 0:00 |
| Stadium SkyTrain transfer | 3:20 |
| Stadium Gate at Plaza of Nations | 5:56 |
| Cambie, north platform | 7:49 |
| Yellow Zone near F2 | 11:31 |
| Roundhouse near F9 | 13:40 |
| Cambie, south platform | 16:06 |
| East Gate again | 19:55 |

The direction and timetable are provisional. [Boarding at East Gate](Screenshots/Referenced/WaterfrontMonorail.png) · [Yellow Zone stop](Screenshots/Referenced/YellowZoneTrain.png)

#### Short test ride

Open `Assets/Scenes/MonorailTest.unity` and press **Play**. Walk through an
open door and move clear of the doorway. The train waits eight seconds at
each of two stations and extends the stop if you block a door. Walk between
coaches as the train rounds the oval or step off at the next platform.

Test oval screenshots · [At the platform](Screenshots/Referenced/MonorailTest.png) · [Rounding the curve](Screenshots/Referenced/MonorailCurve.png)

## Contribute and reuse

Start with the [contribution guide](CONTRIBUTING.md), [roadmap](Planning/ROADMAP.md)
and [source register](Research/SOURCES.md). Original code uses the [MIT License](LICENSE).
Original assets and research use [CC BY-NC 4.0](LICENSE-CONTENT.md), which
allows noncommercial sharing and adaptation with attribution.
Third-party sources have separate terms.

This is an independent historical reconstruction of Expo 86. All trademarks
and logos remain the property of their respective owners and are depicted
for historical accuracy. Their inclusion does not imply affiliation,
sponsorship or endorsement.

## Initial direction
- Engine: Unity (keep data and research engine-independent where practical)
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
- `Expo 86 - Unity/Assets/Scripts/` — explorer controls, fall recovery and monorail movement
- `Expo 86 - Unity/Assets/Scenes/` — waterfront, monorail, Highway 86 and calibration scenes
- `Expo 86 - Unity/Assets/Data/` — structured site data

## How to start in Codex
Open this folder as a project and give Codex the prompt in `CODEX_START_HERE.md`.

## Running the calibration milestone
Open the **Expo 86 - Unity** folder in Unity 6000.4.6f1, open Assets/Scenes/Calibration.unity and press Play. Walk using WASD or arrow keys. Hold either Shift key while moving to run. Click in the Game view for mouse look and press Escape to release it. The 10 m strip runs along +Z. The block is 10 m east and 10 m north of the local origin. All geometry is synthetic.

Use Expo 86 > Import calibration fixture to update the three named primitives from Assets/Data/Calibration.json. Their transforms are importer-owned. The player and light are authored in the saved scene.

## Walkable eastern waterfront
Open `Expo 86 - Unity/Assets/Scenes/EasternWaterfront.unity` and press Play to start on the southeastern quay facing the Expo Centre apron. The explorer uses the calibration scene controls. Pale edges follow the four July 1986 traces. Rust-coloured edges span two unresolved gaps so the walking surface stays continuous. The 5 m paving grid, 1.5 m water drop, wall widths and inland and water extents are greybox display choices. Falling more than 5 m below the starting height returns you to your last safe footing, or to the start if none has been recorded. The original linework is an inactive editor overlay in the hierarchy. The historical site origin and vertical datum remain open.

[Podium revisions](Screenshots/Referenced/PodiumBeforeAfter.png)

Follow the pale paving north with the dome on your left. Turn right into the plaza to walk beneath the three East Gate rings and through the curved canopy. Look back west from the far side to see the dome behind the entrance. Continuing north instead leads to the inferred junction 143 m from the apron. The earlier blue [route guide](Research/East-Gate-route.svg) remains disabled in the hierarchy. The [East Gate comparison](Screenshots/Referenced/EastGateAlignment.png) shows the previous scene on the left and the greybox on the right. The gate dimensions, nearby roof blocks and dome exterior remain provisional. See the [source register](Research/SOURCES.md#east-gate-precinct) for the evidence and limits.

Continue north beneath the turnaround to reach [East Gate Monorail Station](Screenshots/Referenced/EastGateMonorail.png) on the waterside. Follow the pale paving around the bend and west across Highway 86 at plaza level. Turn right just after the crossing to walk around [Land Plaza](Screenshots/Referenced/RedZone.png), then head north toward the viaducts. To reach the stadium approach, stay on the main walk beside the twin beams and follow the bend around F31 toward the white roof of BC Place. At the other end of the walk, head south from the Expo Centre along the narrow quay to the Purple Zone pavilion blocks.

The [two Skyrides](Research/SOURCES.md#skyride-alignment-study) run continuously in `EasternWaterfront` during Play Mode. At either Skyride, follow the ramp to the raised platform. Wait for a cabin to open beside the platform, then walk in. Walk out when the door opens at your stop. Both approaches to the West Skyride at the General Motors pier are walkable. The original East alignment guide remains inactive.

See the [basin comparison](Screenshots/Referenced/EasternBasinComparison.png) and [placement notes](Research/SOURCES.md#eastern-basin-and-bc-place-approach). The open areas around the stadium, the monorail crossing height and the route beyond the traced paving are provisional. The scene does not yet show the complete fair boundary.

## Stadium Gate Station

Follow the monorail west from Highway 86. Walk beneath the open plaza frame. Where the paving turns right around F31 toward BC Place, continue toward the stair on the left of the single beam entering the building. The stair leads to the platform. See the [station views](Screenshots/Referenced/StadiumGateComparison.png) and [evidence notes](Research/SOURCES.md#stadium-gate-station).

## From Cambie Bridge to the Roundhouse

![The elevated approach to the Roundhouse, its fan of sheds and the turntable beside the marina](Screenshots/Referenced/RoundhouseApproach.jpg)

Continue west past the Pink Zone and [Cambie Station](Screenshots/Referenced/CambieStation.png).
Look for the marina piers and the fan of sheds around the Roundhouse turntable.
The station near the Roundhouse uses the map reference F9. Its name and platform
layout are still uncertain.

[Roundhouse and marina views](Screenshots/Referenced/Roundhouse.png) · [False Creek crossings](Screenshots/Referenced/TransportCrossings.png)

The reconstruction notes trace the route from [Cambie Bridge](Research/SOURCES.md#pink-zone-and-cambie-bridge)
to [the Roundhouse](Research/SOURCES.md#cambie-to-the-roundhouse) and explain how
the [Georgia and Dunsmuir viaducts, Cambie Bridge and SkyTrain approaches](Research/SOURCES.md#false-creek-transport-approaches)
were aligned across aerial photographs.
