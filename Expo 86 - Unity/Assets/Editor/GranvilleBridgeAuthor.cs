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
    const string FrontagePrefabPath = "Assets/Data/Fairgrounds/GranvilleNorthFrontage.prefab";
    const string FrontageMeshPath = "Assets/Data/Fairgrounds/GranvilleNorthFrontageMeshes.asset";
    const float DeckWidth = 29f;
    const float RampWidth = 8f;

    // Segment indices follow the north deck from downtown towards False Creek.
    static readonly (int Segment, float Along, int Side) WestLoopMerge = (2, .83f, 1);
    static readonly (int Segment, float Along, int Side) EastLoopMerge = (1, .78f, -1);
    static readonly (int Segment, float Along, int Side) HoweMerge = (4, .58f, 1);
    static readonly (int Segment, float Along, int Side) SeymourMerge = (4, .57f, -1);

    static readonly Vector3 CutSouthwest = new(-1839.36905f, .046f, 140.93600f);
    static readonly Vector3 CutNortheast = new(-1820.84561f, .046f, 160.50229f);
    const float PacificHalfWidth = 9.5f;

    // Distances along Pacific Street from the eastern seam to the two curb openings.
    const float EastMouthStart = 29.58f;
    const float EastMouthEnd = 40.50f;
    const float WestMouthStart = 158.19f;
    const float WestMouthEnd = 170.77f;
    const float LoopPavementHalfWidth = RampWidth / 2 - 1.25f;
    static Vector3 EastLoopThroat => North(315, 895, .95f);
    static Vector3 EastLoopApproach => North(329, 891, 2.45f);
    static Vector3 WestLoopThroat => North(194, 786, 1.25f);
    static Vector3 WestLoopApproach => North(195, 773, 2.6f);

    [MenuItem("Expo 86/Rebuild Granville Bridge scenery")]
    public static void Build() => TransportPrefabAuthor.InTemporaryScene(BuildPrefab);

    [MenuItem("Expo 86/Rebuild Pacific Street beneath Granville")]
    public static void BuildPacificFrontage() =>
        TransportPrefabAuthor.InTemporaryScene(scene => SavePacificFrontage(scene, PacificStreet()));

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
        var northBankCollision = new Pieces(root, "Granville north bank walking surface", null, collisionOnly: true);
        var mainland = new Pieces(root, "Fairview west - mainland terrain", MaterialAt("Data/SwissPavilion/Leaf.mat"));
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
            North(358, 862, 7.4f), North(351, 875, 5.5f), North(341, 885, 3.95f),
            EastLoopApproach, EastLoopThroat
        };
        // Reserve the full corridor under Seymour, including the new ground-level mouth.
        var eastLoopClearance = new Vector3[eastLoopPoints.Length + 3];
        eastLoopPoints.CopyTo(eastLoopClearance, 0);
        eastLoopClearance[^3] = North(303, 896, 0);
        eastLoopClearance[^2] = North(292, 891, 0);
        eastLoopClearance[^1] = North(281.845f, 883.109f, 0);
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
            freeEnds: true, streetBelow: pacific, approachSide: SeymourMerge.Side, crossingBelow: eastLoopClearance);
        Road(deck, howeRoad, truss, piers, howe, RampWidth, true,
            freeEnds: true, streetBelow: pacific, approachSide: HoweMerge.Side);

        Road(deck, westLoop, truss, piers, new[] {
            Merge(north, WestLoopMerge), North(248, 824, 17.4f), North(260, 810, 16),
            North(270, 794, 14.4f), North(278, 777, 12.8f), North(276, 761, 11.3f),
            North(268, 749, 9.9f), North(255, 741, 8.6f), North(241, 738, 7.4f),
            North(225, 741, 6.0f), North(211, 748, 4.8f), North(201, 759, 3.7f),
            WestLoopApproach, WestLoopThroat
        }, RampWidth, true, freeEnds: true, streetBelow: pacific);
        Road(deck, eastLoop, truss, piers, eastLoopPoints, RampWidth, true, freeEnds: true, streetBelow: pacific);

        MarineTruss(truss, piers, north[^1], crossingEnd);

        // The existing water box has its western face at X -2060.
        creek.Box(new Vector3(-2390, -4.55f, -110), Quaternion.identity, new Vector3(660, .1f, 1004));
        SouthShore(ground, mainland);

        NorthBank(ground, northBankCollision);
        SavePacificFrontage(temporary, pacific, rebuildBuildings: true);

        var inlandRoads = new Pieces(root, "Granville north approaches to Davie Street", MaterialAt("Waterfront/CentreBase.mat"));
        var inlandBanks = new Pieces(root, "Granville north approach embankments", concrete);
        NorthStreetConnections(inlandRoads, inlandBanks, north, howe, seymour);

        var parts = new[] { deck, roadway, howeRoad, seymourRoad, westLoop, eastLoop, truss, piers, ground, mainland, creek,
            inlandRoads, inlandBanks, northBankCollision };

        foreach (var part in parts) part.SaveMesh(MeshPath);
        northBankCollision.AddMeshCollider();
        SaveWestNorthBank(root);
        TransportPrefabAuthor.Save(root, PrefabPath);
        AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(MeshPath));
    }

    // The frame 187 crop was rotated 180 degrees. These points trace its July shore and
    // local quay; the inland connection follows the cross street visible in frame 152.
    static void SaveWestNorthBank(GameObject root)
    {
        static Vector3 Point(Vector2 image, float height) =>
            Shore187(344.5f + image.x * .5f, 40.5f + image.y * .5f, height);

        var terrain = new Pieces(root, "Granville west north-bank terrain", MaterialAt("Waterfront/Paving.mat"));
        var walking = new Pieces(root, "Granville west north-bank walking surface", null, collisionOnly: true);
        var quay = new Pieces(root, "Granville west marina quay and shore walk", MaterialAt("Data/PavilionWatch/Silver.mat"));
        var access = new Pieces(root, "Granville west marina access road", MaterialAt("Waterfront/CentreBase.mat"));

        var coast = new Vector2[] {
            new Vector2(763, 381), new Vector2(743, 364), new Vector2(722, 345), new Vector2(697, 322),
            new Vector2(675, 301), new Vector2(655, 275), new Vector2(642, 253), new Vector2(634, 228),
            new Vector2(632, 196), new Vector2(638, 166), new Vector2(650, 143), new Vector2(645, 135),
            new Vector2(620, 120), new Vector2(566, 179), new Vector2(520, 141), new Vector2(480, 106),
            new Vector2(467, 93), new Vector2(450, 99), new Vector2(429, 95), new Vector2(411, 84),
            new Vector2(400, 68), new Vector2(395, 45), new Vector2(402, 21), new Vector2(417, 0),
            new Vector2(425, -17), new Vector2(420, -43), new Vector2(410, -63)
        };
        var outline = new Vector2[] {
            new Vector2(763, 381), new Vector2(743, 364), new Vector2(722, 345), new Vector2(697, 322),
            new Vector2(675, 301), new Vector2(655, 275), new Vector2(642, 253), new Vector2(634, 228),
            new Vector2(632, 196), new Vector2(638, 166), new Vector2(650, 143), new Vector2(645, 135),
            new Vector2(620, 120), new Vector2(566, 179), new Vector2(520, 141), new Vector2(480, 106),
            new Vector2(467, 93), new Vector2(450, 99), new Vector2(429, 95), new Vector2(411, 84),
            new Vector2(400, 68), new Vector2(395, 45), new Vector2(402, 21), new Vector2(417, 0),
            new Vector2(425, -17), new Vector2(420, -43), new Vector2(410, -63), new Vector2(396, -125),
            new Vector2(425, -230), new Vector2(513, -399), new Vector2(720, -450), new Vector2(936, -418),
            new Vector2(909, -261), new Vector2(853, 31)
        };
        var apron = new Vector2[] {
            new Vector2(568, 176), new Vector2(566, 179), new Vector2(520, 141), new Vector2(480, 106),
            new Vector2(498, 86), new Vector2(542, 112), new Vector2(582, 143), new Vector2(611, 130)
        };
        var curvedShoreWalk = new Vector2[] {
            new Vector2(663, 157), new Vector2(655, 178), new Vector2(649, 197), new Vector2(650, 220),
            new Vector2(657, 241), new Vector2(669, 262), new Vector2(687, 282), new Vector2(707, 303),
            new Vector2(728, 326), new Vector2(718, 336), new Vector2(695, 314), new Vector2(675, 292),
            new Vector2(657, 270), new Vector2(645, 247), new Vector2(637, 222), new Vector2(636, 197),
            new Vector2(643, 173), new Vector2(650, 154)
        };
        var road = new Vector2[] {
            new Vector2(1032, -219), new Vector2(1001, -175), new Vector2(955, -132), new Vector2(905, -79),
            new Vector2(853, -23), new Vector2(808, 26), new Vector2(775, 64), new Vector2(721, 123),
            new Vector2(678, 118), new Vector2(642, 97), new Vector2(606, 120), new Vector2(573, 158)
        };

        var bankTop = Array.ConvertAll(outline, sample => Point(sample, -.12f));
        terrain.ShoreTop(bankTop);
        terrain.ShoreWalls(Array.ConvertAll(coast, sample => Point(sample, -.12f)));
        walking.ShoreTop(bankTop);
        quay.ShoreTop(Array.ConvertAll(apron, sample => Point(sample, .04f)));
        quay.ShoreTop(Array.ConvertAll(curvedShoreWalk, sample => Point(sample, .04f)));

        Vector3 left = default, right = default;
        for (int i = 0; i < road.Length; i++)
        {
            float height = i == 0 || i == road.Length - 1 ? .043f : .054f;
            Vector3 center = Point(road[i], height);
            Vector3 before = Point(road[Mathf.Max(i - 1, 0)], height);
            Vector3 after = Point(road[Mathf.Min(i + 1, road.Length - 1)], height);
            Vector3 halfWidth = Vector3.Cross(after - before, Vector3.up).normalized * 3.25f;
            Vector3 nextLeft = center + halfWidth;
            Vector3 nextRight = center - halfWidth;
            if (i > 0)
            {
                access.Triangle(left, nextLeft, right);
                access.Triangle(right, nextLeft, nextRight);
            }

            left = nextLeft;
            right = nextRight;
        }

        terrain.SaveMesh(MeshPath);
        foreach (var surface in new[] { walking, quay, access })
        {
            surface.SaveMesh(MeshPath);
            surface.AddMeshCollider();
        }
    }

    static void SouthShore(Pieces paving, Pieces mainland)
    {
        // July 1986 GeoBC BC86039-187 thumbnail, rotated 180 degrees.
        // The two outlines meet under the Granville approach between the inlet and the cove.
        Vector3[] westBank = {
            Shore187(149, 348, 0), Shore187(150, 370, 0), Shore187(160, 389, 0),
            Shore187(181, 400, 0), Shore187(201, 405, 0), Shore187(199, 431, 0),
            Shore187(210, 459, 0), Shore187(221, 474, 0), Shore187(253, 467, 0),
            Shore187(275, 481, 0), Shore187(288, 498, 0), Shore187(311, 511, 0),
            Shore187(326, 531, 0), Shore187(337, 554, 0), Shore187(338, 574, 0),
            Shore187(355, 590, 0), Shore187(374, 606, 0)
        };
        Vector3[] island = {
            westBank[^1], Shore187(374, 572, 0), Shore187(376, 543, 0),
            Shore187(365, 513, 0), Shore187(357, 492, 0), Shore187(348, 466, 0),
            Shore187(345, 440, 0), Shore187(345, 403, 0), Shore187(348, 365, 0),
            Shore187(350, 320, 0), Shore187(355, 281, 0), Shore187(375, 254, 0),
            Shore187(412, 230, 0), Shore187(436, 237, 0), Shore187(452, 222, 0),
            Shore187(496, 220, 0), Shore187(524, 234, 0), Shore187(550, 247, 0),
            Shore187(576, 278, 0), Shore187(594, 302, 0), Shore187(608, 326, 0),
            Shore187(636, 352, 0), Shore187(666, 390, 0), Shore187(706, 437, 0),
            Shore187(748, 491, 0), Shore187(782, 530, 0), Shore187(814, 571, 0),
            Shore187(840, 604, 0), Shore187(868, 637, 0), Shore187(863, 675, 0),
            Shore187(859, 715, 0), Shore187(858, 746, 0), Shore187(854, 778, 0),
            Shore187(842, 784, 0), Shore187(811, 775, 0), Shore187(776, 763, 0),
            Shore187(706, 760, 0), Shore187(684, 749, 0), Shore187(647, 734, 0),
            Shore187(613, 727, 0), Shore187(582, 716, 0)
        };
        Vector3[] cove = {
            island[^1], Shore187(578, 740, 0), Shore187(572, 758, 0),
            Shore187(579, 776, 0), Shore187(593, 787, 0), Shore187(611, 789, 0),
            Shore187(629, 778, 0), Shore187(642, 779, 0), Shore187(652, 793, 0),
            Shore187(667, 820, 0), Shore187(671, 838, 0),
            WesternFrame(197, 853, 0)
        };
        Vector3[] walk = {
            cove[0], Shore187(569, 738, .12f), Shore187(563, 759, .12f),
            Shore187(572, 782, .12f), Shore187(589, 796, .12f), Shore187(614, 798, .12f),
            Shore187(632, 787, .12f), Shore187(637, 788, .12f), Shore187(644, 798, .12f),
            Shore187(659, 824, .12f), Shore187(663, 843, .12f),
            WesternFrame(197, 862, .12f)
        };

        paving.ShoreTop(island);
        paving.ShoreWalls(island);
        paving.ShoreWalls(westBank);
        paving.ShoreWalls(cove);
        paving.Triangle(cove[0], cove[1], walk[1]);
        for (int i = 1; i < cove.Length - 1; i++)
            paving.Quad(cove[i], cove[i + 1], walk[i + 1], walk[i]);

        var outline = new List<Vector3>(westBank);
        outline.AddRange(walk);
        outline.Add(WesternFrame(197, 1210, 7));
        outline.Add(Shore187(80, 1199, 7));
        outline.Add(Shore187(80, 864, 6));
        outline.Add(Shore187(85, 667, 4.5f));
        outline.Add(Shore187(86, 380, 2));
        mainland.ShoreTop(outline);
    }

    static Vector3 Shore187(float column, float row, float height) =>
        WesternFrame(column - 476, row + 11, height);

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
        North(312.1f, 921.5f, .046f), North(296, 904.7f, .046f), North(278, 886, .046f),
        North(256, 866, .046f), North(233, 845, .046f), North(210, 824, .046f),
        North(182, 799, .046f), North(155, 775, .046f), North(131, 753, .046f),
        North(104, 729, .046f), North(72, 698, .046f)
    };

    static void SavePacificFrontage(Scene scene, Vector3[] pacific, bool rebuildBuildings = false)
    {
        var root = TransportPrefabAuthor.CreateObject(scene, "GranvilleNorthFrontage");
        var street = new Pieces(root, "Pacific Street below the north approaches", MaterialAt("Waterfront/CentreBase.mat"));
        var edges = new Pieces(root, "Pacific Street kerbs and median", MaterialAt("Waterfront/Paving.mat"));
        var paint = new Pieces(root, "Pacific Street lane markings", MaterialAt("Waterfront/CentreStructure.mat"));
        var westMouth = new Pieces(root, "West Pacific loop mouth", MaterialAt("Waterfront/CentreBase.mat"));
        var eastMouth = new Pieces(root, "East Pacific loop mouth", MaterialAt("Waterfront/CentreBase.mat"));
        var parkingAccess = new Pieces(root, "Granville loop parking access", MaterialAt("Waterfront/CentreBase.mat"));
        var frontage = new Pieces(root, "North-bank building envelopes", MaterialAt("Waterfront/CentreStructure.mat"));
        var left = new Vector3[pacific.Length];
        var right = new Vector3[pacific.Length];
        var medianLeft = new Vector3[pacific.Length];
        var medianRight = new Vector3[pacific.Length];
        var stations = new float[pacific.Length];
        left[0] = CutSouthwest;
        right[0] = CutNortheast;
        Vector3 seamAcross = (right[0] - left[0]).normalized;
        medianLeft[0] = pacific[0] - seamAcross * .879f;
        medianRight[0] = pacific[0] + seamAcross * .88f;

        // Offsets in metres at the traced Pacific Street points, from east to west.
        // The 1986 aerial shows a planted median and a broader westbound roadway between
        // the loops. The 2022 orthophoto shows the curb lane feeding the west ramp.
        var offsets = new (float Left, float MedianLeft, float MedianRight, float Right)[]
        {
            (0, 0, 0, 0), // The adjoining frontage supplies the seam above.
            (-10, -2.2f, 1.5f, 12.9f),
            (-11, -4.1f, 2.1f, 11.8f),
            (-12.2f, -5.2f, 1.1f, 12.2f),
            (-12.5f, -5.3f, 1.3f, 13.2f),
            (-12.1f, -4.9f, 1.5f, 13.1f),
            (-11.7f, -4.4f, 1.8f, 12.8f),
            (-11.3f, -3.2f, 1.6f, 10.4f),
            (-9.8f, -1.8f, 1.4f, 10.1f),
            (-PacificHalfWidth, -.65f, .65f, PacificHalfWidth),
            (-PacificHalfWidth, -.65f, .65f, PacificHalfWidth),
            (-PacificHalfWidth, -.65f, .65f, PacificHalfWidth)
        };
        for (int i = 1; i < pacific.Length; i++)
        {
            stations[i] = stations[i - 1] + Vector3.Distance(pacific[i - 1], pacific[i]);
            Vector3 across = RoadEdge(pacific, i, 1);
            var section = offsets[i];
            left[i] = pacific[i] + across * section.Left;
            right[i] = pacific[i] + across * section.Right;
            medianLeft[i] = pacific[i] + across * section.MedianLeft;
            medianRight[i] = pacific[i] + across * section.MedianRight;
        }
        Vector3 west = (pacific[^1] - pacific[^2]).normalized;
        // Meet the existing western ground limit with a full-width end section.
        left[^1] += west * ((-2060 - left[^1].x) / west.x);
        right[^1] += west * ((-2060 - right[^1].x) / west.x);
        medianLeft[^1] += west * ((-2060 - medianLeft[^1].x) / west.x);
        medianRight[^1] += west * ((-2060 - medianRight[^1].x) / west.x);
        float length = stations[^1];
        for (int i = 1; i < pacific.Length; i++)
            street.Quad(left[i - 1], left[i], right[i], right[i - 1]);

        void Band(Pieces part, float begin, float end,
            Func<(Vector3 Left, Vector3 MedianLeft, Vector3 MedianRight, Vector3 Right, Vector3 Across), float,
                (Vector3 Low, Vector3 High)> bounds, float height, bool raised = false)
        {
            for (int i = 1; i < stations.Length; i++)
            {
                float a = Mathf.Max(begin, stations[i - 1]);
                float b = Mathf.Min(end, stations[i]);
                if (a >= b) continue;
                (Vector3 Low, Vector3 High) At(float station)
                {
                    float t = Mathf.InverseLerp(stations[i - 1], stations[i], station);
                    Vector3 south = Vector3.Lerp(left[i - 1], left[i], t);
                    Vector3 north = Vector3.Lerp(right[i - 1], right[i], t);
                    return bounds((south, Vector3.Lerp(medianLeft[i - 1], medianLeft[i], t),
                        Vector3.Lerp(medianRight[i - 1], medianRight[i], t),
                        north, (north - south).normalized), station);
                }
                var (p, s) = At(a);
                var (q, r) = At(b);
                Vector3 up = Vector3.up * height;
                part.Quad(p + up, q + up, r + up, s + up);
                if (!raised) continue;
                part.Quad(q, q + up, p + up, p);
                part.Quad(s, s + up, r + up, r);
            }
        }

        AddLoopMouth(eastMouth, EastLoopApproach, EastLoopThroat, right, stations, EastMouthStart, EastMouthEnd);
        AddLoopMouth(westMouth, WestLoopApproach, WestLoopThroat, right, stations, WestMouthStart, WestMouthEnd);
        AddLoopParkingAccess(parkingAccess);
        Band(edges, 0, length, (s, _) => (s.Left, s.Left + s.Across * .33f), .14f, raised: true);
        foreach (var (begin, end) in new[] { (0f, EastMouthStart), (EastMouthEnd, WestMouthStart), (WestMouthEnd, length) })
        {
            Band(edges, begin, end, (s, _) => (s.Right - s.Across * .33f, s.Right), .14f, raised: true);
            Band(paint, begin, end, (s, _) => (s.Right - s.Across * .65f, s.Right - s.Across * .47f), .015f);
        }
        Band(edges, 0, length, (s, _) => (s.MedianLeft, s.MedianRight), .135f, raised: true);
        Band(paint, 0, length, (s, _) => (s.Left + s.Across * .47f, s.Left + s.Across * .65f), .015f);
        Band(paint, 0, length, (s, _) => (s.MedianLeft - s.Across * .32f, s.MedianLeft - s.Across * .14f), .015f);
        Band(paint, 0, length, (s, _) => (s.MedianRight + s.Across * .14f, s.MedianRight + s.Across * .32f), .015f);

        const float auxiliaryWidth = 3.6f;
        float AuxiliaryWidth(float station) => auxiliaryWidth * Mathf.Min(
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(EastMouthStart, EastMouthEnd, station)),
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(WestMouthEnd, WestMouthStart, station)));
        (Vector3, Vector3) Stripe(Vector3 center, Vector3 across) =>
            (center - across * .06f, center + across * .06f);
        for (float start = 3; start + 3 <= length; start += 8)
        {
            Band(paint, start, start + 3,
                (s, _) => Stripe((s.Left + s.MedianLeft) * .5f + s.Across * .16f, s.Across), .015f);
            Band(paint, start, start + 3, (s, station) => Stripe(
                (s.Right + s.MedianRight - s.Across * (AuxiliaryWidth(station) + .33f)) * .5f,
                s.Across), .015f);
        }
        for (float start = EastMouthEnd + 1; start + 3 <= WestMouthStart; start += 8)
            Band(paint, start, start + 3, (s, _) =>
                Stripe(s.Right - s.Across * (auxiliaryWidth + .33f), s.Across), .015f);

        // A street-only rebuild retains the authored roofs in the frontage prefab.
        var savedBuildings = Array.Find(AssetDatabase.LoadAllAssetsAtPath(FrontageMeshPath),
            asset => asset is Mesh && asset.name == "North-bank building envelopes") as Mesh;
        if (!rebuildBuildings && savedBuildings)
            frontage.UseMesh(savedBuildings);
        else
        {
            Roof(frontage, 389, 867, 406, 847, 17, 5);
            Roof(frontage, 408, 887, 432, 860, 16, 5);
            Roof(frontage, 439, 883, 452, 870, 14, 6);
            frontage.SaveMesh(FrontageMeshPath);
        }
        street.SaveMesh(FrontageMeshPath, "GranvilleNorthFrontageMeshes");
        edges.SaveMesh(FrontageMeshPath);
        paint.SaveMesh(FrontageMeshPath);
        westMouth.SaveMesh(FrontageMeshPath);
        eastMouth.SaveMesh(FrontageMeshPath);
        parkingAccess.SaveMesh(FrontageMeshPath);
        street.AddMeshCollider();
        westMouth.AddMeshCollider();
        eastMouth.AddMeshCollider();
        parkingAccess.AddMeshCollider();
        TransportPrefabAuthor.Save(root, FrontagePrefabPath);
        AssetDatabase.SaveAssetIfDirty(AssetDatabase.GUIDFromAssetPath(FrontageMeshPath));
    }

    static void AddLoopParkingAccess(Pieces access)
    {
        // Frame 152 traces the two legs off Drake. The 2002 Rolston Crescent
        // naming report confirms the existing lane passed under the bridge.
        // The short driveways into each parking aisle are inferred in the shadow.
        var rim = new (float Column, float Row)[] {
            (330.98f, 813.29f), (330.52f, 824.26f), (324.48f, 823.74f), (324.98f, 811.74f),
            (325.37f, 810.41f), (332.92f, 801.72f), (338.64f, 798.51f), (324.10f, 791.22f),
            (307.80f, 779.02f), (292.44f, 766.71f), (285.59f, 757.68f), (281.68f, 762.59f),
            (273.45f, 766.71f), (268.23f, 768.81f), (265.77f, 763.19f), (270.66f, 761.23f),
            (277.95f, 757.59f), (282.12f, 752.04f), (278.19f, 736.05f), (280.47f, 719.38f),
            (288.91f, 703.62f), (300.91f, 687.62f), (312.98f, 672.54f), (319.02f, 677.46f),
            (307.06f, 692.42f), (295.26f, 708.15f), (287.70f, 722.33f), (285.88f, 735.95f),
            (289.50f, 750.45f), (297.71f, 761.38f), (312.25f, 773.02f), (327.91f, 784.76f),
            (347.22f, 794.42f), (361.08f, 798.12f), (374.36f, 796.35f), (386.41f, 787.08f),
            (398.19f, 775.30f), (409.13f, 763.35f), (414.87f, 768.65f), (403.76f, 780.76f),
            (391.76f, 792.76f), (377.76f, 803.46f), (360.92f, 805.81f), (345.51f, 801.77f),
            (336.98f, 806.43f)
        };
        // The tips overlap the lot asphalt by a few metres at a negligible grade step.
        access.ShoreTop(Array.ConvertAll(rim, point => North(point.Column, point.Row, .032f)));
    }

    static void AddLoopMouth(Pieces mouth, Vector3 approach, Vector3 throat, Vector3[] streetEdge,
        float[] stations, float from, float to)
    {
        var curb = new List<Vector3>();
        for (int i = 1; i < stations.Length; i++)
        {
            float a = Mathf.Max(from, stations[i - 1]);
            float b = Mathf.Min(to, stations[i]);
            if (a >= b) continue;
            if (curb.Count == 0)
                curb.Add(Vector3.Lerp(streetEdge[i - 1], streetEdge[i],
                    Mathf.InverseLerp(stations[i - 1], stations[i], a)));
            curb.Add(Vector3.Lerp(streetEdge[i - 1], streetEdge[i],
                Mathf.InverseLerp(stations[i - 1], stations[i], b)));
        }
        Vector3 side = Across(approach, throat) * LoopPavementHalfWidth;
        Vector3 left = throat - side + Vector3.up * .045f;
        Vector3 right = throat + side + Vector3.up * .045f;
        if (Vector3.Dot(curb[^1] - curb[0], right - left) < 0) curb.Reverse();

        // Loft the ramp down to the exact street edge, including any corner along that edge.
        // Interpolation flattens the grade at the join without letting the ramp cover the lane.
        const int bands = 8;
        float top = throat.y + .045f;
        float grade = (throat.y - approach.y) /
            Vector3.Distance(new Vector3(approach.x, 0, approach.z), new Vector3(throat.x, 0, throat.z));
        float gradeDistance = Vector3.Distance(throat, (curb[0] + curb[^1]) * .5f);
        float startSlope = Mathf.Max(3 * (curb[0].y - top), grade * gradeDistance);
        Vector3 Point(float across, float t, Vector3 edge)
        {
            Vector3 p = Vector3.Lerp(Vector3.Lerp(left, right, across), edge, t);
            float t2 = t * t, t3 = t2 * t;
            p.y = (2 * t3 - 3 * t2 + 1) * top + (t3 - 2 * t2 + t) * startSlope
                + (-2 * t3 + 3 * t2) * edge.y;
            return p;
        }
        float length = 0;
        for (int i = 1; i < curb.Count; i++) length += Vector3.Distance(curb[i - 1], curb[i]);
        float offset = 0;
        for (int i = 1; i < curb.Count; i++)
        {
            float a = offset / length;
            offset += Vector3.Distance(curb[i - 1], curb[i]);
            float b = offset / length;
            for (int j = 0; j < bands; j++)
            {
                float t0 = (float)j / bands, t1 = (float)(j + 1) / bands;
                Vector3 p = Point(a, t0, curb[i - 1]), q = Point(a, t1, curb[i - 1]);
                Vector3 r = Point(b, t1, curb[i]), s = Point(b, t0, curb[i]);
                mouth.Quad(p, q, r, s);
                if (i == 1) mouth.Quad(q, p, new Vector3(p.x, -.12f, p.z), new Vector3(q.x, -.12f, q.z));
                if (i == curb.Count - 1) mouth.Quad(s, r, new Vector3(r.x, -.12f, r.z), new Vector3(s.x, -.12f, s.z));
            }
        }
    }

    static void NorthBank(Pieces ground, Pieces northBankCollision)
    {
        // Continue the low bank around the cut without burying the street beneath
        // the former provisional landing pad. The inland edges are study limits.
        ground.Platform(new[] {
            North(24, 1077, -.12f), North(55, 1108, -.12f), North(92, 1121, -.12f),
            North(136, 1112, -.12f), North(205, 1050, -.12f), North(321, 985, -.12f),
            North(442, 957, -.12f), North(482, 905, -.12f), North(507, 794, -.12f),
            North(416, 685, -.12f), North(267, 637, -.12f), North(161, 710, -.12f),
            North(97, 756, -.12f), North(69, 902, -.12f)
        }, 8, northBankCollision);
        ground.Platform(new[] {
            North(335, 736, .3f), North(354, 706, 7), North(379, 727, 7),
            North(354, 755, .3f)
        });

    }

    static void Roof(Pieces frontage, float x0, float z0, float x1, float z1, float width, float height)
    {
        Vector3 start = North(x0, z0, height * .5f - .12f);
        Vector3 end = North(x1, z1, start.y);
        frontage.Beam(start, end, width, height);
    }

    static void Pier(Pieces piers, Vector3 top, Vector3 side, float width, float thickness, float foot = -3f)
    {
        Vector3 cap = side * width * .5f;
        piers.Beam(top - cap, top + cap, thickness + .8f, 1.4f);
        foreach (float offset in new[] { -.34f, .34f })
        {
            Vector3 column = top + side * (width * offset) - Vector3.up * .5f;
            piers.Box(new Vector3(column.x, (column.y + foot) * .5f, column.z),
                Quaternion.LookRotation(side), new Vector3(thickness, column.y - foot, thickness * 1.25f));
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
                Pier(piers, bottom, side, DeckWidth * .84f, 4, i == 6 ? -6f : -3f);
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

        readonly GameObject part;
        readonly MeshFilter filter;
        readonly List<Vector3> vertices = new();
        public Mesh Mesh { get; private set; }

        public Pieces(GameObject root, string name, Material material, bool collisionOnly = false)
        {
            part = TransportPrefabAuthor.CreateChild(root.transform, name);
            if (!collisionOnly)
            {
                filter = part.AddComponent<MeshFilter>();
                part.AddComponent<MeshRenderer>().sharedMaterial = material;
            }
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

        public void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
        }

        // Each landing outline is a low convex shoreline proxy.
        public void Platform(Vector3[] outline, int waterFacingEdges = 0, Pieces topSurface = null)
        {
            Vector3 center = Vector3.zero;
            foreach (Vector3 point in outline) center += point;
            center /= outline.Length;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector3 a = outline[i], b = outline[(i + 1) % outline.Length];
                if (Vector3.Cross(a - center, b - center).y < 0) (a, b) = (b, a);
                Triangle(center, a, b);
                topSurface?.Triangle(center, a, b);
                float foot = i < waterFacingEdges ? -6f : -3f;
                Quad(b, a, new Vector3(a.x, foot, a.z), new Vector3(b.x, foot, b.z));
            }
        }

        public void ShoreTop(IReadOnlyList<Vector3> outline)
        {
            // Ear clipping keeps the cap inside the traced inlets and recess.
            var rim = new List<Vector3>(outline);
            while (rim.Count > 3)
            {
                int ear = 0;
                while (ear < rim.Count && !IsEar(rim, ear)) ear++;
                if (ear == rim.Count)
                    throw new InvalidOperationException("The south-shore outline could not be triangulated.");
                Triangle(rim[(ear + rim.Count - 1) % rim.Count], rim[ear], rim[(ear + 1) % rim.Count]);
                rim.RemoveAt(ear);
            }
            Triangle(rim[0], rim[1], rim[2]);
        }

        static bool IsEar(List<Vector3> rim, int index)
        {
            int previous = (index + rim.Count - 1) % rim.Count;
            int next = (index + 1) % rim.Count;
            Vector3 a = rim[previous], b = rim[index], c = rim[next];
            if (PlanCross(a, b, c) <= .001f) return false;
            for (int i = 0; i < rim.Count; i++)
            {
                if (i == previous || i == index || i == next) continue;
                Vector3 point = rim[i];
                if (PlanCross(a, b, point) >= -.001f && PlanCross(b, c, point) >= -.001f &&
                    PlanCross(c, a, point) >= -.001f)
                    return false;
            }
            return true;
        }

        static float PlanCross(Vector3 a, Vector3 b, Vector3 point) =>
            (b.z - a.z) * (point.x - a.x) - (b.x - a.x) * (point.z - a.z);

        public void ShoreWalls(IReadOnlyList<Vector3> coastline)
        {
            for (int i = 1; i < coastline.Count; i++)
            {
                Vector3 a = coastline[i - 1], b = coastline[i];
                Quad(b, a, new Vector3(a.x, -6, a.z), new Vector3(b.x, -6, b.z));
            }
        }

        public void SaveMesh(string path, string assetObjectName = null)
        {
            string meshName = assetObjectName ?? part.name;
            var existing = Array.Find(AssetDatabase.LoadAllAssetsAtPath(path),
                asset => asset is Mesh && asset.name == meshName) as Mesh;
            var mesh = existing ? existing : new Mesh { name = meshName };
            mesh.Clear();
            mesh.SetVertices(vertices);
            var indices = new int[vertices.Count];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            if (existing) EditorUtility.SetDirty(mesh);
            else if (AssetDatabase.LoadMainAssetAtPath(path)) AssetDatabase.AddObjectToAsset(mesh, path);
            else AssetDatabase.CreateAsset(mesh, path);
            UseMesh(mesh);
        }

        public void UseMesh(Mesh mesh)
        {
            Mesh = mesh;
            if (filter) filter.sharedMesh = mesh;
        }

        public void AddMeshCollider() => part.AddComponent<MeshCollider>().sharedMesh = Mesh;
    }
}
