# Site data

Store measured site features here in a documented, version-controlled format (for example JSON or ScriptableObjects).

Every feature should include:
- stable ID
- display name
- feature type
- position/footprint and units
- source references
- date/status (proposal, construction, as-built)
- confidence level
- notes and rights/provenance where relevant

Do not add invented precise coordinates.

## Eastern shoreline review
Open EasternShorelineReview.prefab in Prefab Mode and use the top view. Each named child corresponds to a stable feature ID in Research/Eastern-shoreline.csv. The four open traces use a local review pivot at 492500 E, 5457800 N (EPSG:26910). X increases east and Z north. The markers are 1 m wide and 0.05 m thick for visibility at Y = 0. Width, thickness and elevation are display settings. No collider or survey elevation is assigned. After changing the source linework, run python Research/build_shoreline_review.py from the repository root to rebuild the prefab.
