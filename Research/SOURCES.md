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

In the central part of Melle GM_17031 the panels span about 105–110 vertical image pixels. The visible band below them is about 55–60 pixels down to the deck at the facade, while the lower stair landing is about 30–35 pixels above it. These oblique proportions motivate the model heights of 4.50 m to the panel bottoms and 2.60 m to the landing undersides with the existing 8.30 m tall panel placeholders. From left to right, the model follows the apparent 3–1–3–1 pattern of pale front flights above the lowest landings. The rightmost gap is shadowed. Panel faces project 0.20 m from their backing wall. The stairs were moved 0.16 m outward to clear the podium. The two approach flights per bay, recessed returns, lower gallery at 4.40 m, upper terrace at 12.65 m and continuous circulation around the dome are reconstruction choices. Neither this view nor City Archives 2011-010.1947.13 establishes the complete routes or public access. The saved scene uses sloped walking colliders under the steps. [Melle, July 31, 1986](https://flickr.com/photos/canadagood/3069595766)

## Highway 86 vehicle placement evidence

- SITE's 1986 views show closely spaced metal uprights along the pickup approach, rails descending into the water and open edges on the opposite bank and at the ends. The model estimates paired runs at 10–29, 34–64, 69–107 and 113–135 m from shore using the Jeep, submarine, trailer and pickup as landmarks. The reconstructed profile places low crossings at 31 and 66 m near the open car and compact, with crests at 51 and 77 m near the submarine and trailer. Distances and elevations are estimates from the photographs. The 1.02 m handrail height and submerged floor are reconstruction choices. Photos are visual references only. [SITE project views](https://sitenewyork.com/portfolio-1/project-one-7tnzy-llznb-83lxp-6xw4p-726sh-k86c6-hpckn-gd6a2-s6azh), [camper bank](https://commons.wikimedia.org/wiki/File:Hwy86-4.jpeg), [shore approach](https://www.flickr.com/photos/76277389@N00/5176170044/)

- The July 1986 Architectural Record photographs on printed page 129 show the vehicles between the fountain and the rounded trailer. The upper-right view locates the roof-carried boat, twin-hull sailboat, cabin boat, outer car and smaller cycles relative to each other. The accompanying text on page 128 identifies a four-door Mercedes behind a Jeep. The prefab uses simplified silhouettes and estimated along-road distances. [Article and photographs](https://www.usmodernist.org/AR/AR-1986-07.pdf#page=132)
- S. Lasiuk's August 24, 1986 photograph shows the canopy-topped tracked vehicle below the rear-spare utility vehicle. Its make and exact station are unresolved. [Visitor photograph](https://www.flickr.com/photos/76277389@N00/5176170044/)
- The 1986 waterfront overview and two fire engine views collected by Jesse Bowers in January 2023 show the roller descending from the shoreline car, a narrow boat and cycles, and an open-wheel racer beside the ladder-equipped GMC. The reconstruction estimates the roller at 15 m and the racer and fire engine at 20 m. The open car and Jeep in Lasiuk's view anchor the next group at roughly 36–46 m. The relative order is inferred across views. The narrow hull uses the canoe prefab and the small cycles are approximate silhouettes. Two views looking toward the rounded trailer show a finned sedan and an adjacent coupe with exposed intakes. Original photographers are unconfirmed. Images used for visual comparison only. [Photo collection](https://justacarguy.blogspot.com/2023/01/at-1986-world-exposition-in-vancouver.html)
- The July 1986 Architectural Record photograph on page 129 shows the inclined deck and raised structure. The side view supplies the outline and opening pattern. The opposite side is mirrored. The 27-degree incline relative to the local road, 3.08 m beam and 2.65 m tower height are visual estimates from the side, elevated and aerial views. The lower bow intersects the roadway. The hull follows the lane axis. The harbour-facing view shows the submarine on the far side of the rounded sedan. The July 1986 article identifies a small tricycle beside the submarine. Their modeled station of 52 m from shore is estimated. [Harbour-facing view](https://commons.wikimedia.org/wiki/File:Hwy86-2.jpeg) and [tower detail](https://commons.wikimedia.org/wiki/File:Hwy86-7.jpeg). The upper-right photograph on page 129 places the folding wheelchair beside the helicopter, toward the land sailer. The space exhibits remain unresolved. The drawing collection catalogue describes 193 sheets from 1984–85. Individual sheets require comparison with installation photographs. [Architect's archive](https://searcharchives.ucalgary.ca/boak-alexander-fonds)
- The additional lane placements use the existing 1986 views as visual references. Lasiuk shows the scooter and quad below the Jeep. The paired motorcycles, scooter and bicycle at the submarine rise use the upper-left plate on page 129, with the lane inferred from the tower and the distant car. The harbour photograph shows the compact and motorbike near the tanker. The upper-right plate shows the cycles between trailer and outer car and the low car beside the helicopter tail. Body styles, sizes and distances are estimates.
- SITE's fountain photographs show the motorcycle carried in the pickup, cycles along the rail and smaller bicycles below the camper. The viaduct and end views show small cycles near the van, beneath the wing and beyond the dinghy. These photographs were used for comparison only. [SITE project photographs](https://sitenewyork.com/portfolio-1/project-one-7tnzy-llznb-83lxp-6xw4p-726sh-k86c6-hpckn-gd6a2-s6azh), [pool detail](https://westcoastmodern.org/wp-content/uploads/2026/09/SITE_Highway-86-Expo-86-Pool-Area-Bikes-300-1024x673.jpg), [viaduct](https://commons.wikimedia.org/wiki/File:Hwy86-5.jpeg), [tip](https://commons.wikimedia.org/wiki/File:Hwy86-8.jpeg).

- In the upper-right photograph of [SITE’s endpoint collage](https://images.squarespace-cdn.com/content/v1/60e4723671ff06642ecfe8c9/52f6924a-8d60-44a0-8437-a1f852422b2a/highway%2B86%2Bcollage%2Bw%2Bbackground%2Bii.jpg), read left to right: loaded wagon and masted hull, recovery vehicle with two motorbikes beyond it, then a third motorbike just inside the rear-spare Jeep, the ATV and the four-door car. The masted hull uses a simplified dinghy. The lower-left photograph shows two separate pairs of shoes on the tip slope.
- In [SITE’s central overview](https://images.squarespace-cdn.com/content/v1/60e4723671ff06642ecfe8c9/1629405431185-LT53W3O2R21F1SM132RD/Highway%2B86%2Bprocessional.300.jpg), the tall truck cab beside the rounded trailer and the cylindrical-load truck farther away appear simultaneously. The centre car runs beside the boat carrier. The triangular sail near the pool has a wheeled frame. Model positions are relative estimates.

### Inferred junction north of East Gate

[Route plan](East-Gate-route.svg) · [Unity comparison](../Screenshots/EastGateJunction.png)

GeoBC frames [BC86039-148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) and [BC86039-149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg), 6 July 1986, show paving continuing between the waterside roofs and the curved East Gate structures. The overhead loop and its shadow obscure part of the approach. The [Purple Zone map, printed page 21, PDF page 3](https://www.worldsfairphotos.com/expo86/sample-pages.pdf#page=3), reproduced by World's Fair Photos, identifies the gate and Centre and shows the gap between buildings to the east. Its scale and survey date are unverified. The junction is a modelling interpretation of the open area and adjoining gap. The position, branch directions and centreline through the loop have lower confidence than the broad orientation of the corridor. The branch ends mark the extent of this study. The connection onward to BC Place remains open.

The 1.5 m guide follows the existing first 105.3 m and adds 37.8 m to a junction 143.0 m from the apron, with lengths rounded independently. The first row ties into the earlier line. Values use the frame 148 native pixel convention and A–C registration above. The local origin is 492500 E, 5457800 N in EPSG:26910. The nearest independent check at E differs by 5.8 m. Frame 149 is a visual cross-check from the same flight.

| Feature | Frame 148 column, row | Unity X, Z (m) |
|---|---|---|
| EC-R01 previous limit | 446, 928 | -10.3, 152.4 |
| EC-R01 approach | 450, 920 | -6.4, 160.0 |
| EC-R01 approach | 455, 912 | -1.6, 167.5 |
| EC-R01 under loop | 456, 905 | -0.5, 174.1 |
| EC-R01 approach | 454, 898 | -2.3, 180.8 |
| EC-J01 junction | 455, 891 | -1.3, 187.4 |
| EC-J01 north stub | 455, 880 | -1.1, 197.9 |
| EC-J01 east stub | 468, 891 | 11.0, 187.3 |

The flat mesh extends to local Z 204 m. Its straight western continuation beyond EC-Q01 and its northern cutoff are placeholder boundaries. The guide colour and width are for review. GeoBC preview publication requires permission. Rights for the derived observations and the reproduced map remain unconfirmed. The plan and scene contain original geometry only.

### East Gate precinct

**Documented.** The [Purple Zone map and two entrance photographs](https://www.worldsfairphotos.com/expo86/sample-pages.pdf#page=4), printed pp. 21–22, reproduced by World's Fair Photos, identify East Gate east of the dome. The photographs show three open truss rings, a crossing in front of them and the dome to the left when looking west. The caption identifies ticket booths and turnstiles. The suspended 86 display, cables and turnstiles have not been modelled. Individual photographic dates and credits remain unresolved. [GeoBC BC86039-148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) and [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg), 6 July 1986, show the curved roof, adjoining open ground and blocks north of the gate. Frame 149 confirms the arrangement from the same flight.

**Inferred.** Use native frame 148 pixels (column u, row v), the A–C registration above and local EPSG:26910 origin 492500 E, 5457800 N. The 5.8 m discrepancy at E excludes roof displacement and tracing uncertainty. The canopy follows an approximate bowed strip between rows 924 and 1004. Its west edge is near column 482 at row 964 and 490 at both ends, with an estimated width of 12 pixels. Four unnamed roof envelopes use column / row ranges 423–442 / 875–888, 424–440 / 912–936, 477–509 / 875–897 and 473–510 / 900–909. The two northern blocks stop at the study limit. These are roof proxies, with no verified pavilion assignments.

The paving connects these row / west column / east column samples in order. They describe a continuous walking area within the apparent gaps. Shadows, the overhead loop, trees and indistinct paving edges prevent reliable curb measurements.

```text
875 445 465     889 444 475     898 445 469     910 446 469
918 444 481     928 442 505     942 437 539     964 433 542
985 435 540     998 439 509    1008 443 497    1017 447 479
1034 455 470
```

**Entrance alignment revision.** In frame 148 the approximate centres of the circular traces are (540, 964), (505, 964) and (469, 964) from east to west. Frame 149 and the three symbols on the Purple Zone map support their order. The circles may include shadows or paving marks. Their centres are proxies for the truss planes, with a shared row chosen for the entrance sightline. The photo on printed p. 22 shows the nearest truss in front of the crossing. In the model the order walking west is east ring, guideway, middle ring, curved canopy, inner ring. The earlier columns 518, 490 and 463 placed two trusses through structures and are superseded.

The [City of Vancouver 2022 orthophoto](https://tiles.arcgis.com/tiles/qrcTTRTwUoS8N47o/arcgis/rest/services/Orthophotos_2022/MapServer) shows the twin tracks curving toward Main Street. [Vancouver Now and Then's 1986 and 2021 comparison](https://vancouvernowandthen.com/posts/expo-86-east-gate-31ef61ea-404e-488a-ae6c-67186dceee7f) identifies the SkyTrain tracks in the entrance view. At zoom 19, join tile columns 82862–82863 and rows 179441–179443 with the northwest corner first. Hand-picked centreline pixels and projected local metres follow the City conversion above.

| Mosaic column, row | Local X, Z (m) |
|---|---|
| 335, 110 | 60.15, 157.67 |
| 340, 160 | 61.11, 147.95 |
| 345, 210 | 62.08, 138.22 |
| 350, 260 | 63.04, 128.49 |
| 355, 310 | 64.00, 118.76 |
| 362, 360 | 65.35, 109.03 |
| 374, 410 | 67.68, 99.30 |
| 392, 460 | 71.18, 89.57 |
| 416, 510 | 75.85, 79.83 |

**Inference and limits.** The greybox follows this modern trace between local Z 159.22 and 75.22 m, extending the end tangents about 1.6 m north and 4.6 m south. The 7.4 m deck width estimates roughly 38 pixels at 0.195 m/pixel. Elevated features may be displaced in aerial imagery. The modern alignment is a proxy for 1986 and the historical frame registration has metre-scale uncertainty. No engineering elevations or pier stations are established. The [comparison](../Screenshots/EastGateAlignment.png) uses a review camera east of the walkable patch. The ground ends just beyond the eastern ring.

**Placeholder dimensions.** Outer radii of 14, 12 and 10.5 m and centre height 6.8 m approximate the photographed silhouette. Perspective alone cannot establish their relative sizes. Deck centre height 6.1 m, pier positions, canopy clearance of 5 m, six booth masses and 5.74 m block heights are modelling choices. The 25 mm paving offset separates the visible surface from the existing ground at Y = 0. The ground remains the walking collider. The blue guide is retained inactive. Source reproduction and derived-data permissions remain unconfirmed. No reference photographs or scans are included.

### East Gate monorail

**Documented.** [GeoBC BC86039-148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) and [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg) from 6 July 1986 show a narrow elevated loop north of the entrance, its displaced shadow and a long waterside roof on the western leg. The [Purple Zone account](https://bobbea.com/expo-86/purple.html) distinguishes the monorail station from SkyTrain and the gondolas. [World's Fair Photos, Set 8, Part 1, frame 017](https://www.worldsfairphotos.com/expo86/set-8-contact-sheet-part-1.htm) shows the track curving into a light, round-sided station with a darker open end. Only the small contact print was inspected. The [catalogue](https://www.worldsfairphotos.com/expo86/cd-3.htm) identifies East Gate. No licence for reproducing the contact sheet or the aerials is assumed.

[Colin Rose, Expo 86 – monorail](https://commons.wikimedia.org/wiki/File:Expo_86_-_monorail.jpg), 1986, [CC BY 2.0](https://creativecommons.org/licenses/by/2.0/), shows a dark flanged beam and blue upright supports above pedestrians. This is system-wide reference for form and relative scale. Its location is unconfirmed. The photograph also shows the rounded nose, sloping windscreen, silver body, graduated blue bands and ribbed joints used as visual references for the original meshes in MonorailTest. The photograph is not packaged with the project.

**Test train.** [Harbourlink’s Von Roll installation table](https://harbourlink.info/library/vonRollMonorail.html) lists nine cars per Expo train. [Canadian Rail, 1985](https://exporail.org/canrail/canadian_rail_1962_1989/canadian-rail-384-1985.pdf#page=26) reports the pre-opening contract and a coach design specific to Expo. The test prefab uses estimated 3.8 m bodies on 4.6 m centres, two 1.25 m nose extensions and 1.6 m door openings. The 40 m platforms, 12 m curves, door operation, clear walk-through interior, undercarriage and operating speeds are prototype choices. The original seating and passenger access between cars remain unverified. This train is confined to the separate test scene.

**Inferred route.** Frame 148 native column,row pairs below use the A–C conversion and local origin above. The thin light trace is distinguishable from the darker shadow around the southern bend. The section through the roof interpolates between visible approaches. The other frame confirms the overall shape. The curve is smoothed between picks. The 5.8 m discrepancy at E does not include elevated-object displacement, occlusion or tracing error.

```text
432,834  432,848  432,864  432,879  432,890  434,898
439,905  446,909  454,910  462,908  469,903  473,896
474,888  472,877  468,864  464,850  460,834
```

**Station and limits.** The roof envelope follows approximate corners (422,852), (442,843), (442,886) and (422,895). It supersedes the clipped northwest block and roof at columns 423–442, rows 875–888, retained inactive. The ground extension spans X −37.6 to 35 m and Z 204 to 244 m. Its edges and the two open track ends are study limits. The ground does not establish an additional shoreline segment.

**Placeholders.** The model allows 4.13 m below a 0.85 m deep, 0.88 m wide beam, based on the broad scale of pedestrians under the beam in Rose's view. Twelve pier positions sample the inferred curve. Platform tops at 5.17 m, the 10.23 m roof crest, framing, colours and internal arrangement are visual estimates. Platform access, the train and the onward route remain unresolved. The [Unity comparison](../Screenshots/EastGateMonorail.png) shows matching ground and overhead viewpoints before and after.

### Eastern basin and BC Place approach

**Evidence.** GeoBC flight BC86039, 6 July 1986, [frame 148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg), [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg) and [150](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_150_thumb.jpg). The first pair shows the quay, the paired guideways turning west and Highway 86 projecting into the creek. The latter pair shows the stadium's original white roof. The [Purple Zone map, printed p. 21](https://www.worldsfairphotos.com/expo86/sample-pages.pdf#page=3) identifies Yukon Territories, the People's Republic of China and Northwest Territories. The [Red Zone account](https://bobbea.com/expo-86/red.html) places Highway 86 between False Creek and the Georgia Viaduct. The [Purple Zone account](https://bobbea.com/expo-86/purple.html) distinguishes the Skyride from the monorail. Tower stations and cable heights remain unresolved. The map and web accounts provide identification only. Image redistribution and reuse rights for derived geometry remain unconfirmed. No source scans are packaged.

**Registration.** [Ordered trace samples](Eastern-basin.csv) use native 1250-pixel previews with upper-left origin. The number after each feature is the first sample index in that row. Local X,Z entries are metres relative to 492500 E, 5457800 N in EPSG:26910. Apply the earlier A–C registration to frame 148. For frame 149 use a provisional translation of −453 columns, +19 rows before the same conversion. Checks include the road tip near (770,780) versus (318,800), the western beam junction near (600,698) versus (147,716) and the pointed roof corner near (460,717) versus (5,736). Residuals of a few pixels in the overlap exclude relief and changes of scale or rotation farther west. The 5.8 m discrepancy at E is local. Stadium position and the approach beyond the overlap have no independent ground control.

**Highway 86.** The saved waterfront scene references the existing Highway86 prefab at unit scale with its water end at frame 148 (318,800), local (−129.16, 0, 275.43) m, and its long axis along +Z. The historic ribbon trends slightly west in image coordinates. The asset retains all 217 m of its authored length. Its inland end is unconstrained by a second surveyed tie. The opening in the ground matches the 21.4 m coping envelope at prefab station 139 m. A collision-only floor under the water at Y −0.38 m prevents falls through the opening. The shared exhibit and test scene are unchanged.

**Monorail and walking routes.** The two north ends at row 834 now continue to column 160. Their separation and interpolation are inferred from the light lines around the curve and above the roofs. The next divergence is unresolved. Forty-five additional supports, their placement and the elevation profile are placeholders. Both beams rise smoothly over 80 m on either side of the crossing from 4.13 m to 8.03 m underside height, with a level section within 8 m of the exhibit axis. This allows clearance for the 6.51 m mast in the verified prefab and the 7.33 m mast observed in another revision. No survey confirms this rise. The northern 8.2 m and southern 8 m path widths are display choices. The walk toward BC Place is a connectivity test through unmodelled areas. It does not establish access across the viaduct or a specific stadium entrance.

**Building and ground limits.** Frame 148 roof envelopes below are column and row ranges. The names are map-based identifications. Rectangular wall profiles, wing splits and heights are placeholders.

| Block | Columns | Rows | Wall height |
|---|---|---|---|
| Yukon Territories | 501–533 and 500–517 | 1089–1113 and 1114–1141 | 7 m |
| People's Republic of China | 491–528 and 473–516 | 1173–1194 and 1195–1239 | 9 m |
| Northwest Territories | 370–417 | 1191–1236 | 8 m |
| Unidentified waterside A and B | 168–224 and 239–294 | 735–774 and 734–773 | 8 m |
| Unidentified inland C and D | 153–201 and 212–287 | 609–647 and 607–647 | 8 m |

The unidentified curved roof uses a 7.5 m envelope. BC Place uses a 22-point aerial roof trace, a provisional 28 m rim and 52 m crown. The bowl is a massing proxy. No modern roof or mast geometry was used. The south quay flat at Z −72 m, the straight continuation west of frame 149 (490,854), and inland cutoffs are study boundaries. The rectangular water plane was enlarged to cover this patch at the existing −1.5 m surface level. Surrounding open land does not indicate a documented plaza or a fair boundary. [Matched Unity views](../Screenshots/EasternBasinComparison.png) use a longer review-camera far plane for the overview only.

### Red Zone and stadium approach

**Documented evidence.** The official site map reproduced in [figure 2, printed page 58, PDF page 60](https://cdnc.heyzine.com/files/uploaded/v2/60dea87b0b6a8cd4e39a244750f6c76fb3416710.pdf#page=60) credits ExpoMuseum. It shows a circular plaza west of Highway 86, adjacent pavilion groups, both viaducts, the corridor around food concession F31 and Skyride station symbols. The reproduction does not establish surveyed dimensions or the final position of every object. [GeoBC BC86039-148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) and [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg), 6 July 1986, provide the roof, road and paving evidence. The [Land Plaza archive](https://bobbea.com/expo-86/landplaza.html) describes a traffic jam and shows an elephant, road signs, trees and the elevated monorail. Photograph dates and individual credits are unconfirmed. Rights to reproduce the third-party materials or publish derived traces remain unresolved. No source images are included.

**Inferred scene geometry.** [Red Zone samples](Red-zone.csv) use the same local grid and approximate frame 149 translation as the eastern basin. Read rows in first-sample order within a feature. The coordinates include fitted and interpolated points. The local 5.8 m discrepancy at E does not bound the error at the stadium. These samples supersede the earlier west walk. [Unity comparison](../Screenshots/RedZoneComparison.png) shows the previous scene on the left.

- Land Plaza is centred near frame 148 (260,683). Its approximate 20 m radius covers the clearing between the planting rows. Ten simplified traffic masses and five signposts suggest the documented exhibit. Their count, spacing, colours and circular roadway are placeholders. The elephant and individual historic vehicles have not been reconstructed. The north spur follows row 655 west to column 143 and turns toward Georgia.
- Additional roof envelopes use frame 148 columns / rows. West kiosks occupy 176–201 / 675–699 and 202–224 / 676–699. The eastern groups occupy 335–373 / 608–648, 338–366 / 663–692 and 388–421 / 616–647. Smaller edge blocks occupy 464–489 / 723–738, 467–490 / 743–760 and 469–490 / 764–779. Heights range from 4 to 8 m. Pavilion numbers are too indistinct to assign tenants confidently. F31 uses frame 149 blocks 350–399 / 749–790 and 400–450 / 737–798, both 7 m high.
- The main walk crosses Highway 86 at frame 148 (318,719), about 7.6 m north of the earlier trial. The change accommodates the crest in the current shared exhibit mesh. The west walk follows the apparent open corridor around F31 to frame 149 (343,724). It stops short of a verified stadium entrance. The previous route is inactive. The westward monorail pair ends near frame 149 column 414. Its separation and supports are estimates, particularly where shadows obscure the two tracks.
- Georgia is the southern deck and Dunsmuir the northern one. The partial decks follow the apparent centre lines. Widths of 14 and 13 m and top elevations of 12 and 13 m respectively are provisional. Both use 1.5 m deck depth. Pier positions, barriers, deck ends and clearances are model choices. Ramps and the urban connections beyond the patch are unresolved.
- The map symbols and elongated shapes near frame 148 (450,650) and (456,1220) suggest the Red and Purple Skyride terminal sites. The straight corridor crosses the intervening water. The open 15 by 32 m shelters with 5.2 m clear height are placeholders. The inactive EditorOnly plan axis is for alignment review. The aerials do not resolve an authoritative tower schedule or cable profile.

### Stadium Gate Station

**Documented.** The [official site map, figure 2, printed page 58](https://cdnc.heyzine.com/files/uploaded/v2/60dea87b0b6a8cd4e39a244750f6c76fb3416710.pdf#page=60) places the monorail station symbol by F27 on the western side of the covered plaza, south of BC Place. Compare the roof pattern, curves and building envelopes in GeoBC [BC86039-149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg) and [BC86039-150](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_150_thumb.jpg), 6 July 1986. The canopy conceals the precise beam positions.

The [BC Pavilion photograph by Jerrye and Roy Klotz MD](https://commons.wikimedia.org/wiki/File:BRITISH_COLUMBIA_PAVILION_AT_EXPO_86,_VANCOUVER,_B.C..jpg) shows the crowded fair, overhead space frame and elevated approach into the building. Commons lists CC BY-SA 3.0 and a 2008 file date. The original exposure date is unverified. [RRX, Stadium Gate Station](https://rrx.ca/stadium-gate-station/) identifies the opening and shows the second-floor channel, slatted ceiling, dividers and platform edges after the fair. It describes exit stairs and removal of the single running beam. Those later photos document surviving structure, with the equipment and later finishes excluded from the reconstruction. RRX also reports the station building was subsequently demolished. Reuse rights for RRX photographs, map reproduction and aerial-derived content remain unresolved. No source photographs or scans are bundled.

**Inferred.** Frame 149 native column,row pairs below use the eastern basin's approximate translation to frame 148. Frame 150 is a visual check only. The inferred station centre (305,815) projects to about X −569.2 m, Z 248.9 m in the local grid. The two existing beam ends at column 414 connect to these smoothed alignments. A single beam enters the station. The southern curve is a separate interpretation of the open-air trace. Its separation beneath the canopy and the positions of the 22 new supports are uncertain. Neither open end is a historical terminus.

```text
Station    414,815 396,815 378,815 360,815 347,815 331,815 323,815
           305,815 287,815 270,817 256,823 247,835 243,849 245,862
South      414,819 397,819 381,820 367,825 358,835 353,850
           351,865 347,878 339,891 327,901 314,911
```

**Greybox choices.** The 42 m by 24 m station envelope, 5.2 m platform level, 13.8 m roof height, two platform widths, dividers and F27 wing are provisional. The 30 visible steps cover a continuous 12 m walking slope to the southern platform. The east stair is an access hypothesis. The 64 m by 54 m open canopy frame reaches 17 m above plaza level and omits glazing. The new ground extends the earlier straight land cutoff locally. Its outer boundary is temporary and must not be used for shoreline registration. [Comparison from four matching cameras](../Screenshots/StadiumGateComparison.png).

### Pink Zone and Cambie Bridge

**Documented.** The [official site map, printed page 58](https://cdnc.heyzine.com/files/uploaded/v2/60dea87b0b6a8cd4e39a244750f6c76fb3416710.pdf#page=60) marks the station at Cambie. The [photographs and captions on printed page 66](https://www.worldsfairphotos.com/expo86/sample-pages.pdf#page=8) show Centre Port and the paired beams approaching the station under the bridge. Compare 6 July 1986 GeoBC frames [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg) and [150](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_150_thumb.jpg). Reproduction and derivative-use rights remain unconfirmed. No scans or photographs are included.

**Inferred layout.** Seven overlapping image patches gave shifts of 427–428 columns and 26–27 rows from 149 to 150. Subtract (428, 26.5) from frame 150 pixels before applying the existing frame 149 transform. This checks local alignment only. The following smoothed picks continue the earlier beams, replacing both end caps and the temporary plaza edge.

~~~text
Station   673,888.5 689,917 704,948 696,979 680,994 644,1022 610,1042 593,1043 455,1043 417,1043
South     742,937.5 727,949 712,962 699,982 683,997.5 647,1025.5 611,1046 593,1047 455,1047 417,1047
~~~

**Provisional geometry.** The bridge obscures the station plan. Two 38 × 6.3 m side platforms at 5.2 m, east stairs, 39 beam piers, a 28 m wide bridge segment with a 12.8 m deck surface and partial ramps are modelling choices. The six roof envelopes, pedestrian strips, dock outline and quay simplify the aerial. The western cut, straight inland limits and bridge ends are study boundaries. The tracks continue beyond this section. [Unity views](../Screenshots/CambieStation.png).

### Cambie to the Roundhouse

**Documented.** The [official map, printed page 58](https://cdnc.heyzine.com/files/uploaded/v2/60dea87b0b6a8cd4e39a244750f6c76fb3416710.pdf#page=60) shows the two bends, marina, Roundhouse fan, turntable and station symbol beside F9. Compare the July 1986 GeoBC aerials [150](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_150_thumb.jpg), [151](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_151_thumb.jpg) and [152](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_152_thumb.jpg). [Al Sholund’s historical account, City of Port Moody](https://www.portmoody.ca/arts-culture-and-heritage/heritage-and-history/al-sholund-s-historical-insights/) records Engine 374 on the turntable during the fair and the surrounding brick paving. Rights to reproduce the map, photographs and aerial-derived material remain unresolved. No source imagery is bundled.

**Inferred.** Six overlapping patches put frame 151 about 454–455 pixels east and 35–36 pixels up from the same image features in frame 150. Convert frame 151 column,row to frame 150 by subtracting 454.5 from the column and adding 35.5 to the row. Frame 152 checks the western split. Selected frame 151 image picks follow. These are approximate traces, not surveyed positions.

~~~text
Shared corridor   871.5,1009.5 710,1014 645,1039 601,1027 545,990 502,1016 446,1072
Roundhouse side   430,1085 400,1106 341,1110 281,1111
Station side      434,1088 408,1116 376,1135 341,1136 282,1134
Turntable centre  422,1042
~~~

**Provisional.** F9 is a map reference, not a confirmed station name. The southern beam passes through the model station. Platform arrangement, stairs, support placement, roof heights, pier widths, marina links, locomotive details and the 12 radial bays are estimates. Unidentified roof masses stand in for building groups. The straight southern and western cuts are study limits. Both tracks continue beyond the cut. [Unity views](../Screenshots/Roundhouse.png).

### False Creek transport approaches

**Evidence.** The 6 July 1986 GeoBC flight shows the viaducts and SkyTrain bends in [148](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_148_thumb.jpg) and [149](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_149_thumb.jpg), Cambie’s north ramps in [150](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_150_thumb.jpg), and the crossing and south approach in the oppositely oriented [190](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_190_thumb.jpg) and [191](https://openmaps.gov.bc.ca/thumbs/1986/bc86039/bc86039_191_thumb.jpg). The [SEABC bridge description, PDF page 7](https://www.seabc.ca/wordpress/files/notable_structures/Vancouver_Notable_Structures_IABSE_SEABC_2017.pdf#page=7) records twin concrete boxes, six lanes, 1,100 m structural length, 33–84 m spans, 14 m marine clearance and 4.3 m and 1.8 m pedestrian facilities. These reference dimensions do not fix the project’s water datum or the original position of each pier.

The [January 1986 transit publication](https://buzzer.translink.ca/wp-content/uploads/2010/12/1986_01-Quarterly.pdf#page=6) identifies Stadium and Main. The [City station report](https://vancouver.ca/files/cov/committees/de416346-1399-main-street.pdf#page=8) concerns a later retrofit. The east station house was excluded. The [City 2022 orthophoto](https://tiles.arcgis.com/tiles/qrcTTRTwUoS8N47o/arcgis/rest/services/Orthophotos_2022/MapServer) supplies a modern alignment proxy under overlapping decks. Source reuse and derivative permissions remain unconfirmed. No source images were bundled.

**Inferred traces.** Continue the earlier Red Zone decks in native columns and rows. Representative picks follow in order. For SkyTrain’s west approach use City zoom 17, with (0,0) at the northwest of column 20713 row 44858. Negative pixels are in neighbouring tiles. Local X = 60.15 + 0.7784 (u − 723.75), Z = 157.67 − 0.7784 (v − 603.5). The adjusted curve passes below both viaducts and clears the Highway 86 exhibit. One provisional Georgia pier and cap moved 9 m west along the deck.

~~~text
Georgia west 149    115,355 180,411 242,465 263,482
Georgia east 148    475,593 627,595 738,597 824,610 915,646
Dunsmuir west 149   329,259 397,320 482,396 556,458
Dunsmuir east 148   475,556 558,566 711,571 834,589 922,629
Cambie north 150    455,1045 456,899 451,820 418,753 391,725
Cambie ramp ends    234,813 and 682,834 in frame 150
SkyTrain City       -3,-195 186,-15 353,95 503,124 606,165 650,213 695,315 718,550
SkyTrain east 148   546,1018 620,1044 690,1060 768,1081 897,1136 942,1151
~~~

**Greybox limits.** Model centreline lengths are approximately 1,109 m for Cambie including the approaches, 1,087 m for Dunsmuir, 1,257 m for Georgia and 1,424 m for SkyTrain. The south approach uses station-relative offsets guided by frame 190. Grades, pier intervals, ramp junctions, painted lines, the plain ground beyond the fair, station envelopes and track spacing are provisional. Approach cuts are study limits. No tunnel interior, operating trains or complete interchange network is implied. [Edit and Play Mode views](../Screenshots/TransportCrossings.png).
