# Codex kickoff prompt

You are helping build a historically grounded, full-site 3D reconstruction of Expo 86 in Vancouver, British Columbia, as it appeared in 1986.

Read `AGENTS.md`, `README.md`, `Research/SOURCES.md`, and `Planning/ROADMAP.md` first.

## Non-negotiable project principles
- Reconstruct the entire fairgrounds and its circulation network.
- Historical accuracy takes priority over visual invention.
- [Historical evidence takes precedence over provisional geometry](AGENTS.md). Correct conflicting placements and check connected features before accepting a fit.
- Clearly distinguish documented facts, reasonable inference, and placeholders.
- Never present an early proposal as an as-built feature.
- Track source provenance and image/drawing usage rights.
- Work incrementally and keep the project runnable.

## First task
Create a Unity project foundation for a large outdoor environment. Before writing substantial code:
1. Inspect the available repository and report what exists.
2. Propose a scalable Unity scene and asset architecture.
3. Define a world-coordinate convention and a data format for site features.
4. Identify the minimum evidence needed to place the site boundary, major paths, water edges, and landmark structures.
5. Implement only a small, testable greybox milestone once the coordinate plan is agreed.

Do not invent exact pavilion coordinates or dimensions. Use clearly marked placeholders until supported by sources.

## Initial target
A walkable full-site greybox with:
- terrain/site base
- False Creek shoreline
- major pedestrian routes and plazas
- major fixed landmarks and surviving structures
- placeholder pavilion footprints
- first-person movement and basic collision

Do not begin detailed pavilion interiors until the complete site layout is validated.
