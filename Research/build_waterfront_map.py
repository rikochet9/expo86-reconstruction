"""Bake the pause map from Expo86's serialized Unity meshes (Pillow)."""
import re
import struct
from pathlib import Path
from PIL import Image, ImageDraw, ImageChops

assets = Path(__file__).resolve().parents[1] / "Expo 86 - Unity/Assets"
# Same X/Z bounds as WaterfrontPause. North is up.
west, north, width, height = -1920, 590, 2080, 936
image = Image.new("RGB", (width * 2, height * 2), "#163950")
draw = ImageDraw.Draw(image)


def documents(path):
    return {int(i): s for i, s in re.findall(
        r"(?ms)^--- !u!\d+ &(-?\d+)\n(.*?)(?=^--- |\Z)", path.read_text(encoding="utf8"))}


def field(s, key):
    return re.search(r"(?m)^ *" + key + ": (.+)", s)[1]


def vector(s, key):
    return tuple(map(float, re.findall(r"[xyzw]: ([-.0-9eE+]+)", field(s, key))))


def ref(s, key):
    return int(re.search(r"fileID: (-?\d+)", field(s, key))[1])


# Only descend into extracted environment prefabs. Other authored prefabs
# retain their original map representation (including the Highway 86 roadway).
fairgrounds = {field(path.with_suffix(".prefab.meta").read_text(), "guid"): path
               for path in (assets / "Data/Fairgrounds").rglob("*.prefab")}
highway_guid = field((assets / "Data/Highway86/Highway86.prefab.meta").read_text(), "guid")


def instance_transform(instance, source_transform=None, root_id=None):
    values = {key: dict(zip(axes, vector(source_transform, key) if source_transform else default))
              for key, axes, default in [("m_LocalPosition", "xyz", (0, 0, 0)),
                                         ("m_LocalRotation", "xyzw", (0, 0, 0, 1)),
                                         ("m_LocalScale", "xyz", (1, 1, 1))]}
    for target, key, axis, value in re.findall(
            r"target: \{fileID: (-?\d+),[^\n]+\n\s+propertyPath: "
            r"(m_LocalPosition|m_LocalRotation|m_LocalScale)\.([xyzw])\s+value: ([-.0-9eE+]+)", instance):
        if root_id is None or int(target) == root_id:
            values[key][axis] = float(value)
    return "\n".join(key + ": {" + ", ".join(f"{a}: {v}" for a, v in axes.items()) + "}"
                     for key, axes in values.items())


def collect_geometry(path, filters, highways, ancestors=(), instance=None):
    docs = documents(path)
    transforms = {ref(s, "m_GameObject"): key for key, s in docs.items()
                  if s.startswith("Transform:")}

    def chain(key):
        result = []
        visited = set()
        while key:
            if key in visited:
                raise ValueError(f"Transform hierarchy cycle in {path} at fileID {key}")
            visited.add(key)
            transform = docs[key]
            transform_id = key
            key = ref(transform, "m_Father")
            result.append(instance_transform(instance, transform, transform_id) if instance and not key else transform)
        return tuple(result) + ancestors

    for doc in docs.values():
        if doc.startswith("MeshFilter:"):
            owner = ref(doc, "m_GameObject")
            if owner in transforms and field(docs[owner], "m_IsActive") == "1":
                filters.append((field(docs[owner], "m_Name"), doc, chain(transforms[owner])))
        elif doc.startswith("PrefabInstance:"):
            guid = re.search(r"guid: (\w+)", field(doc, "m_SourcePrefab"))[1]
            if guid in fairgrounds:
                collect_geometry(fairgrounds[guid], filters, highways, chain(ref(doc, "m_TransformParent")), doc)
            elif guid == highway_guid:
                highways.append((instance_transform(doc),) + chain(ref(doc, "m_TransformParent")))


filters, highways = [], []
collect_geometry(assets / "Scenes/Expo86.unity", filters, highways)
meshes = {}
for path in (assets / "Waterfront").glob("*.asset"):
    guid = field(Path(str(path) + ".meta").read_text(), "guid")
    for key, doc in documents(path).items():
        if doc.startswith("Mesh:"):
            meshes[guid, key] = doc


def project(point, chain):
    x, y, z = point
    for transform in chain:
        a, b, c = vector(transform, "m_LocalScale")
        x, y, z = x*a, y*b, z*c
        a, b, c, w = vector(transform, "m_LocalRotation")
        u, v, t = 2*(b*z-c*y), 2*(c*x-a*z), 2*(a*y-b*x)
        dx, dy, dz = vector(transform, "m_LocalPosition")
        x, y, z = x+w*u+b*t-c*v+dx, y+w*v+c*u-a*t+dy, z+w*t+a*v-b*u+dz
    return round(2*(x-west)), round(2*(north-z))


def paint(mesh, transform, color):
    if mesh is None:
        draw.polygon([project((x, 0, z), transform) for x, z in
                      [(-.5,-.5),(.5,-.5),(.5,.5),(-.5,.5)]], color)
        return
    data = bytes.fromhex(field(mesh, "_typelessdata"))
    stride = len(data) // int(field(mesh, "m_VertexCount"))
    points = [project(struct.unpack_from("<fff", data, j), transform)
              for j in range(0, len(data), stride)]
    fmt = "<HHH" if field(mesh, "m_IndexFormat") == "0" else "<III"
    for ids in struct.iter_unpack(fmt, bytes.fromhex(field(mesh, "m_IndexBuffer"))):
        draw.polygon([points[i] for i in ids], color)


layers = [
    ("South basin land|South Purple - inferred land|Western track study ground|South quay - provisional island|Discovery BC - inferred waterfront quay|Carousel quay - inferred waterfront extension|Eastern quay and apron|North basin land|Stadium to Roundhouse|downtown plaza grade", "#669997"),
    ("East Gate northeast to north promenade|East Gate southwest to entrance apron|Purple Zone east perimeter - inferred walk - paving|Carousel quay - waterside apron|West Gate to Roundhouse|Station approach and plaza walk|Yellow perimeter walk|European Plaza - provisional paving|Marine Plaza - provisional paving|South quay circuit|promenade|Forecourt and apron|open perimeter plaza|Land Plaza|Traffic exhibit roadway", "#a2c8b6"),
    ("Kodak Pacific Bowl - inferred arena|Plaza of Nations - glazed canopy|1907 carousel - .*canopy gores|F33 - low roof|Pavilion - inferred envelope|Expo Theatre - .*roof facets|footprint|Roundhouse radial roof|air-supported roof|Dome terrace|ExpoCentreShell", "#f4e1b5"),
    ("Basin monorail|Western monorail|Inland monorail|Monorail beam", "#274c61"),
    ("Cambie Bridge - .*deck|Cambie east ramp|Station platform", "#d3e4e3"),
]
# Keep the route and landmark layers legible through the tint.
coverage = Image.new("L", image.size)
for layer, (pattern, color) in enumerate(layers):
    previous = image.copy()
    for name, s, chain in filters:
        if re.search(pattern, name, re.I):
            key = ref(s, "m_Mesh")
            guid = re.search(r"guid: (\w+)", field(s, "m_Mesh"))[1]
            mesh = meshes.get((guid, key))
            if mesh or key == 10202:
                paint(mesh, chain, color)

    changed = ImageChops.difference(image, previous).convert("L").point(lambda v: 255 if v else 0)
    coverage.paste((255, 120, 45, 0, 0)[layer], mask=changed)

# Draw the existing roadway from its placed prefab transform.
road = documents(assets / "Data/Highway86/Roadway.asset")[4300000]
previous = image.copy()
for chain in highways:
    paint(road, chain, "#d3e4e3")

image.resize((width, height), Image.Resampling.LANCZOS).save(assets / "WaterfrontMap.png")


# Approximate fair limits in Unity X/Z metres. See SOURCES.md, Teleport map.
# Adjacent boundaries share their vertices. The shoreline comes from the scene.
zones = {
    "yellow": [(-1920, 45), (-1860, 67), (-1715, 5), (-1620, -12),
               (-1490, 35), (-1450, 15), (-1455, -55), (-1420, -107),
               (-1400, -180), (-1460, -300), (-1920, -300)],
    "green": [(-1450, 15), (-1330, 117), (-1210, 158), (-1055, 114),
              (-1060, 43), (-1055, -35), (-1125, -265), (-1460, -300),
              (-1400, -180), (-1420, -107), (-1455, -55)],
    "pink": [(-1055, 114), (-845, 116), (-760, 141), (-613, 244),
             (-574, 173), (-561, 140), (-540, 25), (-660, -65), (-1055, -35), (-1060, 43)],
    "blue": [(-613, 244), (-547, 290), (-480, 330), (-417, 420),
             (-303, 437), (-293, 363), (-285, 276), (-480, 105), (-561, 140),
             (-574, 173)],
    "red": [(-303, 437), (-320, 532), (-180, 490), (43, 468), (52, 254),
            (-55, 254), (-285, 276), (-293, 363)],
    "purple": [(-55, 254), (52, 254), (78, 127), (89, -98), (77, -191),
               (-57, -185), (-130, 42)],
}
coverage.paste(0, mask=ImageChops.difference(image, previous).convert("L").point(lambda v: 255 if v else 0))
# One owner per pixel, including shared edges. Clip against actual map features.
owners = Image.new("L", image.size)
pen = ImageDraw.Draw(owners)
for index, polygon in enumerate(zones.values(), 1):
    pen.polygon([(2*(x-west), 2*(north-z)) for x, z in polygon], fill=index)

styles = ["/* Generated by Research/build_waterfront_map.py. */"]
for index, zone in enumerate(zones, 1):
    selected = owners.point(lambda v: 255 if v == index else 0)
    alpha = ImageChops.multiply(selected, coverage).resize((width, height), Image.Resampling.BOX)
    left, top, right, bottom = alpha.getbbox()
    mask = alpha.crop((left, top, right, bottom))
    overlay = Image.new("RGBA", mask.size, "white")
    overlay.putalpha(mask)
    name = f"WaterfrontMap-{zone}.png"
    overlay.save(assets / name)
    styles.append(f'''#area-{zone} {{
    background-image: url("{name}");
    left: {100*left/width:.5f}%;
    top: {100*top/height:.5f}%;
    width: {100*(right-left)/width:.5f}%;
    height: {100*(bottom-top)/height:.5f}%;
}}''')
(assets / "WaterfrontZones.uss").write_text("\n".join(styles) + "\n", encoding="utf8")
