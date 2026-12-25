#!/usr/bin/env bash
# Checks the main promise of GeoGuide on an Android emulator: walk near a place and the phone reads it aloud by itself.
# Then follows a tour from the first stop to the last.
# Expects: a running emulator, PostgreSQL on localhost, the server published to server/ and the APK in apk/.
set -euo pipefail

APP=com.geoguide.mobile
SERVER=http://localhost:5005
mkdir -p result

export ConnectionStrings__DefaultConnection="Host=localhost;Database=geoguide;Username=postgres;Password=1234"
export CmsBootstrap__Admin__Password=Test_Password123
export PGPASSWORD=1234

start_server() {
  (cd server && exec dotnet GeoGuide.Cms.dll --urls http://0.0.0.0:5005) >> result/server.log 2>&1 &
  SERVER_PID=$!
  curl -sf --retry 30 --retry-delay 1 --retry-all-errors -o /dev/null "$SERVER/health"
}

screen_text() {
  adb shell uiautomator dump /sdcard/screen.xml > /dev/null 2>&1 || true
  adb shell cat /sdcard/screen.xml 2> /dev/null || true
}

screenshot() { adb exec-out screencap -p > "result/$1.png"; }

fail() {
  echo "FAILED: $1"
  screenshot failed || true
  echo "On screen:"
  screen_text | grep -oP 'text="\K[^"]+' || true
  echo "App and speech log:"
  adb logcat -d | grep -iE 'DOTNET|AndroidRuntime: (FATAL|java|at |Process)|TextToSpeech|geoguide' | tail -40 || true
  adb shell dumpsys location | grep -iE 'last location|geoguide' | head -20 || true
  exit 1
}

# Repeats a command for about a minute until it succeeds.
wait_for() {
  local description=$1
  shift
  local end=$((SECONDS + 75))
  until "$@"; do
    [ $SECONDS -lt $end ] || fail "$description"
    sleep 1
  done
  echo "OK: $description"
}

shows() { screen_text | grep -qF "$1"; }

# Stands at a place: sends its position again and again, as a real GPS does.
stand_at() {
  [ -z "${GPS_PID:-}" ] || kill "$GPS_PID" 2> /dev/null || true
  while true; do adb emu geo fix "$1" "$2" > /dev/null 2>&1; sleep 1; done &
  GPS_PID=$!
}

tap() {
  local bounds
  bounds=$(screen_text | grep -oP "text=\"$1\"[^>]*bounds=\"\K[^\"]+" | head -1)
  [ -n "$bounds" ] || return 1
  read -r x1 y1 x2 y2 <<< "$(tr -c '0-9\n' ' ' <<< "$bounds")"
  adb shell input tap $(((x1 + x2) / 2)) $(((y1 + y2) / 2))
}

heard() {
  [ "$(psql -h localhost -U postgres -d geoguide -Atc \
    "select count(*) from playback_logs l join pois p on p.id = l.poi_id where p.name = '$1' and l.trigger_type = 'gps'")" -ge 1 ]
}

place() { jq -r ".[$1] | \"\(.name)|\(.longitude)|\(.latitude)\"" result/pois.json; }

cleanup() {
  kill "${GPS_PID:-}" "${SERVER_PID:-}" 2> /dev/null || true
  adb logcat -d > result/logcat.txt 2>&1 || true
}
trap cleanup EXIT

start_server
curl -sf "$SERVER/api/v1/pois" > result/pois.json
IFS='|' read -r FIRST FIRST_LNG FIRST_LAT <<< "$(place 0)"
IFS='|' read -r SECOND SECOND_LNG SECOND_LAT <<< "$(place 1)"

adb install -g apk/*-Signed.apk
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the first screen asks for a language" shows "English"
screenshot 1-language
wait_for "English was chosen" tap "English"
wait_for "the map opened" shows "Play when I am near"

stand_at "$FIRST_LNG" "$FIRST_LAT"
wait_for "'$FIRST' started by itself" shows "Now playing"
screenshot 2-playing
wait_for "the server counted the listen" heard "$FIRST"

# Without the server, the app must still open, show the saved places and read the next one.
kill "$SERVER_PID"
adb shell am force-stop $APP
stand_at "$SECOND_LNG" "$SECOND_LAT"
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "'$SECOND' started by itself without the server" shows "Now playing"
screenshot 3-offline
wait_for "the narration finished" bash -c "! adb shell uiautomator dump /dev/tty | grep -qF 'Now playing'"
heard "$SECOND" && fail "the listen reached a stopped server"

# Back online, the saved listen is sent.
start_server
adb shell am force-stop $APP
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the listen made offline reached the server" heard "$SECOND"
screenshot 4-online-again

# A tour leads from stop to stop, and goes on where it was after the app was closed.
curl -sf "$SERVER/api/v1/tours" > result/tours.json
COUNT=$(jq '.[0].poiIds | length' result/tours.json)
stand_at_stop() {
  local id
  id=$(jq -r ".[0].poiIds[$1 - 1]" result/tours.json)
  stand_at $(jq -r ".[] | select(.id == \"$id\") | \"\(.longitude) \(.latitude)\"" result/pois.json)
}

stand_at 106.6000 10.9000 # away from every place
wait_for "the list of tours opened" tap "Walking tours"
screenshot 5-tours
wait_for "the first tour was started" tap "Start"
wait_for "the tour asks for stop 1" shows "Next stop 1/$COUNT"
screenshot 6-tour-started
stand_at_stop 1
wait_for "stop 1 was read and the tour asks for stop 2" shows "Next stop 2/$COUNT"
screenshot 7-tour-stop-1
adb shell am force-stop $APP
stand_at 106.6000 10.9000
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the tour goes on after the app was closed" shows "Next stop 2/$COUNT"
for ((stop = 2; stop <= COUNT; stop++)); do
  stand_at_stop $stop
  if [ $stop -lt "$COUNT" ]; then
    wait_for "stop $stop was read" shows "Next stop $((stop + 1))/$COUNT"
  fi
done
wait_for "the tour is finished" shows "You have finished the tour."
screenshot 8-tour-finished
wait_for "the tour was ended" tap "End"
wait_for "all places are back" shows "Walking tours"
echo "All checks passed."
