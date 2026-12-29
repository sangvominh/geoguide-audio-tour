#!/usr/bin/env bash
# Taps through a virtual iPhone as visitors do, without a server: a 45-minute tour, old and recent photos, stories.
# Taps need Xcode, which simctl has not.
# Expects the simulator build in app/ and xcodegen. Runs on a Mac.
set -euo pipefail

APP=com.geoguide.mobile
mkdir -p result

DEVICE=$(xcrun simctl list devices available -j | jq -r '[.devices | to_entries | sort_by(.key)[] | select(.key | contains("iOS")) | .value[] | select(.name | startswith("iPhone"))][-1].udid')

xcode() {
  TEST_RUNNER_SCREENSHOTS="$PWD/result" xcodebuild "$1" \
    -project tests/ios-simulator/taps/Taps.xcodeproj -scheme Taps \
    -destination "id=$DEVICE" -derivedDataPath taps-build 2>&1 | tee "result/$1.log" | grep -E '^OK: |error:|Not seen|\*\* '
}

(cd tests/ios-simulator/taps && xcodegen generate)
xcode build-for-testing

bash tests/ios-simulator/boot-quiet.sh "$DEVICE"
xcrun simctl install booted app/*.app
xcrun simctl spawn booted defaults write $APP language vi
xcrun simctl privacy booted grant location $APP
sleep 60 # a phone that just started is too busy to speak
# Some of GitHub's Macs stay busy with it for much longer.
for _ in $(seq 80); do
  [ "$(sysctl -n vm.loadavg | awk '{print int($2)}')" -lt 10 ] && break
  sleep 15
done
uptime
# Xcode gives up when the very first start of the app takes over 30 seconds, so that one is done here.
xcrun simctl launch booted $APP
sleep 30
xcrun simctl terminate booted $APP

# Takes the pictures that the tests ask for with a file, see screenshot() in VisitorTestCase.swift.
while true; do
  for request in result/*.wanted; do
    [ -e "$request" ] || continue
    xcrun simctl io booted screenshot "${request%.wanted}.png" > /dev/null 2>&1 || echo "No picture: $request"
    rm -f "$request"
  done
  sleep 0.5
done &
PICTURES=$!
trap 'kill $PICTURES' EXIT

START=$(date '+%Y-%m-%d %H:%M:%S')
xcode test-without-building || {
  xcrun simctl spawn booted log show --start "$START" --predicate 'process == "GeoGuide.Mobile" OR (process == "SpringBoard" AND eventMessage CONTAINS "geoguide")' > result/taps-system.log 2>&1 || true
  echo "Texts and buttons on screen when a check failed:"
  grep -E "Test Case .*started|StaticText|Button|TextField|Window|Not seen" result/test-without-building.log | grep -vE "^OK|^ +t = " | cut -c1-200 | tail -250
  echo "What the app wrote:"
  grep "GeoGuide [a-z]" result/taps-system.log | cut -c1-200 | tail -80
  exit 1
}
echo "All checks passed."
