"""Stands in for the GeoGuide server: serves the sample places and writes down every listen it is told about."""
import json
import pathlib
from http.server import BaseHTTPRequestHandler, HTTPServer

POIS = pathlib.Path("src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json").read_bytes()
# A tour of the places that the test visits with the phone locked, see auto-play.sh.
TOURS = json.dumps([{
    "id": "11111111-1111-1111-1111-111111111111",
    "name": "Tour",
    "poiIds": [json.loads(POIS)[i]["id"] for i in (8, 10)],
}]).encode()
LISTENS = pathlib.Path("result/listens.jsonl")


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        self.reply({"/api/v1/pois": POIS, "/api/v1/tours": TOURS}.get(self.path, b"[]"))

    def do_POST(self):
        if self.headers.get("Transfer-Encoding") == "chunked":
            body = b""
            while size := int(self.rfile.readline(), 16):
                body += self.rfile.read(size)
                self.rfile.readline()
            self.rfile.readline()
        else:
            body = self.rfile.read(int(self.headers["Content-Length"]))
        with LISTENS.open("ab") as file:
            file.write(body + b"\n")
        self.reply(b"{}")

    def reply(self, body):
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)


HTTPServer(("127.0.0.1", 5005), Handler).serve_forever()
