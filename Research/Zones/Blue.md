# Blue Zone

Earlier evidence is in the [historical register](../SOURCES.md). Record new Blue Zone sources and progress here.

## Stadium Gate station stairs

Both flights in the transit prefab now use the same closed collision mesh below the original walking slope. The handrail colliders use the visible rail meshes. Unity checked both sides of each flight in Edit and Play Mode and walked both flights in both directions in `Expo86.unity`.

## Plaza of Nations waterfront flags

A user-supplied Expo 86 postcard scan shows more than two dozen flagstaffs along the open waterfront beside the glazed B.C. Pavilion. The view compresses the distant poles and crops the near end. Spain's red-yellow-red flag is legible near the middle. Flag identities in the overlapping sections, the full count, and the order from one end of the display to the other require additional views. See the [postcard gallery](https://www.ebay.com/itm/236775472153) for candidate comparison views and the [Picek waterfront photograph](https://picekarchitects.cz/img/1984-kanada-britska-kolumbie/8_picture_resize.jpg) for the relationship to the stair edge.

The architect's photograph and [2026 photographs of the surviving poles](https://dailyhive.com/vancouver/plaza-of-nations-expo-86-flag-poles-fifa-world-cup-vancouver) support two rows above the stairs. The 2026 display had flags for 48 World Cup teams plus additional Canadian flags at the ends. The [City-hosted 2021 landscape plan, sheet L3.04](https://vancouver.ca/files/cov/appendix-d-landscape-2021-pages-1-to-39.pdf#page=11) labels rows of 24 and 25 flagpoles, totaling 49 on that sheet. Check the adjacent sheets and trace those rows against 1986 evidence before treating that total as the original count. The prefab currently uses an inferred 48 poles in two staggered rows of 24, with 1.28 m centres and 2.35 m between rows. The previous mesh represented a single row of 12 poles.

The prefab displays 48 distinct participant flags, one per modeled pole, using public-domain artwork from the [1986 World Flag Chart](https://www.flaglog.com/1986). Spain now includes its coat of arms. The seven identifiable designs below anchor the relative order. The remaining pole assignments are inferred from the [Expo participant roster](https://en.wikipedia.org/wiki/Expo_86#Participants). Montserrat, Nauru, and Saint Lucia are omitted from this 48-position lineup. The exact historical order, endpoints, and total remain open. The postcard is reference evidence only.

Authored order by increasing Unity X:

- Seaward row — Vanuatu, Antigua and Barbuda, Barbados, Belgium, Cook Islands, Costa Rica, Cuba, Dominica, Brunei, Fiji, France, West Germany, Grenada, Hungary, Indonesia, Italy, Japan, Kenya, Malaysia, Mexico, Norway, Pakistan, Peru, Papua New Guinea.
- Inland row — South Korea, Singapore, Soviet Union, Tonga, China, Côte d’Ivoire, Philippines, Romania, Spain, Saint Kitts and Nevis, Saint Vincent and the Grenadines, Saudi Arabia, Senegal, Australia, Solomon Islands, Sri Lanka, Switzerland, Thailand, Czechoslovakia, United Kingdom, United States, Western Samoa, Yugoslavia, Canada.

In Play Mode, the shared flag shader twists four vertical subdivisions using a two-second main wave, a faster ripple and vertical flutter. Maximum free-edge displacement is 0.29 m across the cloth and 0.12 m vertically. The hoists stay fixed, and the phase varies per pole. Edit Mode shows the authored folds. The latest motion passed static checks. Unity visual verification remains pending.

### Flag identifications from the postcard

Approximate horizontal positions below refer to the visible cloth in the 1600 px user-supplied scan. Overlapping rows put some flags close together in the image. These positions describe the photograph and do not assign Unity poles.

| Flag | Approx. image x | Visible evidence |
| --- | ---: | --- |
| Australia | 750 px | Blue ensign with Union Jack and a large white star under the canton. |
| Spain | 900 px | Red-yellow-red bands and a small crest on the yellow band. |
| Cook Islands | 1120 px | Ring of white stars on navy cloth immediately below China's flag. |
| China | 1120 px | Red field with several small yellow stars clustered near the hoist. |
| Soviet Union | 1210 px | Red field with a compact gold emblem near the upper hoist. |
| Vanuatu | 1320 px | Black hoist triangle, yellow edging and curled gold tusk below South Korea's flag. |
| South Korea | 1320 px | White field with dark corner trigrams and a central taegeuk. |

Barbados, Indonesia, Tonga and Singapore are candidates. The photo leaves the relevant trident, folded bicolour, canton cross and crescent-and-stars details partly obscured. The [Expo participant list](https://en.wikipedia.org/wiki/Expo_86) includes all eleven candidates and identifications. [Federation of Vexillological Associations paper on the Cook Islands flag](https://fiav.org/wp-content/uploads/2021/06/ICV22-02-Lupant-CookIslands.pdf#page=11) and [comparative flag guide](https://resources.cwg-qbr.pulselive.com/content/2022/05/09/ba8a0bc9-82fb-4fe7-9b75-a5d6626abaa7/QBR_Learning-Resources-for-Schools_Reception_FINAL.pdf) support the emblem comparisons.

### Independent photographic views

- [Expo 86 twilight postcard](https://4travel.jp/travelogue/10324052) looks from the water into the gap between the canopy and Discovery BC. The pole tops are visible against the buildings. At the available scan resolution, individual designs are indistinct.
- [Bob Bea's 1986 photograph](https://westcoastmodern.org/wp-content/uploads/2025/07/BC-Pavilion-Bob-Bea.jpg) shows the same waterfront from farther east, with the pole group on the left between the glass pavilion and canopy. Darkness obscures the flags.
- [Picek Architects' view beneath the canopy](https://picekarchitects.cz/img/1984-kanada-britska-kolumbie/img_10.webp) shows bare poles on the left, beyond the monorail beam and beside Discovery BC. It provides an inland view of the placement. The photograph's exact date is unverified.
- [Gregory Melle's June 28, 1986 slide](https://www.flickr.com/photos/canadagood/3069592412) clearly shows a British Columbia flag on a separate pole by the north-facing plaza terraces and monorail. Its placement should not be assigned to either waterfront row from this image alone.
- [Liz Crocker's performance photo](https://www.lizcrocker.ca/uploads/2/7/6/1/27617013/9287440.jpg?311=) shows a short run of flags from the stage side. The publicly displayed 311 px copy shows broad colour patterns, but the folded cloth and tight crop prevent a reliable match to the postcard sequence.
- [Bill Cotter's Set 9 contact sheet](https://www.worldsfairphotos.com/expo86/set-9-contact-sheet.htm) shows an independent waterside angle in slide 006, “Plaza of Nations & British Columbia.” The [catalogue](https://www.worldsfairphotos.com/expo86/cd-4.htm) lists an 11 MB scan. Its flag detail remains unverified because the contact sheet has only a thumbnail.
- [The April 29, 1986 Squamish Times, page 11](https://squamishlibrary.digitalcollections.ca/uploads/r/squamish-public-library/1/9/19028/19860429_Squamish_Times.pdf#page=11) describes flags of 54 nations at the Plaza of Nations for the opening. That is a contemporary count of represented nations. The article does not specify which poles held the flags or how the ceremonial display related to the permanent waterfront rows. It therefore leaves the 48-pole mesh estimate open.
