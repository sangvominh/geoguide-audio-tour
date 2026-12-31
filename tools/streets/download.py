#!/usr/bin/env python3
"""Downloads the streets around every place of the app from OpenStreetMap (ODbL) to the file given as argument."""
import json
import sys
import time
import urllib.parse
import urllib.request

PLACES = "src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json"
METERS = 900
SERVERS = ["https://overpass-api.de/api/interpreter", "https://overpass.kumi.systems/api/interpreter"]

places = json.load(open(PLACES, encoding="utf-8"))


def download(some):
    """The servers are often busy, and answer a question about a few places sooner than one about all."""
    around = "".join(f'way[highway](around:{METERS},{p["latitude"]},{p["longitude"]});' for p in some)
    query = f"[out:json][timeout:60];({around});out body;>;out skel qt;"
    for attempt in range(8):
        server = SERVERS[attempt % len(SERVERS)]
        try:
            request = urllib.request.Request(
                server, urllib.parse.urlencode({"data": query}).encode(), {"User-Agent": "street-data-build"})
            answer = json.loads(urllib.request.urlopen(request, timeout=90).read())
            if answer["elements"]:
                print(len(answer["elements"]), "elements from", server, flush=True)
                return answer["elements"]
        except (OSError, ValueError) as error:
            print(server, error, flush=True)
        time.sleep(15 * (attempt + 1))
    sys.exit("No server answered")


elements = {}
for first in range(0, len(places), 4):
    for element in download(places[first:first + 4]):
        elements[element["type"], element["id"]] = element

json.dump({"elements": list(elements.values())}, open(sys.argv[1], "w", encoding="utf-8"), ensure_ascii=False)
print(len(elements), "elements")
