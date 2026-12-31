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

# Walks along the streets to a stop of the first tour at 5 m a second, faster than people do.
walk_to() {
  local points
  points=$(awk -v stop="$1" '$1 == stop { print $3 "," $2 }' tests/GeoGuide.Tests/centre-tour-walk.txt)
  kill "$GPS_PID" 2> /dev/null || true
  while read -r position; do
    xcrun simctl location booted set "$position" > /dev/null 2>&1
    sleep 1
  done <<< "$points"
}

# How often a place was read by itself.
listens() { grep "$(jq -r ".[$1].id" "$POIS")" result/listens.jsonl | grep -c '"gps"' || true; }

# The app reports a listen after it has read the whole script. $3 says how many there must be, one by default.
wait_until_heard() {
  local id name end=$((SECONDS + 150))
  id=$(jq -r ".[$1].id" "$POIS")
  name=$(jq -r ".[$1].name" "$POIS")
  until [ "$(listens "$1")" -eq "${3:-1}" ]; do
    [ $SECONDS -lt $end ] || { uptime; fail "'$name' was read $(listens "$1") times instead of ${3:-1} ($2)"; }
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
  local end=$((SECONDS + 240))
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

start_server() {
  python3 tests/ios-simulator/server.py >> result/server.log 2>&1 &
  SERVER_PID=$!
}
start_server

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
# The app goes on with the tour of the centre, as if the visitor had started it.
TOURS=src/GeoGuide.Mobile/Resources/Raw/tour-fallback.json
COUNT=$(jq '.[0].poiIds | length' "$TOURS")
stop_index() { jq --slurpfile tours "$TOURS" "map(.id) | index(\$tours[0][0].poiIds[$1 - 1])" "$POIS"; }
stop_name() { jq -r ".[$(stop_index "$1")].name" "$POIS"; }
BEFORE=()
for ((stop = 1; stop <= COUNT; stop++)); do BEFORE[stop]=$(listens "$(stop_index $stop)"); done
xcrun simctl spawn booted defaults write $APP tour_id "$(jq -r '.[0].id' "$TOURS")"
xcrun simctl launch --stdout="$PWD/result/tour.log" --stderr="$PWD/result/tour.log" booted $APP
sleep 15
screenshot 5-installed-again
wait_for_stamps 5 "installed again"
wait_until_said "Điểm tiếp theo là $(stop_name 1)"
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
is_locked() { [[ "$(xcrun simctl spawn booted notifyutil -g com.apple.springboard.lockstate)" == *" 1" ]]; }
is_locked || fail "the phone is not locked"

# The visitor walks the whole tour without touching the phone. The server cannot be reached at two stops in the middle.
for ((stop = 1; stop <= COUNT; stop++)); do
  [ $stop -ne 4 ] || { kill "$SERVER_PID"; echo "The server is gone"; }
  [ $stop -ne 6 ] || { start_server; echo "The server is back"; }
  # One part of the way is walked, to hear the turns; the rest would take too long here.
  if [ $stop -eq 3 ]; then
    walk_to 3
    wait_until_said "Rẽ phải vào đường Pasteur"
    wait_until_said "Rẽ trái vào đường Lê Thánh Tôn"
  fi
  stand_at "$(stop_index $stop)"
  if [ $stop -lt "$COUNT" ]; then
    wait_until_said "Điểm tiếp theo là $(stop_name $((stop + 1)))"
  else
    wait_until_said "Bạn đã đi hết tour."
  fi
done
is_locked || fail "the phone was unlocked on the way"
for ((stop = 1; stop <= COUNT; stop++)); do
  wait_until_heard "$(stop_index $stop)" "phone locked, stop $stop" $((BEFORE[stop] + 1))
done
wait_for_stamps 9 "all places"
echo "All checks passed."
