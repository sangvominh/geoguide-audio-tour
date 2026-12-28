#!/usr/bin/env bash
# Uses the app on the virtual iPhone as a visitor does: compares the old and the recent photo of a place, without a server.
# Taps need Xcode, which simctl has not. Run after auto-play.sh, which installs the app and answers its first questions.
set -euo pipefail

DEVICE=$(xcrun simctl list devices booted -j | jq -r '[.devices[][]][0].udid')

# auto-play.sh leaves the phone locked.
xcrun simctl shutdown "$DEVICE"
xcrun simctl bootstatus "$DEVICE" -b
START=$(date '+%Y-%m-%d %H:%M:%S')

(cd tests/ios-simulator/taps && xcodegen generate)
if ! TEST_RUNNER_SCREENSHOTS="$PWD/result" xcodebuild test \
  -project tests/ios-simulator/taps/Taps.xcodeproj -scheme Taps \
  -destination "id=$DEVICE" -derivedDataPath taps-build > result/taps.log 2>&1; then
  xcrun simctl spawn "$DEVICE" log show --start "$START" --predicate 'process == "GeoGuide.Mobile" OR (process == "SpringBoard" AND eventMessage CONTAINS "geoguide")' > result/taps-system.log 2>&1 || true
  grep -E '^OK: |error:|Not seen|failed' result/taps.log || true
  tail -80 result/taps.log
  exit 1
fi
grep '^OK: ' result/taps.log
echo "All checks passed."
