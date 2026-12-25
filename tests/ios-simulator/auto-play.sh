#!/usr/bin/env bash
# Checks the main promise of GeoGuide on a virtual iPhone: walk near a place and the phone reads it aloud by itself,
# with the app on screen and with another app in front. Expects the simulator build in app/. Runs on a Mac.
set -euo pipefail

APP=com.geoguide.mobile
POIS=src/GeoGuide.Mobile/Resources/Raw/poi-fallback.json
mkdir -p result
touch result/listens.jsonl

screenshot() { xcrun simctl io booted screenshot "result/$1.png" > /dev/null 2>&1 || true; }

fail() {
  echo "FAILED: $1"
  screenshot failed
  cat result/app.log result/listens.jsonl || true
  exit 1
}

# Stands at a place: sends its position again and again, as a real GPS does.
stand_at() {
  [ -z "${GPS_PID:-}" ] || kill "$GPS_PID" 2> /dev/null || true
  local position
  position=$(jq -r ".[$1] | \"\(.latitude),\(.longitude)\"" "$POIS")
  while true; do xcrun simctl location booted set "$position" > /dev/null 2>&1; sleep 1; done &
  GPS_PID=$!
}

# The app reports a listen after it has read the whole script.
wait_until_heard() {
  local id name end=$((SECONDS + 150))
  id=$(jq -r ".[$1].id" "$POIS")
  name=$(jq -r ".[$1].name" "$POIS")
  until grep "$id" result/listens.jsonl | grep -q '"gps"'; do
    [ $SECONDS -lt $end ] || { uptime; fail "'$name' was not read ($2)"; }
    sleep 1
  done
  echo "OK: '$name' was read ($2)"
  grep "$id" result/listens.jsonl
}

cleanup() {
  kill "${GPS_PID:-}" "${SERVER_PID:-}" 2> /dev/null || true
  xcrun simctl spawn booted log show --last 10m --predicate 'process == "GeoGuide.Mobile"' > result/system.log 2>&1 || true
}
trap cleanup EXIT

python3 tests/ios-simulator/server.py > result/server.log 2>&1 &
SERVER_PID=$!

DEVICE=$(xcrun simctl list devices available -j | jq -r '[.devices | to_entries[] | select(.key | contains("iOS")) | .value[] | select(.name | startswith("iPhone"))][-1].udid')
xcrun simctl bootstatus "$DEVICE" -b
xcrun simctl list devices booted
xcrun simctl install booted app/*.app

xcrun simctl launch booted $APP
sleep 15
screenshot 1-language
xcrun simctl terminate booted $APP

# simctl cannot tap, so the first screen's two answers are given from outside.
xcrun simctl spawn booted defaults write $APP language vi
xcrun simctl privacy booted grant location $APP

stand_at 0
xcrun simctl launch --stdout="$PWD/result/app.log" --stderr="$PWD/result/app.log" booted $APP
sleep 20
screenshot 2-playing
wait_until_heard 0 "app on screen, Vietnamese"

xcrun simctl launch booted com.apple.Preferences
# Opening another app keeps a slow test machine busy for a while; speech would not get its turn.
sleep 30
uptime
screenshot 3-other-app-in-front
stand_at 1
wait_until_heard 1 "another app in front"
stand_at 2
wait_until_heard 2 "another app in front, again"

xcrun simctl launch booted $APP
sleep 5
screenshot 4-back-in-app
echo "All checks passed."
