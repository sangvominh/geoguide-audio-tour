#!/usr/bin/env python3
"""Downloads the streets around every place of the app from OpenStreetMap (ODbL) to the file given as argument."""
import json
import sys
import time
import urllib.parse
import urllib.request

PLACES = "src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json"
METERS = 900

places = json.load(open(PLACES, encoding="utf-8"))
around = "".join(f'way[highway](around:{METERS},{p["latitude"]},{p["longitude"]});' for p in places)
query = f"[out:json][timeout:180];({around});out body;>;out skel qt;"

for server in ["https://overpass-api.de/api/interpreter", "https://overpass.kumi.systems/api/interpreter"] * 3:
    try:
        request = urllib.request.Request(
            server, urllib.parse.urlencode({"data": query}).encode(), {"User-Agent": "street-data-build"})
        body = urllib.request.urlopen(request, timeout=240).read()
        elements = json.loads(body)["elements"]
        if elements:
            open(sys.argv[1], "wb").write(body)
            print(len(elements), "elements from", server)
            break
    except (OSError, ValueError) as error:
        print(server, error)
    time.sleep(30)
else:
    sys.exit("No server answered")
