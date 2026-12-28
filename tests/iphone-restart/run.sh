#!/usr/bin/env bash
# Finds out whether a wrong window size after a quick restart comes from GeoGuide or from the virtual iPhone.
# Expects the simulator build in app/, xcodegen, and the pictures of an earlier failed run in earlier/. Runs on a Mac.
set -euo pipefail

APP=com.geoguide.mobile
mkdir -p result

swift tests/iphone-restart/read-screens.swift earlier/*.png || true

DEVICE=$(xcrun simctl list devices available -j | jq -r '[.devices | to_entries | sort_by(.key)[] | select(.key | contains("iOS")) | .value[] | select(.name | startswith("iPhone"))][-1].udid')
(cd tests/iphone-restart && xcodegen generate)

xcode() {
  TEST_RUNNER_SCREENSHOTS="$PWD/result" xcodebuild "$1" \
    -project tests/iphone-restart/Restart.xcodeproj -scheme Restart \
    -destination "id=$DEVICE" -derivedDataPath restart-build 2>&1 | tee "result/$1.log" | grep --line-buffered -E '^(OK|RESTART)|error:|\*\* '
}
xcode build-for-testing

xcrun simctl bootstatus "$DEVICE" -b
xcrun simctl install booted app/*.app
xcrun simctl spawn booted defaults write $APP language vi
xcrun simctl privacy booted grant location $APP
sleep 60
xcrun simctl launch booted $APP
sleep 30
xcrun simctl terminate booted $APP

xcode test-without-building || true
swift tests/iphone-restart/read-screens.swift result/*.png || true
