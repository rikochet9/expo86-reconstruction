# Expo 86 research source register

## Redistribution review · 8 December 2026

The initial 178 tracked files include two shoreline CSVs, one registration
diagram, written observations and Unity reconstructions. No archival photo,
scan or embedded raster image was found. Links identify the source owners'
materials. The [content license](../LICENSE-CONTENT.md) covers our original
contributions only.

- **Eastern-shoreline.csv, Western-apron-retrace.csv and Eastern-site-registration.svg** use
  observations from GeoBC roll BC86039, frames 148–149. The registration also
  uses City of Vancouver 2022 orthophoto control. [GeoBC's FAQ](https://openmaps.gov.bc.ca/thumbs/kmlviewer_help/wimsi_faq.html)
  requires permission to publish or commercially use preview images. It does
  not settle reuse of manual traces. Before public release, confirm terms for
  the traces, City control and downstream shoreline geometry, including
  EasternShorelineReview.prefab and the waterfront scene.
- **Expo Centre and Highway 86** are modeled from published views. The project
  licenses its own modeling work. Check any rights in the underlying exhibit
  designs, especially the Highway 86 installation, before public distribution
  of models or screenshots. Keep reference photographs and plans external.
- **Software** uses Unity packages through the package manifest. The two
  shaders reference UnityCG.cginc from the editor. Unity supplies those
  dependencies under its own terms.

## Priority sources

### 1. City of Vancouver Archives — Bruno Freschi records
- URL: https://www.vancouverarchives.ca/2026/10/15/expo-86-designers-records-now-available/
- Reference: AM1672
- Why it matters: Freschi was responsible for the Expo 86 master plan. The fonds documents the design process, conceptual sketches, iterations and hundreds of site-model photographs.
- Caution: the Archives explicitly notes that some early plans differ significantly from the site as built.
- Next action: inspect the fonds catalogue and identify final/as-built drawings, model photographs, site plans and pavilion documentation.

### 2. Expo 86 — Looking Back: interactive site archive
- URL: https://www.greatervancouverparks.com/EXPO86_theSite.html
- Why it matters: interactive zone map, pavilion locations, photographs, floor plans and pavilion guides.
- Next action: use as a discovery index; independently verify important dimensions and locations.

### 3. Architectural Record, July 1986
- URL: https://www.usmodernist.org/AR/AR-1986-07.pdf
- Why it matters: contemporary architectural coverage, site plan, project descriptions and photographs.
- Next action: inspect the site plan and relevant pavilion articles; record page numbers and source credits.

### 4. Museum of Anthropology / UBC archival catalogue
- URL: https://musa-csl-edu003.moa.ubc.ca/index.php/expo-86
- Why it matters: archival photographs of BC Place, Canadian Pavilion, site/plazas and other exhibits.
- Next action: catalogue relevant image records and access/reproduction conditions.

### 5. Canadian Centre for Architecture — Ontario Pavilion
- URL: https://www.cca.qc.ca/en/archives/218037/cornelia-hahn-oberlander-fonds/366409/landscape-architecture-projects/368775/ontario-pavilion-expo-86-vancouver-british-columbia-1984-1986
- Why it matters: project records include specifications, notes, correspondence, photographs, design development and working drawings.
- Next action: determine which records can be consulted or reproduced.

### 6. Canadian Architectural Archives — Hong Kong Pavilion
- URL: https://searcharchives.ucalgary.ca/hong-kong-pavilion-expo-86-vancouver-1-2
- Why it matters: architectural drawings by Bing Thom Architects, including plans.
- Next action: locate related files and usage conditions.

### 7. Museum of Vancouver — Expo 86 site plan object
- URL: https://openmovportal.ca/argus/final/Portal/Main.aspx?component=AAFG&record=2e58c44a-d1f8-402b-bf13-4c0768430766
- Why it matters: site plan object dated 1985–86.
- Next action: inspect image details and rights statement.

## Research rules
For every source, record:
- creator/institution
- title and date
- what it depicts
- whether it is proposal, construction-stage, or as-built
- known scale/dimensions
- geographic control points
- copyright and reproduction conditions
- confidence level for any measurements extracted

Do not scrape or incorporate archival images into a public build without checking permissions.

## Historical site registration — first evidence pass

### Evidence map
Schematic only. Spacing carries no scale. Labels indicate documented localities. Every perimeter, individual route and water-edge vertex is still unresolved.

    BURRARD INLET                 Canada Place / Canadian Pavilion
                                             |
                                   downtown Vancouver
                                             |
    FALSE CREEK        western grounds — BC Place vicinity — Expo Centre
                       <---------- main fairgrounds region ---------->

The July 1986 issue describes the detached Canada Place complex and False Creek grounds together. Its drawing is useful for cross-checking relative arrangement. July is the publication date. The drawing's survey date and scale remain unverified. [Architectural Record, printed p. 123](https://www.usmodernist.org/AR/AR-1986-07.pdf#page=127). The City Archives identifies the Expo Centre in Ernie Reksten's August 1986 photographs, including 2010-006.440. [City Archives collection notes](https://www.vancouverarchives.ca/2016/04/28/our-expo-86-holdings/).

### Sources and permitted use
- **MOV H2016.22.15.** The catalogue gives 1985–86 as the period of use and **15 March 1985** as the publication date. This pre-opening sheet identifies 68 attractions. The listed dimensions describe the paper. Survey scale is unknown. MOV flags possible third-party copyright and directs users to secure necessary permissions. [Museum catalogue](https://openmovportal.ca/argus/final/Portal/Main.aspx?component=AAFG&record=2e58c44a-d1f8-402b-bf13-4c0768430766).
- **City FOI release 2024-223, PDF p. 12.** Retrospective reproduction of a False Creek aerial captioned 1986. Exact exposure date, original frame, geometry and reproduction rights remain unconfirmed. Use for visual comparison only. [City release](https://vancouver.ca/files/cov/2024-223-release1.pdf#page=12).
- **City orthophoto 2022.** Modern reference in EPSG:26910, acquired 6 June–1 July 2022, with 7.5 cm pixels. Pixel size alone cannot establish historical positional accuracy. Measure only ground details independently identifiable in the older material. [Dataset and terms](https://opendata.vancouver.ca/explore/dataset/orthophoto-imagery-2022/).
- **GeoBC air photo centres.** Search film roll, frame and exposure date for an operating-season vertical image. A frame centre locates the photograph. It cannot stand in for a measured ground point. Check image-specific rights before reproducing any frame. [Index metadata](https://delivery.maps.gov.bc.ca/arcgis/rest/services/whse/bcgw_pub_whse_imagery_and_base_maps/MapServer/34).

### Candidate control-point table
These are search targets inferred from the geography. All four lack a matched historical pixel and a verified modern easting/northing. No image has been copied into the project.

| Role | Candidate detail on the False Creek sheet | Acceptance condition |
|---|---|---|
| Fit, west | Granville Bridge, a fixed pier corner | Identify the same structural corner at the same elevation in both epochs. Reject a deck edge or shadow. |
| Fit, north | BC Place, a ground-level exterior structural corner | Confirm continuity through stadium alterations and visibility at ground level. Exclude roof outlines. |
| Fit, east | Expo Centre, a ground-level foundation corner | Distinguish the original base from subsequent additions. Exclude the projected dome centre. |
| Independent check | Cambie Bridge, a fixed abutment corner | Confirm the same corner and elevation in both sources. Withhold from fitting. |

Use the three fit points only if their spread and non-collinearity support the mapped area. Record frame identifier, pixel coordinates, reference facet, easting and northing for each. Predict the fourth point and report its horizontal distance from its measured reference position in metres. Canada Place requires separate local checks before extending any registration there. At present 0/4 points are measured, the check error is unknown, and the historical Unity origin remains open.

**Indexed operating-season flight.** GeoBC's centroid service returned seven frames on roll **BC86039**, exposed **6 July 1986** at nominal **1:5,000**, for centres within 49.269–49.279° N and 123.098–123.120° W. Frames **148–151** form the northern group and **190–192** the southern group. This search window samples the central/eastern grounds. Frame footprints, image detail, overlap and western coverage still need inspection. The thumbnail for frame 192 could not be opened through the web reader. Original scan reproduction rights remain unconfirmed. [Repeat the seven-frame catalogue query](https://delivery.maps.gov.bc.ca/arcgis/rest/services/whse/bcgw_pub_whse_imagery_and_base_maps/MapServer/34/query?where=PHOTO_YEAR%3D1986&geometry=-123.12,49.269,-123.098,49.279&geometryType=esriGeometryEnvelope&inSR=4326&spatialRel=esriSpatialRelIntersects&outFields=FILM_ROLL,FRAME_NUMBER,PHOTO_DATE,SCALE,THUMBNAIL_IMAGE_URL&returnGeometry=false&f=pjson).

### Frame 148 eastern-site registration

All seven GeoBC previews were readable by direct download. Frames 148 and 149 show the Expo Centre, eastern basin and northern street grid. Frame 149 also shows BC Place. Frame 150 includes the stadium and Cambie Bridge, and 151 cuts off part of the stadium. Frames 190–192 look in the opposite direction on the sheet. Frame 148 gave the clearest combination of street grid and eastern waterfront for this first check. [Original 1250 × 1250 frame 148 preview](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg).

Measured visually at road centreline intersections. A and B are the western and eastern crossings of the same east–west street, C is the central north–south arterial crossing immediately south of the viaduct decks, and D is the junction one block northeast of C. D was excluded from the affine fit. Road centres can shift with street works. These are provisional image ties pending structural or surveyed control. Historical pixels below use a 1000 × 1000 resize of the whole preview. Both views use upper-left origin, X right and Y down. Modern pixels use a 1000 × 1000 resize of the 1536 × 1536 City mosaic. At zoom 17 it spans columns 20713–20718 and rows 44856–44861 inclusive. Convert pixel centres through Web Mercator to UTM zone 10 using GRS80 and approximate WGS84/NAD83 coincidence. Datum realization and epoch offsets are unresolved. [City 2022 tile service and credits](https://tiles.arcgis.com/tiles/qrcTTRTwUoS8N47o/arcgis/rest/services/Orthophotos_2022/MapServer).

| Point | 1986 pixel | 2022 pixel | Easting (m) | Northing (m) |
|---|---|---|---:|---:|
| A | 280, 164 | 344, 155 | 492409.1 | 5458640.1 |
| B | 711, 166 | 768, 162 | 492917.3 | 5458631.1 |
| C | 562, 508 | 617, 500 | 492735.8 | 5458227.4 |
| D | 732, 426 | 789, 419 | 492942.1 | 5458323.9 |

D predicted (492937.6, 5458322.1) m. Independent horizontal discrepancy **4.8 m**. One check cannot estimate site-wide accuracy. All four points are north of the eastern basin or beside its northern approach. The waterfront is outside the fit triangle. The straight eastern quay face is visible as a candidate line. The curved Expo Centre apron, floating structures and southern edge require separate interpretation. Pedestrian widths and internal plaza boundaries remain unresolved. Secure independent waterfront control before importing historical geometry. [Measured sketch](Eastern-site-registration.svg).

### Independent waterfront check E

Picked the land-side outline where the straight quay immediately north of the Expo Centre meets the outer curve of the apron. Both epochs show this distinctive junction. The comparison supports continuity of the plan outline. Reconstruction or refacing of the wall between epochs remains possible. The dome roof, shadows, floating platforms and instantaneous waterline were excluded. The earlier sketch included an offset linear feature offshore. Its dashed line now shows only the short visible quay face adjoining E.

| Source | Native reading (column, row) | Pixel in the preceding 1000 × 1000 convention |
|---|---|---|
| BC86039-148, full 1250 × 1250 preview | 417, 995 | 333.50, 795.90 |
| City 2022, original 1536 × 1536 mosaic | 592, 1198 | 385.24, 779.77 |

A–C were held fixed. Historical prediction **(492461.5, 5457889.1) m**. Modern reference **(492457.6, 5457893.3) m**, using local linear interpolation of the previously projected City reference pixels. Prediction minus reference **(+3.9 m east, -4.3 m north)**. Horizontal discrepancy **5.8 m**. Manual identification and any physical change contribute to this difference. E tests one local feature outside the fit triangle. It supplies neither a correction for the whole shoreline nor a surveyed origin. [1986 frame](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) · [2022 City tile service](https://tiles.arcgis.com/tiles/qrcTTRTwUoS8N47o/arcgis/rest/services/Orthophotos_2022/MapServer).

### Eastern shoreline linework

[Eastern shoreline layer](Eastern-shoreline.csv) contains four open WKT LineStrings in NAD83 / UTM zone 10N, metres, easting first. To inspect in GIS, import the CSV as delimited text, choose WKT geometry from the wkt column and assign EPSG:26910. The registration sketch shows the same vertices. Native source pixels use (column,row) from the top left of frame 148. Coordinates are rounded to 0.1 m for reproducibility. The observations support metre-scale interpretation only.

Each line follows the visible built outline in the 6 July image. Frame 149 confirms the corresponding edge by shape and context in the same flight. It supplies a second view without an independent ground-position check. Geometry classification is inferred, with moderate confidence in edge identity. The 5.8 m discrepancy applies at E, the junction of EC-Q01 and EC-A01. The western apron shadow, transitions into adjoining structures and quay sections behind moored objects remain gaps. The layer contains horizontal geometry only. Rights for redistribution of archival imagery remain unconfirmed. [GeoBC frame 148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) · [GeoBC frame 149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg).

### Expo Centre exterior massing evidence
The July 1986 aerial pair BC86039-148/149 establishes the dome and apron relationship. Its roof centre is elevated and subject to displacement in each frame. Tie the centre to ground-level features before placing a model. The August 1986 Reksten photograph 2010-006.440 is a period elevation reference. [City Archives](https://www.vancouverarchives.ca/2016/04/28/our-expo-86-holdings/).

Two published measurements have limited applicability. Canada Commerce identifies 27 m as the OMNIMAX screen width. Architecture describes 120 feet (36.6 m) in its account of Freschi’s original display concept, then describes the realized faceted stainless-steel exterior and white steel supports. Confirmation of the built shell span and base elevation still requires a dimensioned section or independent measurement. Both publications are research references; image reuse rights remain unconfirmed. [Canada Commerce, May/June 1985](https://publications.gc.ca/collections/collection_2026/isde-ised/c12-55/C12-55-1985-6-eng.pdf#page=17) · [Architecture, September 1986](https://www.usmodernist.org/AJ/A-1986-09.pdf#page=24).

### Expo Centre apron to northbound corridor

BC86039-148 and -149 show a pale, curved circulation space east of the Expo Centre between the apron and the curved structures farther east. The first walkable alignment follows its interior for 105.3 m. The seven frame-148 native pixel picks, from the apron northward, are (463,1034), (455,1016), (446,992), (441,970), (440,951), (442,937) and (446,928). Apply the frame-148 affine registration above. The second image corroborates the corridor's shape. The centreline through the open paving is inferred. Its 1.5 m blue strip is an orientation overlay of arbitrary width. The north endpoint is a modelling limit. The continuation to BC Place remains unresolved. [July frame 148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) · [July frame 149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg).

**Expo Centre exterior study.** Estimated centre of the circular apron/base from frame 148 at native pixel (402,1040), or about 492447 E, 5457847 N in EPSG:26910. The working centre lies roughly 14 m west and 43 m south of apron junction E. Accuracy of the offset is unmeasured. The outer shell is elevated and displaced in the two aerial views. Its apparent span is roughly 40–50 m on the ground-plane scale. The 44 m display diameter is provisional. In Reksten's 1024-pixel-wide August photograph the shell spans about 233 pixels, with about 180 pixels from its crown to its lower rim. That proportion sets the 34 m shell height in the review model. The revised greybox retains a provisional 54 m lower diameter. Six 1.2 m rises with 1.7 m radial setbacks give the platform profile a roughly 35-degree pitch. A separate 4 m support ring puts the shell seat 11.2 m above the apron. These choices interpret the stepped silhouette in the photograph. Tier count, dimensions and facet pattern are placeholders. Absolute height, structural dimensions and vertical datum remain unresolved. Source imagery was used for study only. Redistribution rights remain unconfirmed. [City Archives, Ernie Reksten, 2010-006.440](https://www.vancouverarchives.ca/2016/04/28/our-expo-86-holdings/).

### Western apron recess
The walking surface uses a provisional 32 m radius around the 27 m radius lower Expo Centre base, with short returns to the fixed EC-A01 and EC-A02 endpoints. This models the interpreted inset along the water side of the building. The 5 m nominal radial clearance is a walkability choice. No archival measurement establishes this width. The original shoreline register retains its evidence gap.

### Expo Centre exterior cross-check from additional views

- Gregory Melle (CanadaGood), GM_17031, catalogued as Expo 86, Vancouver, 1986. This close oblique view shows five large illustrated panels, intermediate stair landings with pale rails, dark horizontal openings, an external mast-and-brace structure, and an apron projecting over the water on visible supports. The model uses five plain colour panels and approximate landings. Panel angles, bay depths and dimensions are inferred. The apron underside and supports still require reconstruction. [Photographer’s item](https://www.flickr.com/photos/canadagood/3069595766/).
- Melle, GM_17015 and GM_16800, Vancouver, 1986. The bridge view independently shows pale dividers between stepped waterfront bays. The Marine Plaza view establishes the dome’s distant silhouette within the fair. Neither supplies a measured section. [Bridge photograph](https://www.flickr.com/photos/canadagood/3068753815/) · [Marine Plaza photograph](https://www.flickr.com/photos/canadagood/3068537757/).
- The East Gate photographs reproduced on printed page 22 show the dome's relationship to the entrance rings and elevated circulation. The sample page does not establish the exposure dates or individual photographer. [Published East Gate views](https://www.worldsfairphotos.com/expo86/sample-pages.pdf#page=4).
- City Archives 2011-010.1947.13, Tillicum in front of the Centre. This angle shows external stairs, projecting panel bays, a braced frame and a raised apron with visible piles. Cranes are present and the linked caption gives no exposure date. Use for structural comparison only until dated. Reksten 2010-006.409-4 shows some framing from the gondola; 2010-006.389 looks away from the Centre. [Heritage Foundation gallery and archival IDs](https://placesthatmatter.ca/location/expo-legacy-science-world/).

The latest greybox uses the shallow stepped face from Reksten, the contrasting display face from Melle and a simplified pale exterior lattice. Terrace pitch is retained. The placeholder shell seat is now 15.6 m above the apron, with a 2 m glazed podium and a deeper upper gallery accounting for the change. These are proportional estimates. Framing layout, historical panel illustrations, unseen sides and world-space orientation are not validated. No archival photograph or artwork was embedded in Unity. Public reproduction rights for these sources remain unconfirmed.

### Lower building to sphere proportion
In Reksten 2010-006.440 the visible building spans approximately 380 pixels below a roughly 233-pixel shell (about 1.6 times as wide). In Melle GM_17031 the display façade continues beyond the right edge; its visible width is at least about 1.7 shell widths. These are image-plane comparisons across different viewpoints. They constrain the silhouette but do not uniquely determine the footprint. [Reksten](https://www.vancouverarchives.ca/wp-content/uploads/2010-006.440-1024x687.jpg) · [Melle](https://www.flickr.com/photos/canadagood/3069595766/).

The revised greybox expands the 54 m lower tier to 74.5 m east–west under the provisional 44 m sphere. The lower tier is centred east–west under the dome, extending 37.26 m each way. The provisional western arc was shifted 10.26 m seaward, with returns tapering to the original two traced endpoints. Midpoint clearance is approximately 5 m. The across-water render shows a lower building about 1.7 times the visible sphere width; the display-side render shows about 1.6 times. The asymmetric footprint, particularly its inland depth, remains inferred.

The north wing's provisional outer face was pulled back 7.38 m to restore continuous apron access to the north quay. This is a walkability adjustment to the estimated building footprint. The EC-A01 and EC-Q01 source traces remain fixed.

Current apron revision: the centred circular lower tier is 74.52 m in diameter under the provisional 44 m shell. A separate 39.5 m-radius inferred waterfront arc meets the two original measured endpoints through short returns. Nominal radial clearance on the recessed arc is 2.24 m. These figures are greybox choices, superseding the earlier 5 m target and oblong tier.

### Southern apron shoulder correction
A close comparison of BC86039-148 and -149 shows a distinct shoulder between the southern outer apron and the narrower curved deck. The earlier EC-A02 endpoint (373,1071) falls inside the bright deck. The outer tip is approximately (364,1071) and the inner corner approximately (373,1066) in native frame-148 pixels. The new study traces the outer curve, return and visible recessed edge independently of the Unity geometry. The shadowed portion has greater uncertainty. Use this study in preference to the earlier southern picks. The earlier 0.7 m model seam is unsupported. [Trace and projected coordinates](Western-apron-retrace.csv) · [Frame 148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) · [Frame 149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg).

The saved EasternWaterfront scene now uses the western retrace, including the 9.7 m southern shoulder. It supersedes the 39.5 m synthetic arc. The round base and shell move together 7.9 m east of the earlier estimated centre, the smallest eastward shift tested at 0.1 m increments that gives the 37.26 m-radius base at least 3 m of horizontal clearance against the traced polyline. This is a provisional scene fit, not an independent measurement of the building centre.
The five display bay panel centres follow the inferred outer face of the lower tier at a model radius of 37.26 m. Their individual positions and spacing are provisional. [1986 display-side photograph](https://www.flickr.com/photos/canadagood/3069595766/).

### Expo Centre deck and projecting display frontage

The July 6 aerials constrain the outer walking-deck line and the southern return. Melle’s July 31 display-side photograph shows bays in front of the lower building and open space between apron piles. Reksten’s August view shows the stepped waterfront face. The visitor map’s black crescent has no verified correspondence to a wall or measured shadow boundary. [Aerial trace](Western-apron-retrace.csv) · [Melle GM_17031](https://flickr.com/photos/canadagood/3069595766) · [Reksten 2010-006.440](https://www.vancouverarchives.ca/2016/04/28/our-expo-86-holdings/).

The western terrace recess spans the bearings of the two ends of the traced western apron recess (34.3 degrees south of west to 43.5 degrees north of west). The lower four tiers step inward by up to 4.692, 3.519, 2.346 and 1.173 m respectively. At due west the lowest model radius is 32.568 m. At due south it is 37.26 m. The maximum inset equals two existing model terrace steps. Its depth, transitions and vertical taper are provisional interpretations, not surveyed dimensions. The glazed podium, fascia, collision meshes and western divider geometry follow the revised tiers. The 0.42 m deck fascia and 52 illustrative piles on the apron sections represent the open underside. Pile count, diameter (0.48 m), spacing and inset are placeholders. No source imagery was incorporated into the model.

### Centred apron and western terrace cutout

The current scene supersedes the earlier eastward clearance shift and tapered western inset. A shared-centre circle fit to the registered EC-A01/EC-A02 outer apron points and the western recessed-edge points gives local Unity X/Z (-52.52, 45.02) m with separate mean radii of 45.85 m and 36.69 m. The dome and building use that centre; the traced apron retains its original vertices. This is a fit to aerial interpretation. The lowest terrace has a constant model radius of 32.568 m through the western cutout and 37.26 m elsewhere, joined by radial faces. The lower four tiers retain their respective inset depths. The two returns lie 44.09 degrees south and 58.37 degrees north of west. Each sits 5.39 degrees beyond its corresponding inner apron corner to allow walking around the corner. Depths and return placement are provisional. The saved-scene character-controller check passed in both directions.

### Apron width check

Radial distances from the saved lowest terrace to the registered deck outline are approximately 7.9 m due north (EC-A01), 4.1 m due west (recess-visible-edge), and 8.6 m due south (south-outer-apron). These use the model centre (492447.48 E, 5457845.02 N) and linear interpolation between traced vertices. They describe model geometry before local obstructions. On frame 148 at native column 402, the northern deck edge is near row 994 and a strong tone change near rows 1002–1004. At roughly 0.95 m per pixel, the apparent band is about 8–10 m; the inner edge at deck level is uncertain. On the western recess shadow obscures the foot of the terraces, and the southern bays and stairs overlap the deck in projection. Frame 149 corroborates the deck shape. Melle GM_17031 shows occupied space for tables and umbrellas beside the display bays. Neither the oblique photograph nor the bright strip establishes a uniform historical walkway width. The model's outer edge and provisional building envelope should be tested separately.

### Western apron seating fit

The current western cutout uses a 30.28 m lowest terrace radius, replacing 32.568 m. The shared centre, traced deck edge and radial returns retain their established positions. The lower tiers, corresponding fascia, podium and dividers follow the revised cutout. This is a provisional use-based fit. Melle GM_17031 documents tables and open circulation on the apron. The photograph does not measure the width or locate individual tables on the western arc. The scale test reserves 0.5 m beside the rail and 2.5 m for occupied seating. Across the eight traced recess segments the conservative minimum distance to the fascia is 6.005 m, leaving 3.005 m on the building side. A Play Mode controller traversed this aisle in both directions with temporary seating colliders. The eight test stations are verification fixtures. [1986 photograph](https://flickr.com/photos/canadagood/3069595766)

### Western apron transitions

The visitor map shows broad shoulders at both ends of the western curved apron. The saved model uses the aerial-traced outer deck and places the projecting terrace returns 8.0 m in plan from each inner deck corner, comparable to the adjacent 7.9–8.6 m apron widths. The previous return clearances were 3.44 m north and 3.43 m south. The new bearings are 65.58 degrees north and 51.37 degrees south of west. The five display bays rotate together 9.8 degrees around the dome toward the southeast, increasing the minimum projected distance from the southern corner to the southwest bay assembly from 1.93 m to 8.01 m. Bay proportions and spacing are retained. The 8 m dimension is a greybox interpretation, not a measurement taken from the illustrated map. Terrace dividers still project locally to 6.60 m from the northern corner and 6.22 m from the southern corner. Both the rail-side and building-side walking lines were traversed in both directions using the saved scene in Unity Play Mode.

### Display panel elevation and stair projection

In the central part of Melle GM_17031 the panels span about 105–110 vertical image pixels. The visible band below them is about 55–60 pixels down to the deck at the facade, while the lower stair landing is about 30–35 pixels above it. These oblique proportions motivate the model heights of 4.50 m to the panel bottoms and 2.60 m to the landing undersides with the existing 8.30 m tall panel placeholders. The four flights and their guards occupy the four gaps between the five display frontages. Panel faces project 0.20 m from their backing wall and the outermost stair parts project 0.60 m from the line joining adjacent frontage corners. These depths are provisional. Stair components remain visual greybox geometry. [Melle, July 31, 1986](https://flickr.com/photos/canadagood/3069595766)

## Highway 86 vehicle placement evidence

- The July 1986 Architectural Record photographs on printed page 129 show the vehicles between the fountain and the rounded trailer. The upper-right view locates the roof-carried boat, twin-hull sailboat, cabin boat, outer car and smaller cycles relative to each other. The accompanying text on page 128 identifies a four-door Mercedes behind a Jeep. The prefab uses simplified silhouettes and estimated along-road distances. [Article and photographs](https://www.usmodernist.org/AR/AR-1986-07.pdf#page=132)
- S. Lasiuk's August 24, 1986 photograph shows the canopy-topped tracked vehicle below the rear-spare utility vehicle. Its make and exact station are unresolved. [Visitor photograph](https://www.flickr.com/photos/76277389@N00/5176170044/)
- The harbour-facing view shows the submarine tower on the far side of the rounded sedan. The July 1986 article identifies a small tricycle beside the submarine. Their modeled station of 52 m from shore is estimated. [Harbour-facing view](https://commons.wikimedia.org/wiki/File:Hwy86-2.jpeg) and [tower detail](https://commons.wikimedia.org/wiki/File:Hwy86-7.jpeg). The wheelchair and space exhibits still lack verified deck locations. The drawing collection catalogue describes 193 sheets from 1984–85. Individual sheets require comparison with installation photographs. [Architect's archive](https://searcharchives.ucalgary.ca/boak-alexander-fonds)

- In the upper-right photograph of [SITE’s endpoint collage](https://images.squarespace-cdn.com/content/v1/60e4723671ff06642ecfe8c9/52f6924a-8d60-44a0-8437-a1f852422b2a/highway%2B86%2Bcollage%2Bw%2Bbackground%2Bii.jpg), read left to right: loaded wagon and masted hull, recovery vehicle with two motorbikes beyond it, then a third motorbike just inside the rear-spare Jeep, the ATV and the four-door car. The masted hull uses a simplified dinghy. The lower-left photograph shows two separate pairs of shoes on the tip slope.
- In [SITE’s central overview](https://images.squarespace-cdn.com/content/v1/60e4723671ff06642ecfe8c9/1629405431185-LT53W3O2R21F1SM132RD/Highway%2B86%2Bprocessional.300.jpg), the tall truck cab beside the rounded trailer and the cylindrical-load truck farther away appear simultaneously. The centre car runs beside the boat carrier. The triangular sail near the pool has a wheeled frame. Model positions are relative estimates.
