#!/usr/bin/env bash
# Finds out whether a black screen after a quick restart comes from GeoGuide or from the virtual iPhone.
# First Xcode restarts the apps, as in the test that failed, then simctl does it without Xcode.
# Expects the simulator build in app/ and xcodegen. Runs on a Mac.
set -euo pipefail

APP=com.geoguide.mobile
mkdir -p result
swiftc -O -o read-screens tests/iphone-restart/read-screens.swift

DEVICE=$(xcrun simctl list devices available -j | jq -r '[.devices | to_entries | sort_by(.key)[] | select(.key | contains("iOS")) | .value[] | select(.name | startswith("iPhone"))][-1].udid')
(cd tests/iphone-restart && xcodegen generate)

xcode() {
  xcodebuild "$1" \
    -project tests/iphone-restart/Restart.xcodeproj -scheme Restart \
    -destination "id=$DEVICE" -derivedDataPath restart-build 2>&1 | tee "result/$1.log" | grep --line-buffered -E '^(OK|RESTART)|error:|\*\* '
}

# Prints what is really drawn. A black screen has only the clock; then also what the system said about the app.
look() {
  local line
  xcrun simctl io booted screenshot "result/$1.png" > /dev/null 2>&1 || { echo "SCREEN $1 no picture"; return 0; }
  line=$(./read-screens "result/$1.png")
  echo "$line"
  if [[ "$line" =~ texts=[01]: ]]; then
    echo "BLACK $1"
    # In the background: reading the log takes long, and the next picture must not come late.
    (xcrun simctl spawn booted log show --last 90s --info > "result/$1.log" 2>&1 || true) < /dev/null &
  fi
}

xcode build-for-testing

xcrun simctl bootstatus "$DEVICE" -b > /dev/null
xcrun simctl install booted app/*.app
xcrun simctl spawn booted defaults write $APP language vi
xcrun simctl privacy booted grant location $APP
# A phone that just started keeps the Mac busy for minutes.
for _ in $(seq 40); do
  [ "$(sysctl -n vm.loadavg | awk '{print int($2)}')" -lt 8 ] && break
  sleep 15
done
uptime
xcrun simctl launch booted $APP
sleep 30
xcrun simctl terminate booted $APP

{ xcode test-without-building || true; } | while IFS= read -r line; do
  echo "$line"
  if [[ "$line" == RESTART\ *window=* ]]; then
    name=${line#RESTART }
    look "${name%% *}" < /dev/null
  fi
done

echo "Without Xcode"
xcrun simctl location booted set 10.7725,106.6980
END=$((SECONDS + 1500))
for round in $(seq 25); do
  for id in $APP com.apple.Preferences $APP com.apple.Maps; do
    [ $SECONDS -lt $END ] || break 2
    xcrun simctl launch booted $id > /dev/null || true
    sleep 6
    xcrun simctl terminate booted $id || true
    xcrun simctl launch booted $id > /dev/null || echo "Not started: $id"
    sleep 12
    look "simctl-${id##*.}-$round-$SECONDS"
  done
done

wait
for log in result/*-*.log; do
  [[ "$log" == *-testing.log || "$log" == *-building.log || ! -f "$log" ]] && continue
  echo "LOG $log"
  grep -iE 'geoguide|com.apple.Preferences|com.apple.Maps' "$log" | grep -iE 'scene|foreground|visib|launch|terminat|watchdog|snapshot|error|fault' | cut -c1-260 | tail -80 || true
done
