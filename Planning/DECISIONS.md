# Decision log

## 2026-12-08
- Scope: entire Expo 86 fairgrounds.
- Initial engine recommendation: Unity.
- Visual target: not yet selected; keep architecture flexible.
- First milestone: historically grounded, full-site greybox.
- Key dependency: validate the final as-built site plan before detailed modeling.

## Approved calibration convention
- Historical horizontal coordinates use NAD83 / UTM zone 10N (EPSG:26910), in metres. Subtract one fixed site origin in double precision before conversion to Unity floats. Unity X is grid east, Z is grid north, and Y is up.
- Select the historical origin and vertical datum when suitable control becomes available. Unknown historical heights remain unknown.
- Calibration.json uses an independent synthetic frame. Every position and dimension in that file is a test fixture. The base top defines local Y = 0.
- Historical feature records will use stable IDs and point, line or polygon geometry with property-level evidence, classification, source locator, date, stage, uncertainty and rights. Unlocated features can retain null geometry.
