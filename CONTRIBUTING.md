# Contributing to Expo 86

Historical corrections, measurements, models and code are welcome. For a
correction, open an issue with the location, what appears wrong, and a dated
source. A catalogue link and page or frame number are enough to get started.

## Document the evidence

Follow the zone links in [the register](Research/SOURCES.md) for local work. Record site-wide sources in the register itself. Include creator, date,
archive or publisher, stable link, page or frame, and reuse terms. Distinguish
design proposals from what visitors saw in 1986. Label each change as
documented, inferred or placeholder and explain uncertainty. For geometry,
give units, coordinate reference system or local origin and any error estimate.

Link to archival material unless its terms explicitly allow redistribution.
For third-party files, document permission for sharing, adaptation and
noncommercial reuse, including required credits. Keep restricted files outside Git.

## Screenshots

Save routine captures in `Screenshots/Local/` (ignored by Git). Move images
you select for the README to `Screenshots/Referenced/` and
commit them with the document that links to them.

## Submit a change

1. Create a branch from `main` and follow the [Unity setup](README.md#run-the-project).
2. Keep Unity assets with their `.meta` files. Exclude generated caches and logs.
3. Check the affected scene in Edit and Play Mode. For visual changes include
   a screenshot from the same viewpoint before and after. For research-only
   changes, verify the citations and calculations.
4. Open a pull request describing the change, evidence, checks and remaining
   uncertainties. Mention any checks you couldn't run.

By submitting original work you agree to license code under [MIT](LICENSE)
and original assets and research under [CC BY-NC 4.0](LICENSE-CONTENT.md).
Include the credit you want used for your contributions.
