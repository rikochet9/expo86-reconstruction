using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GranvilleBridgeAuthor
{
    const string BridgeName = "Granville Bridge - 1986 scenery";
    const string PrefabPath = "Assets/Data/GranvilleBridge.prefab";
    const string MeshPath = "Assets/Data/GranvilleBridgeMeshes.asset";
    const float DeckWidth = 29f;
    const float RampWidth = 8f;

    // Segment indices follow the north deck from downtown towards False Creek.
    static readonly (int Segment, float Along, int Side) WestLoopMerge = (2, .83f, 1);
    static readonly (int Segment, float Along, int Side) EastLoopMerge = (1, .78f, -1);
    static readonly (int Segment, float Along, int Side) HoweMerge = (4, .58f, 1);
    static readonly (int Segment, float Along, int Side) SeymourMerge = (4, .57f, -1);

    static readonly Vector3 CutSouthwest = new(-1856.5109f, .046f, 123.0820f);
    static readonly Vector3 CutNortheast = new(-1843.4891f, .046f, 136.9180f);
    static float PacificHalfWidth => Vector3.Distance(CutSouthwest, CutNortheast) / 2;

    static Vector3 WestLoopStreet => North(210, 824, 0);
    static Vector3 EastLoopStreet => North(278, 886, 0);

    [MenuItem("Expo 86/Rebuild Granville Bridge scenery")]
    public static void Build() => TransportPrefabAuthor.InTemporaryScene(BuildPrefab);

    static void BuildPrefab(Scene temporary)
    {
        var concrete = MaterialAt("Waterfront/Paving.mat");
        var steel = MaterialAt("Data/Monorail/Graphite.mat");
        var water = MaterialAt("Waterfront/FalseCreekWater.mat");

        var root = TransportPrefabAuthor.CreateObject(temporary, BridgeName);
        var deck = new Pieces(root, "Bridge deck and parapets", concrete);
        var roadway = new Pieces(root, "Roadway surface", MaterialAt("Waterfront/CentreBase.mat"));
        var howeRoad = new Pieces(root, "Howe Street ramp roadway", MaterialAt("Waterfront/CentreBase.mat"));
        var seymourRoad = new Pieces(root, "Seymour Street ramp roadway", MaterialAt("Waterfront/CentreBase.mat"));
        var westLoop = new Pieces(root, "West Pacific loop roadway", MaterialAt("Waterfront/CentreBase.mat"));
        var eastLoop = new Pieces(root, "East Pacific loop roadway", MaterialAt("Waterfront/CentreBase.mat"));
        var truss = new Pieces(root, "Steel trusses and girders", steel);
        var piers = new Pieces(root, "Concrete piers and approach supports", concrete);
        var ground = new Pieces(root, "Provisional landing ground", concrete);
        var creek = new Pieces(root, "False Creek west extension", water);

        // Northern road cuts and Pacific Street loops are read in frame 152.
        // Frame 187 carries the continuous alignment from the north shore over the island.
        Vector3[] north = {
            North(365, 719, 8), North(328, 759, 10), North(282, 809, 15),
            North(235, 863, 19), North(176, 926, 23), North(115, 995, 26),
            South(507, 1042, 28)
        };
        Vector3 crossingEnd = South(838, 694, 28);
        Vector3[] south = {
            crossingEnd, South(908, 620, 25), South(952, 566, 22),
            South(979, 507, 17), South(992, 433, 11), South(993, 376, 7)
        };
        Vector3[] pacific = PacificStreet();
        Vector3[] eastLoopPoints = {
            Merge(north, EastLoopMerge), North(309, 803, 13.6f), North(319, 802, 13.1f),
            North(333, 809, 12.4f), North(345, 820, 11.2f), North(353, 832, 10), North(358, 847, 8.7f),
            North(358, 862, 7.4f), North(351, 875, 6.1f), North(341, 885, 4.9f),
            North(329, 891, 3.8f), North(315, 895, 2.7f), North(303, 896, 1.55f),
            North(292, 891, .45f), PacificLane(pacific, EastLoopStreet)
        };
        Road(deck, roadway, truss, piers, north, DeckWidth, true,
            new[] { WestLoopMerge, EastLoopMerge, HoweMerge, SeymourMerge }, streetBelow: pacific);
        Road(deck, roadway, truss, piers, new[] { north[^1], crossingEnd }, DeckWidth, false);
        Road(deck, roadway, truss, piers, south, DeckWidth, true);

        // Keep the traced alignment and end grades. The provisional profile
        // carries Seymour's deck and girders above the east loop.
        Vector3[] seymour = ApproachRamp(north, SeymourMerge, new[] {
            North(207, 949, 21), North(266, 918, 20), North(314, 899, 19),
            North(359, 871, 15.5f), North(394, 839, 12), North(431, 803, 7), North(455, 778, 3)
        });
        Vector3[] howe = ApproachRamp(north, HoweMerge, new[] {
            North(151, 903, 21), North(166, 847, 17), North(177, 801, 15),
            North(188, 763, 12), North(207, 730, 9), North(233, 702, 6), North(263, 668, 3)
        });
        Road(deck, seymourRoad, truss, piers, seymour, RampWidth, true,
            freeEnds: true, streetBelow: pacific, approachSide: SeymourMerge.Side, crossingBelow: eastLoopPoints);
        Road(deck, howeRoad, truss, piers, howe, RampWidth, true,
            freeEnds: true, streetBelow: pacific, approachSide: HoweMerge.Side);

        Road(deck, westLoop, truss, piers, new[] {
            Merge(north, WestLoopMerge), North(248, 824, 17.4f), North(260, 810, 16),
            North(270, 794, 14.4f), North(278, 777, 12.8f), North(276, 761, 11.3f),
            North(268, 749, 9.9f), North(255, 741, 8.6f), North(241, 738, 7.4f),
            North(225, 741, 6.0f), North(211, 748, 4.8f), North(201, 759, 3.7f),
            North(195, 773, 2.6f), North(194, 786, 1.7f), North(196, 797, 1.0f),
            North(201, 807, .45f), PacificLane(pacific, WestLoopStreet)
        }, RampWidth, true, freeEnds: true, streetBelow: pacific);
        Road(deck, eastLoop, truss, piers, eastLoopPoints, RampWidth, true, freeEnds: true, streetBelow: pacific);

        MarineTruss(truss, piers, north[^1], crossingEnd);

        // The existing water box has its western face at X -2060.
        creek.Box(new Vector3(-2390, -1.55f, -110), Quaternion.identity, new Vector3(660, .1f, 1004));
        ground.Platform(new[] {
            South(675, 872, -.7f), South(535, 761, .6f), South(411, 665, 1),
            South(385, 526, 1.4f), South(443, 482, 1.4f), South(640, 513, 1.2f),
            South(838, 585, .8f), South(887, 679, 1), South(826, 757, 1),
            South(748, 825, .4f)
        });
        ground.Platform(new[] {
            South(912, 616, -.7f), South(803, 557, 1), South(804, 381, 5),
            South(881, 294, 6), South(1083, 305, 6), South(1121, 447, 4),
            South(1032, 551, 1), South(973, 607, -.5f)
        });

        var street = new Pieces(root, "Pacific Street below the north approaches",
            MaterialAt("Waterfront/RouteOverlay.mat"));
        var frontage = new Pieces(root, "North-bank building envelopes",
            MaterialAt("Waterfront/CentreStructure.mat"));
        NorthBank(ground, street, frontage, pacific);

        var inlandRoads = new Pieces(root, "Granville north approaches to Davie Street", MaterialAt("Waterfront/CentreBase.mat"));
        var inlandBanks = new Pieces(root, "Granville north approach embankments", concrete);
        NorthStreetConnections(inlandRoads, inlandBanks, north, howe, seymour);

        var parts = new[] { deck, roadway, howeRoad, seymourRoad, westLoop, eastLoop, truss, piers, ground, creek, street, frontage,
            inlandRoads, inlandBanks };

        foreach (var part in parts) part.SaveMesh(MeshPath);
        TransportPrefabAuthor.Save(root, PrefabPath);
        AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(MeshPath));
    }

    static void NorthStreetConnections(Pieces asphalt, Pieces banks, Vector3[] granville, Vector3[] howe, Vector3[] seymour)
    {
        // Native frame 152 picks. The last point overlaps the existing West Gate Davie mesh.
        const float streetHeight = .071f; // Clears the existing Davie asphalt by 4 mm in the overlap.
        const float davieHalfWidth = 4.8f;
        Vector3 davieWest = North(415, 523, streetHeight);
        Vector3 davieEast = North(644, 753, streetHeight);
        Vector3 davieSide = Across(davieWest, davieEast) * davieHalfWidth;
        Vector3 davieStart = davieWest - (davieEast - davieWest).normalized * 4.5f;
        asphalt.Quad(davieStart - davieSide, davieEast - davieSide, davieEast + davieSide, davieStart + davieSide);

        ConnectNorthStreet(asphalt, banks, howe[^1], howe[^1] - howe[^2], RampWidth, 4.5f,
            North(306, 628, 1.1f), North(348, 588, streetHeight), davieWest, davieSide);
        ConnectNorthStreet(asphalt, banks, granville[0], granville[0] - granville[1], DeckWidth, 8.5f,
            North(412, 673, 3.1f), North(452, 634, streetHeight),
            Vector3.Lerp(davieWest, davieEast, (490f - 415) / (644 - 415)), davieSide);
        ConnectNorthStreet(asphalt, banks, seymour[^1], seymour[^1] - seymour[^2], RampWidth, 4.5f,
            North(486, 748, 1.35f), North(518, 720, streetHeight),
            Vector3.Lerp(davieWest, davieEast, (565f - 415) / (644 - 415)), davieSide);
    }

    static void ConnectNorthStreet(Pieces asphalt, Pieces banks, Vector3 deckEnd, Vector3 deckDirection,
        float deckWidth, float streetHalfWidth, Vector3 slopeEnd, Vector3 levelPoint, Vector3 crossing, Vector3 davieSide)
    {
        // End at the edge of Davie on the same grade. Match the original asphalt width at the bridge.
        Vector3 nearSide = Vector3.Dot(davieSide, levelPoint - crossing) > 0 ? davieSide : -davieSide;
        Vector3 start = deckEnd + Vector3.up * .045f;
        Vector3 finish = crossing + nearSide;
        Vector3[] points = { start, slopeEnd, levelPoint, finish };
        Vector3 left = Vector3.Cross(Vector3.up, deckDirection).normalized * (deckWidth / 2 - 1.25f);
        for (int i = 1; i < points.Length; i++)
        {
            Vector3 next = i == points.Length - 1
                ? Vector3.Cross(Vector3.up, nearSide).normalized * streetHalfWidth
                : RoadEdge(points, i, streetHalfWidth);
            if (Vector3.Dot(left, next) < 0) next = -next;
            Vector3 a = points[i - 1], b = points[i];
            asphalt.Quad(a - left, b - next, b + next, a + left);
            // The shallow fill meets the study ground underneath each approach.
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 edgeA = a + left * side - Vector3.up * .025f;
                Vector3 edgeB = b + next * side - Vector3.up * .025f;
                Vector3 toeA = edgeA + left.normalized * side * Mathf.Max(0, a.y) * 1.3f;
                Vector3 toeB = edgeB + next.normalized * side * Mathf.Max(0, b.y) * 1.3f;
                toeA.y = toeB.y = -.2f;
                if (side < 0) banks.Quad(edgeA, edgeB, toeB, toeA);
                else banks.Quad(toeA, toeB, edgeB, edgeA);
            }
            left = next;
        }
    }

    static Material MaterialAt(string relativePath)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/" + relativePath);
        return material ? material : throw new InvalidOperationException(relativePath);
    }

    static Vector3 North(float column, float row, float height) =>
        WesternFrame(column + 226, row - 835, height);

    static Vector3 South(float column, float row, float height) =>
        WesternFrame(773 - column, 1260 - row, height);

    static Vector3 WesternFrame(float column, float row, float height) =>
        new(-1860.33f + .944f * (column - 518) - .021f * (row - 261), height,
            -6.46f + .021f * (column - 518) - .944f * (row - 261));

    static Vector3 Across(Vector3 start, Vector3 end) =>
        Vector3.Cross(Vector3.up, end - start).normalized;

    static Vector3 Merge(Vector3[] north, (int Segment, float Along, int Side) join)
    {
        Vector3 start = north[join.Segment], end = north[join.Segment + 1];
        return Vector3.Lerp(start, end, join.Along) +
            Across(start, end) * (join.Side * (DeckWidth / 2 - 2.8f)) - Vector3.up * .015f;
    }

    // Match the bridge tangent and grade at the entry, then ease into the
    // first independently traced ramp segment.
    static Vector3[] ApproachRamp(Vector3[] north, (int Segment, float Along, int Side) join,
        Vector3[] route)
    {
        Vector3 start = Merge(north, join);
        Vector3 end = route[0];
        float handle = Vector3.Distance(start, end) * .36f;
        Vector3 first = start + (north[join.Segment] - north[join.Segment + 1]).normalized * handle;
        Vector3 second = end - (route[1] - end).normalized * handle;
        const int subdivisions = 10;
        var points = new Vector3[subdivisions + route.Length];
        for (int i = 0; i < subdivisions; i++)
        {
            float t = (float)i / subdivisions;
            points[i] = Vector3.Lerp(
                Vector3.Lerp(Vector3.Lerp(start, first, t), Vector3.Lerp(first, second, t), t),
                Vector3.Lerp(Vector3.Lerp(first, second, t), Vector3.Lerp(second, end, t), t), t);
        }
        Array.Copy(route, 0, points, subdivisions, route.Length);
        return points;
    }

    static void Road(Pieces deck, Pieces roadway, Pieces girders, Pieces piers, Vector3[] points,
        float width, bool supports, (int Segment, float Along, int Side)[] merges = null,
        bool freeEnds = false, Vector3[] streetBelow = null, int approachSide = 0, Vector3[] crossingBelow = null)
    {
        const float approachPierSpacing = 28;
        float distance = 0;
        float nextSupport = approachPierSpacing;
        for (int i = 1; i < points.Length; i++)
        {
            Vector3 start = points[i - 1], end = points[i];
            float length = Vector3.Distance(start, end);
            Vector3 side = Across(start, end);
            deck.Beam(start - Vector3.up * .65f, end - Vector3.up * .65f, width, 1.3f, 1.1f);
            Vector3 leftStart = RoadEdge(points, i - 1, width / 2 - 1.25f);
            Vector3 leftEnd = RoadEdge(points, i, width / 2 - 1.25f);
            Vector3 surfaceLift = Vector3.up * .045f;
            roadway.Quad(start - leftStart + surfaceLift, end - leftEnd + surfaceLift,
                end + leftEnd + surfaceLift, start + leftStart + surfaceLift);
            foreach (float edge in new[] { -1f, 1f })
            {
                Vector3 parapet = side * (edge * (width / 2 - .45f)) + Vector3.up * .45f;
                // The inner edge of each outer ramp shares pavement with Granville
                // until the ramp has moved a full lane width clear of the bridge.
                float clear = edge == approachSide ? Mathf.Clamp01((28 - distance) / length) : 0;
                if (clear < 1)
                    Parapet(deck, Vector3.Lerp(start, end, clear) + parapet, end + parapet, i - 1,
                        edge, merges, clear == 0 && freeEnds && i == 1, freeEnds && i == points.Length - 1);
                Vector3 beam = side * (edge * width * .34f) - Vector3.up * 1.75f;
                girders.Beam(start + beam, end + beam, .65f, 1.25f, .6f);
            }

            if (!supports) continue;
            if (approachSide != 0)
            {
                while (nextSupport <= distance + length)
                {
                    float t = (nextSupport - distance) / length;
                    Vector3 top = Vector3.Lerp(start, end, t) - Vector3.up * 2.3f;
                    if (top.y > 2 && ClearOfStreet(top, side, width * .76f, 1.6f, streetBelow)
                        && (crossingBelow == null || ClearOfStreet(top, side, width * .76f, 1.6f, crossingBelow, RampWidth / 2)))
                        Pier(piers, top, side, width * .76f, 1.6f);
                    nextSupport += approachPierSpacing;
                }
                distance += length;
                continue;
            }
            int bays = Mathf.CeilToInt(length / 40);
            for (int bay = 0; bay < bays; bay++)
            {
                float spanWidth = width * .76f;
                float thickness = width > 10 ? 2.4f : 1.6f;
                foreach (float position in streetBelow == null ? new[] { .5f } : new[] { .5f, .2f, .8f })
                {
                    Vector3 top = Vector3.Lerp(start, end, (bay + position) / bays) - Vector3.up * 2.3f;
                    if (top.y <= 2) continue;
                    if (streetBelow != null && !ClearOfStreet(top, side, spanWidth, thickness, streetBelow))
                        continue;
                    Pier(piers, top, side, spanWidth, thickness);
                    break;
                }
            }
        }
    }

    static bool ClearOfStreet(Vector3 top, Vector3 side, float width, float thickness, Vector3[] street,
        float halfWidth = 0)
    {
        float clearance = (halfWidth > 0 ? halfWidth : PacificHalfWidth) + thickness;
        foreach (float offset in new[] { -.34f, .34f })
        {
            Vector3 column = top + side * (width * offset);
            column.y = 0;
            for (int i = 1; i < street.Length; i++)
            {
                Vector3 a = street[i - 1], b = street[i];
                a.y = b.y = 0;
                Vector3 span = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(column - a, span) / span.sqrMagnitude);
                if ((column - (a + span * t)).sqrMagnitude < clearance * clearance) return false;
            }
        }
        return true;
    }

    static void Parapet(Pieces deck, Vector3 start, Vector3 end, int segment, float side,
        (int Segment, float Along, int Side)[] merges, bool openStart, bool openEnd)
    {
        if (merges == null && !openStart && !openEnd)
        {
            deck.Beam(start, end, .52f, .9f, 1.1f);
            return;
        }
        float length = Vector3.Distance(start, end);
        float from = openStart ? .5f : 0;
        float to = openEnd ? .5f : 1;
        if (merges != null)
        {
            foreach (var join in merges)
            {
                if (join.Segment != segment || join.Side != side) continue;
                bool outerApproach = join == HoweMerge || join == SeymourMerge;
                float before = Mathf.Max(from, join.Along - (outerApproach ? 39 : 13) / length);
                if (before > from)
                    deck.Beam(Vector3.Lerp(start, end, from), Vector3.Lerp(start, end, before), .52f, .9f);
                from = Mathf.Max(from, join.Along + (outerApproach ? 6 : 13) / length);
            }
        }
        if (to > from)
            deck.Beam(Vector3.Lerp(start, end, from), Vector3.Lerp(start, end, to), .52f, .9f);
    }

    // Frame 152 shows a continuous ground-level street underneath the approach structures.
    static Vector3[] PacificStreet() => new[] {
        (CutSouthwest + CutNortheast) * .5f,
        North(294, 932, .046f), North(291, 911, .046f), EastLoopStreet + Vector3.up * .046f,
        North(256, 866, .046f), North(233, 845, .046f), WestLoopStreet + Vector3.up * .046f,
        North(182, 799, .046f), North(155, 775, .046f), North(131, 753, .046f)
    };

    // Both ramps meet the westbound carriageway. Use the road section itself to
    // locate the turnout and merge within that carriageway as its alignment bends.
    static Vector3 PacificLane(Vector3[] street, Vector3 junction)
    {
        int index = Array.IndexOf(street, junction + Vector3.up * .046f);
        return junction + RoadEdge(street, index, PacificHalfWidth * .48f);
    }

    static void NorthBank(Pieces ground, Pieces street, Pieces frontage, Vector3[] pacific)
    {
        Vector3 left = CutSouthwest, right = CutNortheast;
        for (int i = 1; i < pacific.Length; i++)
        {
            Vector3 edge = RoadEdge(pacific, i, PacificHalfWidth);
            Vector3 nextLeft = pacific[i] - edge;
            Vector3 nextRight = pacific[i] + edge;
            street.Quad(left, nextLeft, nextRight, right);
            left = nextLeft;
            right = nextRight;
        }

        // Continue the low bank around the cut without burying the street beneath
        // the former provisional landing pad. The inland edges are study limits.
        ground.Platform(new[] {
            North(24, 1077, -.12f), North(55, 1108, -.12f), North(92, 1121, -.12f),
            North(136, 1112, -.12f), North(205, 1050, -.12f), North(321, 985, -.12f),
            North(442, 957, -.12f), North(482, 905, -.12f), North(507, 794, -.12f),
            North(416, 685, -.12f), North(267, 637, -.12f), North(161, 710, -.12f),
            North(97, 756, -.12f), North(69, 902, -.12f)
        });
        ground.Platform(new[] {
            North(335, 736, .3f), North(354, 706, 7), North(379, 727, 7),
            North(354, 755, .3f)
        });

        // Low roof masses only in the built lots visible on the inland side of the bend.
        Roof(frontage, 389, 867, 406, 847, 17, 5);
        Roof(frontage, 408, 887, 432, 860, 16, 5);
        // Frame 152 separates this roof from the two buildings farther south along Richards.
        Roof(frontage, 439, 883, 452, 870, 14, 6);
    }

    static void Roof(Pieces frontage, float x0, float z0, float x1, float z1, float width, float height)
    {
        Vector3 start = North(x0, z0, height * .5f - .12f);
        Vector3 end = North(x1, z1, start.y);
        frontage.Beam(start, end, width, height);
    }

    static void Pier(Pieces piers, Vector3 top, Vector3 side, float width, float thickness)
    {
        Vector3 cap = side * width * .5f;
        piers.Beam(top - cap, top + cap, thickness + .8f, 1.4f);
        foreach (float offset in new[] { -.34f, .34f })
        {
            Vector3 column = top + side * (width * offset) - Vector3.up * .5f;
            piers.Box(new Vector3(column.x, (column.y - 3) * .5f, column.z),
                Quaternion.LookRotation(side), new Vector3(thickness, column.y + 3, thickness * 1.25f));
        }
    }

    static void MarineTruss(Pieces truss, Pieces piers, Vector3 start, Vector3 end)
    {
        Vector3 side = Across(start, end);
        // Eight support stations. Panel depths approximate the deeper cantilever portions.
        int[] supports = { 0, 3, 6, 9, 17, 20, 23, 26 };
        float[] depths = {
            3, 4, 5, 6, 5, 5, 6, 8, 10, 13, 10, 8, 6, 6, 6, 8, 10, 13, 10, 8, 6, 5, 5, 6, 5, 4, 3
        };
        for (int i = 0; i < depths.Length; i++)
        {
            Vector3 top = Vector3.Lerp(start, end, (float)i / (depths.Length - 1)) - Vector3.up * 2.3f;
            Vector3 bottom = top - Vector3.up * depths[i];
            if (Array.IndexOf(supports, i) >= 0)
                Pier(piers, bottom, side, DeckWidth * .84f, 4);
            if (i == 0) continue;
            Vector3 previousTop = Vector3.Lerp(start, end, (float)(i - 1) / (depths.Length - 1)) - Vector3.up * 2.3f;
            Vector3 previousBottom = previousTop - Vector3.up * depths[i - 1];
            foreach (float edge in new[] { -1f, 1f })
            {
                Vector3 offset = side * (edge * DeckWidth * .36f);
                truss.Beam(previousBottom + offset, bottom + offset, .84f, 1.05f, .2f);
                truss.Beam(previousTop + offset, top + offset, .8f, .85f, .2f);
                truss.Beam(top + offset, bottom + offset, .53f, .53f, .15f);
                truss.Beam(i % 2 == 0 ? previousBottom + offset : previousTop + offset,
                    i % 2 == 0 ? top + offset : bottom + offset, .55f, .65f, .15f);
            }
            truss.Beam(bottom - side * DeckWidth * .36f, bottom + side * DeckWidth * .36f, .55f, .55f);
        }
    }

    static Vector3 RoadEdge(Vector3[] points, int index, float width)
    {
        int last = points.Length - 1;
        Vector3 incoming = Across(points[Mathf.Max(0, index - 1)], points[Mathf.Max(1, index)]);
        Vector3 outgoing = Across(points[Mathf.Min(last - 1, index)], points[Mathf.Min(last, index + 1)]);
        Vector3 edge = (incoming + outgoing).normalized;
        return edge * (width / Vector3.Dot(edge, outgoing));
    }

    sealed class Pieces
    {
        static readonly int[] Faces = {
            0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4,
            3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5
        };
        static readonly Vector3[] Corners = {
            new(-.5f, -.5f, -.5f), new(.5f, -.5f, -.5f), new(.5f, .5f, -.5f), new(-.5f, .5f, -.5f),
            new(-.5f, -.5f, .5f), new(.5f, -.5f, .5f), new(.5f, .5f, .5f), new(-.5f, .5f, .5f)
        };

        readonly MeshFilter filter;
        readonly List<Vector3> vertices = new();
        public Mesh Mesh { get; private set; }

        public Pieces(GameObject root, string name, Material material)
        {
            var part = TransportPrefabAuthor.CreateChild(root.transform, name);
            filter = part.AddComponent<MeshFilter>();
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        public void Box(Vector3 center, Quaternion rotation, Vector3 scale)
        {
            foreach (int corner in Faces)
                vertices.Add(center + rotation * Vector3.Scale(Corners[corner], scale));
        }

        public void Beam(Vector3 start, Vector3 end, float width, float depth, float overlap = 0)
        {
            Vector3 direction = end - start;
            Vector3 up = Mathf.Abs(Vector3.Dot(direction.normalized, Vector3.up)) > .99f
                ? Vector3.forward : Vector3.up;
            Box((start + end) * .5f, Quaternion.LookRotation(direction, up),
                new Vector3(width, depth, direction.magnitude + overlap));
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Triangle(a, b, c);
            Triangle(a, c, d);
        }

        void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
        }

        // Each landing outline is a low convex shoreline proxy.
        public void Platform(Vector3[] outline)
        {
            Vector3 center = Vector3.zero;
            foreach (Vector3 point in outline) center += point;
            center /= outline.Length;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector3 a = outline[i], b = outline[(i + 1) % outline.Length];
                if (Vector3.Cross(a - center, b - center).y < 0) (a, b) = (b, a);
                Triangle(center, a, b);
                Quad(b, a, new Vector3(a.x, -3, a.z), new Vector3(b.x, -3, b.z));
            }
        }

        public void SaveMesh(string path)
        {
            Mesh = new Mesh { name = filter.name };
            Mesh.SetVertices(vertices);
            var indices = new int[vertices.Count];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;
            Mesh.SetTriangles(indices, 0);
            Mesh.RecalculateNormals();
            var existing = Array.Find(AssetDatabase.LoadAllAssetsAtPath(path),
                asset => asset is Mesh && asset.name == filter.name) as Mesh;
            if (existing)
            {
                EditorUtility.CopySerializedIfDifferent(Mesh, existing);
                UnityEngine.Object.DestroyImmediate(Mesh);
                Mesh = existing;
            }
            else if (AssetDatabase.LoadMainAssetAtPath(path)) AssetDatabase.AddObjectToAsset(Mesh, path);
            else AssetDatabase.CreateAsset(Mesh, path);
            filter.sharedMesh = Mesh;
        }
    }
}
