#!/usr/bin/env bash
# Makes a 45-minute tour on the virtual iPhone and walks it, compares the photos of a place and hears stories, without a server.
# Taps need Xcode, which simctl has not.
# Run after auto-play.sh, which starts the phone, installs the app and answers its first questions.
set -euo pipefail

xcrun simctl terminate booted com.geoguide.mobile || true
DEVICE=$(xcrun simctl list devices booted -j | jq -r '[.devices[][]][0].udid')

(cd tests/ios-simulator/taps && xcodegen generate)
TEST_RUNNER_SCREENSHOTS="$PWD/result" xcodebuild test \
  -project tests/ios-simulator/taps/Taps.xcodeproj -scheme Taps \
  -destination "id=$DEVICE" -derivedDataPath taps-build \
  > result/taps.log 2>&1 || { grep -E '^OK: |error:|Not seen|failed' result/taps.log || true; tail -80 result/taps.log; exit 1; }
grep '^OK: ' result/taps.log
echo "All checks passed."
