#!/usr/bin/env bash
# Checks the main promise of GeoGuide on a virtual iPhone: walk near a place and the phone reads it aloud by itself,
# with the app on screen, with another app in front and with the phone locked. Expects the simulator build in app/. Runs on a Mac.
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

# A virtual iPhone that just started, or just opened an app, keeps the Mac so busy that speech does not get its turn.
# Usually that takes a few minutes, on some of GitHub's Macs 20: $2 says how many seconds to wait at most.
wait_until_calm() {
  local end=$((SECONDS + ${2:-300})) idle
  while idle=$(top -l 2 -n 0 -s 3 | awk '/^CPU usage/ { idle = int($7) } END { print idle }')
    [ "$idle" -lt 40 ] && [ $SECONDS -lt $end ]; do sleep 2; done
  echo "Processor $idle% idle after ${SECONDS}s ($1)"
  ps -Aro %cpu,comm | sed -n 1,6p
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

# Stamps earned while standing at the place, read from the app's own database.
stamps() {
  local database
  database=$(find "$(xcrun simctl get_app_container booted $APP data)" -name geoguide.db3 | head -1)
  sqlite3 "$database" "select count(*) from SavedStamp where OnSite = 1"
}

wait_for_stamps() {
  local end=$((SECONDS + 30))
  until [ "$(stamps)" = "$1" ]; do
    [ $SECONDS -lt $end ] || fail "$(stamps) stamps instead of $1 ($2)"
    sleep 1
  done
  echo "OK: $1 stamps ($2)"
}

# Between two stops of a tour the app says the way.
wait_until_said() {
  local end=$((SECONDS + 150))
  until grep -F "GeoGuide said: $1" result/tour.log; do
    [ $SECONDS -lt $end ] || { cat result/tour.log; fail "the app did not say '$1'"; }
    sleep 1
  done
}

cleanup() {
  kill "${GPS_PID:-}" "${SERVER_PID:-}" 2> /dev/null || true
  xcrun simctl spawn booted log show --last 10m --predicate 'process == "GeoGuide.Mobile" OR ((process CONTAINS "runningboard" OR process CONTAINS[c] "speech" OR process CONTAINS[c] "tts") AND eventMessage CONTAINS[c] "speech")' > result/system.log 2>&1 || true
}
trap cleanup EXIT

python3 tests/ios-simulator/server.py > result/server.log 2>&1 &
SERVER_PID=$!

DEVICE=$(xcrun simctl list devices available -j | jq -r '[.devices | to_entries | sort_by(.key)[] | select(.key | contains("iOS")) | .value[] | select(.name | startswith("iPhone"))][-1].udid')
bash tests/ios-simulator/boot-quiet.sh "$DEVICE"
xcrun simctl list devices booted
wait_until_calm "phone started" 1200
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
sleep 1
screenshot 2-stamp
wait_for_stamps 1 "first place"

xcrun simctl launch booted com.apple.Preferences
sleep 5
wait_until_calm "other app opened"
screenshot 3-other-app-in-front
for place in 1 2 4 6; do
  stand_at $place
  wait_until_heard $place "another app in front"
done

xcrun simctl launch booted $APP
sleep 5
screenshot 4-back-in-app
wait_for_stamps 5 "another app in front"

# An update must keep the stamps.
xcrun simctl terminate booted $APP
xcrun simctl install booted app/*.app
# The app goes on with this tour, as if the visitor had started it. The tour is in server.py.
xcrun simctl spawn booted defaults write $APP tour_id 11111111-1111-1111-1111-111111111111
xcrun simctl launch --stdout="$PWD/result/tour.log" --stderr="$PWD/result/tour.log" booted $APP
sleep 15
screenshot 5-installed-again
wait_for_stamps 5 "installed again"
wait_until_said "Điểm tiếp theo là $(jq -r '.[8].name' "$POIS")"
xcrun simctl launch booted com.apple.Preferences
sleep 5

# simctl has no command to lock the phone, but the Simulator window does it with Cmd+L.
open -a Simulator --args -CurrentDeviceUDID "$DEVICE"
sleep 15
wait_until_calm "window opened"
osascript -e 'tell application "Simulator" to activate' -e 'delay 2' \
  -e 'tell application "System Events" to keystroke "l" using command down'
sleep 5
screenshot 6-locked
LOCKED=$(xcrun simctl spawn booted notifyutil -g com.apple.springboard.lockstate)
echo "$LOCKED"
[[ "$LOCKED" == *" 1" ]] || fail "the phone is not locked"
stand_at 8
wait_until_heard 8 "phone locked"
wait_until_said "Điểm tiếp theo là $(jq -r '.[10].name' "$POIS")"
stand_at 10
wait_until_heard 10 "phone locked"
wait_until_said "Bạn đã đi hết tour."
wait_for_stamps 7 "all places"
echo "All checks passed."
