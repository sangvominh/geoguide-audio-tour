#!/usr/bin/env python3
"""Turns the download of download.py into the small street map that the app takes along.

    python3 tools/streets/make.py streets.json

Every line of the map ("edge") runs between two nodes where the visitor can choose a way or where the street changes.
Pavements and crossings along a street are left out: people walk along the street, and the street has the name.
"""
import collections
import json
import math
import sys

PLACES = "src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json"
OUTPUT = "src/GeoGuide.Mobile/Resources/Raw/streets.json"
WALKABLE = {
    "trunk", "trunk_link", "primary", "primary_link", "secondary", "secondary_link", "tertiary", "tertiary_link",
    "unclassified", "residential", "living_street", "service", "pedestrian", "footway", "path", "steps", "track", "busway"}
SMALLEST_PART = 100  # nodes; smaller parts lead nowhere

STREET, ALLEY, ROUNDABOUT = 0, 1, 2


def is_walkable(tags):
    foot, access = tags.get("foot"), tags.get("access")
    if tags["highway"] not in WALKABLE or foot in ("no", "private"):
        return False
    if access in ("no", "private", "customers", "customers;employees") and foot not in ("yes", "designated"):
        return False
    if tags.get("footway") in ("sidewalk", "crossing", "traffic_island") or tags.get("indoor") == "yes":
        return False
    # Under the ground there are only the station halls of the metro and the road tunnel below the river.
    return not (tags.get("tunnel") == "yes" or int(tags.get("layer", "0").split(";")[0]) < 0)


def kind(tags):
    if tags.get("junction") == "roundabout":
        return ROUNDABOUT
    return ALLEY if "name" not in tags and tags["highway"] in ("service", "footway", "path", "steps", "track") else STREET


# House numbers, bus lanes and hints for drivers are not names that a visitor can look for.
NOT_A_STREET = {"số", "nhánh", "lô", "đi", "dẫn", "nội", "ngã", "nhà"}


def name(tags):
    result = tags.get("name", "").strip()
    if result.split(" ")[0].lower() in NOT_A_STREET:
        return ""
    return result.removeprefix("Đường ") if not result.startswith("Đường Sách") else result


elements = json.load(open(sys.argv[1], encoding="utf-8"))["elements"]
position = {e["id"]: (round(e["lat"] * 1e5), round(e["lon"] * 1e5)) for e in elements if e["type"] == "node"}

# One line per pair of neighbouring points.
lines = collections.defaultdict(dict)
for way in elements:
    if way["type"] == "way" and is_walkable(way["tags"]):
        look = (name(way["tags"]), kind(way["tags"]))
        for a, b in zip(way["nodes"], way["nodes"][1:]):
            if position[a] != position[b]:
                lines[a][b] = lines[b][a] = look

# Parts that are not connected to the rest.
seen = set()
for start in list(lines):
    if start in seen:
        continue
    part, todo = {start}, [start]
    while todo:
        for other in lines[todo.pop()]:
            if other not in part:
                part.add(other)
                todo.append(other)
    seen |= part
    if len(part) < SMALLEST_PART:
        for node in part:
            del lines[node]

# Join the lines between two nodes that matter.
matters = {n for n, others in lines.items() if len(others) != 2 or len(set(others.values())) != 1}
names, numbers, nodes, edges, done = [], {}, [], [], set()


def number_of(node):
    if node not in numbers:
        numbers[node] = len(numbers)
        nodes.append(node)
    return numbers[node]


def follow(start, second):
    look, points = lines[start][second], [start, second]
    while points[-1] not in matters and points[-1] != start:
        points.append(next(n for n in lines[points[-1]] if n != points[-2]))
    return look, points


for start in sorted(matters):
    for second in lines[start]:
        if (start, second) in done:
            continue
        look, points = follow(start, second)
        done |= {(start, second), (points[-1], points[-2])}
        if look[0] not in names:
            names.append(look[0])
        shape = []
        for a, b in zip(points, points[1:-1]):
            shape += [position[b][0] - position[a][0], position[b][1] - position[a][1]]
        edges.append([number_of(start), number_of(points[-1]), names.index(look[0]), look[1], *shape])

flat = []
before = (0, 0)
for node in nodes:
    here = position[node]
    flat += [here[0] - before[0], here[1] - before[1]]
    before = here

# download.py skips places it finds here.
around = [[place["latitude"], place["longitude"]] for place in json.load(open(PLACES, encoding="utf-8"))]

compact = {"separators": (",", ":"), "ensure_ascii": False}
with open(OUTPUT, "w", encoding="utf-8") as out:
    out.write('{"source":"© OpenStreetMap contributors, ODbL 1.0, https://www.openstreetmap.org/copyright",\n')
    out.write(f'"around":{json.dumps(around, **compact)},\n')
    out.write(f'"names":{json.dumps(names, **compact)},\n"nodes":{json.dumps(flat, **compact)},\n"edges":[\n')
    out.write(",\n".join(json.dumps(edge, **compact) for edge in edges))
    out.write("\n]}\n")
print(len(nodes), "nodes,", len(edges), "lines,", len(names), "names")
