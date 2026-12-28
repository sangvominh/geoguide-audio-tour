#!/usr/bin/env bash
# Finds out whether a black screen after a quick restart comes from GeoGuide or from the virtual iPhone.
# Xcode restarts the apps, as in the test that failed, and the home screen does it, as a person would.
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
    -destination "id=$DEVICE" -derivedDataPath restart-build 2>&1 | tee "result/$1.log" | grep --line-buffered -E '^(OK|RESTART|LOOK|BAD)|error:|\*\* '
}

# Prints what is really drawn. A black screen has only the clock; then also what the system said about the app.
look() {
  local line
  xcrun simctl io booted screenshot "result/$1.png" > /dev/null 2>&1 || { echo "SCREEN $1 no picture"; return 0; }
  line=$(./read-screens "result/$1.png")
  echo "$line"
  if [ "$2" = BAD ] || [[ "$line" =~ texts=[01]: ]]; then
    echo "BLACK $1"
    # In the background: reading the log takes long, and the next picture must not come late.
    (xcrun simctl spawn booted log show --last 4m --info > "result/$1.log" 2>&1 || true) < /dev/null &
  fi
}

xcode build-for-testing

xcrun simctl bootstatus "$DEVICE" -b > /dev/null
xcrun simctl install booted app/*.app
for plain in restart-build/Build/Products/*-iphonesimulator/Plain*.app; do xcrun simctl install booted "$plain"; done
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
  if [ "$line" = "OK: the tour started" ]; then
    # The black screen came only while the Mac was very busy, so keep it busy.
    for _ in $(seq 10); do yes > /dev/null & done
  fi
  if [[ "$line" == LOOK\ * ]]; then
    read -r _ kind name <<< "$line"
    look "$name" "$kind" < /dev/null
  fi
done

killall yes || true
wait
for log in result/*-*.log; do
  [[ "$log" == *-testing.log || "$log" == *-building.log || ! -f "$log" ]] && continue
  echo "LOG $log"
  # The start of the app that went wrong, as the home screen (SpringBoard) and the app saw it.
  grep -E 'com\.geoguide\.mobile|com\.plain\.|GeoGuide\.Mobile:|Plain(Old|Scene):' "$log" \
    | grep -E 'FrontBoard:(Scene|ProcessScene|Process|Watchdog|ProcessWorkspace)|UIKit:(AppLifecycle|Application|SceneDeactivation)|SpringBoard:(Common|AppSwitcher)' \
    | cut -c12-330 | head -260 || true
done
