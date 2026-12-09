"""Rebuild the editor review prefab from the projected shoreline register."""
import csv
import hashlib
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Research/Eastern-shoreline.csv"
TARGET = ROOT / "Expo 86 - Unity/Assets/Data/EasternShorelineReview.prefab"
# Round-grid pivot for this review object only, in EPSG:26910 metres.
EAST, NORTH = 492500, 5457800


def file_id(key):
    return int.from_bytes(hashlib.sha256(key.encode()).digest()[:7], "big") + 1


def ref(key):
    return "{fileID: %d}" % file_id(key)


def vector(x, y, z):
    return "{x: %.9g, y: %.9g, z: %.9g}" % (x, y, z)


def object_yaml(key, name, parent, children, position=(0, 0, 0), yaw=0, length=None):
    components = ["transform"] if length is None else ["transform", "mesh", "renderer"]
    ids = "".join("  - component: " + ref(key + kind) + "\n" for kind in components)
    links = "\n" + "".join("  - " + ref(c + "transform") + "\n" for c in children) if children else " []\n"
    scale = (1, 1, 1) if length is None else (1, 0.05, length)
    text = f"""--- !u!1 &{file_id(key)}
GameObject:
  serializedVersion: 6
  m_Component:
{ids}  m_Layer: 0
  m_Name: {name}
  m_TagString: Untagged
  m_IsActive: 1
--- !u!4 &{file_id(key+'transform')}
Transform:
  m_GameObject: {ref(key)}
  serializedVersion: 2
  m_LocalRotation: {{x: 0, y: {math.sin(yaw/2):.12g}, z: 0, w: {math.cos(yaw/2):.12g}}}
  m_LocalPosition: {vector(*position)}
  m_LocalScale: {vector(*scale)}
  m_Children:{links}  m_Father: {ref(parent+'transform') if parent else '{fileID: 0}'}
"""
    if length is not None:
        text += f"""--- !u!33 &{file_id(key+'mesh')}
MeshFilter:
  m_GameObject: {ref(key)}
  m_Mesh: {{fileID: 10202, guid: 0000000000000000e000000000000000, type: 0}}
--- !u!23 &{file_id(key+'renderer')}
MeshRenderer:
  m_GameObject: {ref(key)}
  m_Enabled: 1
  m_Materials:
  - {{fileID: 10303, guid: 0000000000000000f000000000000000, type: 0}}
"""
    return text


def main():
    with SOURCE.open(encoding="utf8", newline="") as stream:
        rows = list(csv.DictReader(stream))
    ids = [row["id"] for row in rows]
    if len(set(ids)) != len(ids):
        raise ValueError("Duplicate feature ID")
    result = ["%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n",
              object_yaml("root", "EasternShorelineReview", None, ids)]
    for row in rows:
        key = row["id"]
        wkt = row["wkt"]
        if row["crs"] != "EPSG:26910" or not (wkt.startswith("LINESTRING (") and wkt.endswith(")")):
            raise ValueError(f"Unsupported geometry for {key}")
        points = [tuple(map(float, pair.split())) for pair in wkt[12:-1].split(",")]
        edges = list(zip(points, points[1:]))
        if not edges:
            raise ValueError(f"Empty trace {key}")
        children = [f"{key}-{i+1}" for i in range(len(edges))]
        result.append(object_yaml(key, key, "root", children))
        for child, ((x1, z1), (x2, z2)) in zip(children, edges):
            dx, dz = x2-x1, z2-z1
            length = math.hypot(dx, dz)
            if not math.isfinite(length) or length == 0:
                raise ValueError(f"Invalid edge {child}")
            midpoint = ((x1+x2)/2-EAST, 0, (z1+z2)/2-NORTH)
            result.append(object_yaml(child, child, key, [], midpoint, math.atan2(dx, dz), length))
    TARGET.write_bytes("".join(result).encode("utf8"))


if __name__ == "__main__":
    main()
