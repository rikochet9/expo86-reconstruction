# Red Zone

Earlier evidence is in the [historical register](../SOURCES.md). Record new Red Zone sources and progress here.

### Looping Starship boarding frontage

Press E during the upright stop from the 37 m wide, 23 m deep area covering the ride footprint and about 4 m beyond each edge. The editable bounds are on the attraction prefab and appear as a cyan outline when the ride is selected. The same landing handles exits. Unity Play Mode accepted boarding at 18.3 m to either side, rejected it at 18.7 m, and passed the inversion, blocked-exit and grounded-exit checks.

### Starship shuttle body

The 1989 Georgia photo shows the rounded cockpit, swept tail and open passenger rows. The Expo photo supplies fair-era context. The replacement mesh interprets the curved longitudinal profile and uses ten rows of five seats. The exact dimensions, row arrangement, paint and support mechanism remain provisional. The existing pivot, frame and ride cycle remain in use. The seated marker moved 0.55 m lower and now faces toward the nose and slightly outboard. [Georgia archive photo](https://dlg.usg.edu/record/gsu_ajc_13044) · [Expo photo](https://bobbea.com/expo-86/rides_files/star1.jpg)

Unity verified the parked exterior and seated view. A 360-degree sweep tested 1,084,680 moving mesh vertex positions. No external or fixed-frame overlaps were detected outside the axle allowance. The frontage passed in both directions, and boarding, mouse look, inversion and grounded exit passed on the updated prefab.
The next hull pass increased mid-body shell depth from 0.82 m to 1.53 m and cockpit height above the section centreline from 0.84 m to 1.18 m. These are modelling estimates. Unity verified 1,085,760 sampled moving vertices over a full rotation, and both frontage walks passed.

The updated ride loops nose-first. The cockpit and tail shells were enlarged, the windows follow the cockpit surface, and independent lattice members end at the cockpit and tail. There is no bracing between the front and rear lattices. Dimensions remain provisional. The Unity sweep passed at 1,350,000 sampled moving vertex positions, and both frontage walks passed.

The parked passenger floor is approximately 4.1 m above grade at mid-body. The current 0.84 m pad does not connect to it. E transfers the player between grade and the seat. The historic boarding deck location and height remain to be checked against photographs.
The axle and moving assembly were lowered 0.9 m to a 16.1 m pivot. The parked floor is now approximately 3.2 m above grade, about 2.4 m above the existing pad. The full sweep found a minimum moving vertex height of 1.13 m and no sampled overlap. The frontage and Play Mode boarding and exit checks passed.


### Scream Machine demonstration

Four editor-visible cars follow the existing 337.6 m greybox track. The revised cycle takes 51.9 seconds to travel and pauses 8 seconds at the station. Car geometry, timing and lift speed are estimates. The existing track and its collider are retained. This initial pass was view-only.

In Unity, the prefab loaded in the playable scene. Edit Mode showed the parked train and Play Mode showed inversion. A sweep sampled the lead car at 1,352 positions, including 59 inverted positions, with no sampled overlap against external colliders. The frontage walk passed in both directions. The sweep excluded the coaster's own track and structure.

The revised train uses an estimated 3.4 m/s powered lift. After the last car crests, a gravity and drag calculation uses the average elevation of all four cars. The train reaches 20.3 m/s before braking over the final 23 m. Timing and resistance are estimates for this display. Unity verified the revised speed profile, sampled clearance and both frontage walks.

Scream Machine now uses the shared seated-ride interaction. E transfers between the station platform marker and the lead seat during the 8-second stopped interval. The rail offsets through the loops keep clearance from the seated camera and preserve the track centreline. Unity checked 1,352 camera positions with a 0.15 m radius, plus boarding, seat following, denial of in-motion exit, grounded return, the frontage walks and Starship boarding regression.

The station platform now has a provisional 2.8 m wide stair rising 3.6 m over 20 treads, with handrails and platform edge guards. The boarding marker moved to the deck. Unity tested both walking directions and stopped-train boarding and exit in Expo86.unity.

The lead-car seat marker was raised 0.68 m so the camera is 0.68 m above the cushion. Unity verified the seated view, all 1,352 camera clearance samples, boarding and deck exit.

### Starship pendulum motion

The Starship integrates gravity, motor torque and braking at 120 Hz. The effective inertia, motor and brake settings are estimates. The motor builds momentum through swings, drives one nose-first loop and then brakes through decreasing swings. The boarding stop begins once the shuttle is within 0.69 degrees of upright and below 1.04 degrees per second. The final 0.8 second docking blend matches the incoming speed and reaches upright at zero speed before the 10 second hold. Unity Play Mode measured a 57.5 second total cycle, approximately 40 degrees per second at inversion and 90 on the descent. Five direction reversals followed the loop. Two consecutive cycles passed with the rider seated and mouse look working, followed by a grounded exit.

### Looping Starship operating reference

Coaster College interviews a former Kings Dominion Berserker operator at 4:31–5:48. They describe boarding through platform gates, bench rows, automatic lap bars plus manually lowered shoulder restraints, multiple inversions, and manual alignment to marks at the platform before release. This is firsthand evidence for Berserker. The Expo ride account independently describes progressively larger swings into a full inversion, with the first turn possible in either direction. The documents leave the number of Expo inversions, stopping sequence, restraint configuration and boarding deck dimensions unresolved. The 1989 Georgia photo is a geometry reference for the shuttle and visible access stairs. It does not establish the Vancouver boarding layout. The video describes the later Texas attraction as a combination of two rides, so its body and structure require separate corroboration before reuse.

- [Coaster College operator interview](https://www.youtube.com/watch?v=uLzVpgLQERQ&t=271s)
- [Expo ride account](https://bobbea.com/expo-86/rides.html)
- [Georgia archive photo](https://dlg.usg.edu/record/gsu_ajc_13044)

### Vancouver Starship onboard footage

The Vancouver home movie gives a direct passenger view at about 1:52 and 2:09. The visible rows have broad, pale transverse seat backs and there is an upright square-mesh screen ahead of the camera. The revised gondola has continuous backs across all ten rows. The screen was removed because its location was inferred without sufficient evidence. Unity checked the unobstructed seated view, both frontage walks and 1,350,000 sampled moving vertex positions across a full rotation without detecting an overlap. The 1989 Georgia side photograph independently shows the exposed transverse rows and open passenger bay. The film has a strong colour cast and does not establish an exact paint colour, row count, screen dimensions or original boarding deck height.

- [Vancouver onboard view at 1:52](https://www.youtube.com/watch?v=-jhuHBpeSTg&t=112s)
- [Vancouver inverted view at 2:09](https://www.youtube.com/watch?v=-jhuHBpeSTg&t=129s)
- [1989 Georgia side view](https://dlg.usg.edu/record/gsu_ajc_13044)
