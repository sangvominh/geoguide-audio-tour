#!/usr/bin/env bash
# Makes a 45-minute tour on the virtual iPhone and walks it, without a server. Taps need Xcode, which simctl has not.
# Run after auto-play.sh, which starts the phone, installs the app and answers its first questions.
set -euo pipefail

xcrun simctl terminate booted com.geoguide.mobile || true
DEVICE=$(xcrun simctl list devices booted -j | jq -r '[.devices[][]][0].udid')

# auto-play.sh leaves the phone locked. The Home button wakes and opens it; if that fails, a restart does.
locked() { [[ "$(xcrun simctl spawn booted notifyutil -g com.apple.springboard.lockstate)" == *" 1" ]]; }
if locked; then
  osascript -e 'tell application "Simulator" to activate' -e 'delay 2' \
    -e 'tell application "System Events" to keystroke "h" using {command down, shift down}' -e 'delay 2' \
    -e 'tell application "System Events" to keystroke "h" using {command down, shift down}' || true
  sleep 5
  if locked; then
    echo "Restarting the phone to unlock it"
    xcrun simctl shutdown "$DEVICE"
    xcrun simctl bootstatus "$DEVICE" -b
  fi
fi

(cd tests/ios-simulator/taps && xcodegen generate)
TEST_RUNNER_SCREENSHOTS="$PWD/result" xcodebuild test \
  -project tests/ios-simulator/taps/Taps.xcodeproj -scheme Taps \
  -destination "id=$DEVICE" -derivedDataPath taps-build \
  > result/taps.log 2>&1 || { grep -E '^OK: |error:|Not seen|failed' result/taps.log || true; tail -80 result/taps.log; exit 1; }
grep '^OK: ' result/taps.log
echo "All checks passed."
