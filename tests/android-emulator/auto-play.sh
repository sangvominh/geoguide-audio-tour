#!/usr/bin/env bash
# Checks the main promise of GeoGuide on an Android emulator: walk near a place and the phone reads it aloud by itself,
# in Vietnamese. The emulator starts without a Vietnamese voice, like many phones, so that is checked first.
# Then checks that the QR code of a place does the same, from a link and through the camera.
# Expects: a running emulator, PostgreSQL on localhost, the server published to server/ and the APK in apk/.
set -euo pipefail

APP=com.geoguide.mobile
SERVER=http://localhost:5005
mkdir -p result

export ConnectionStrings__DefaultConnection="Host=localhost;Database=geoguide;Username=postgres;Password=1234"
export CmsBootstrap__Admin__Password=Test_Password123
export PGPASSWORD=1234

start_server() {
  (cd server && exec dotnet GeoGuide.Cms.dll --urls http://0.0.0.0:5005) >> result/server.log 2>&1 &
  SERVER_PID=$!
  curl -sf --retry 30 --retry-delay 1 --retry-all-errors -o /dev/null "$SERVER/health"
}

screen_text() {
  adb shell uiautomator dump /sdcard/screen.xml > /dev/null 2>&1 || true
  adb shell cat /sdcard/screen.xml 2> /dev/null || true
}

screenshot() { adb exec-out screencap -p > "result/$1.png"; }

fail() {
  echo "FAILED: $1"
  screenshot failed || true
  echo "On screen:"
  screen_text | grep -oP 'text="\K[^"]+' || true
  echo "App and speech log:"
  adb logcat -d | grep -iE 'DOTNET|AndroidRuntime: (FATAL|java|at |Process)|TextToSpeech|geoguide' | grep -v AccessibilityNodeInfoDumper | tail -40 || true
  adb shell dumpsys location | grep -iE 'last location|geoguide' | head -20 || true
  exit 1
}

# Repeats a command for about a minute until it succeeds.
wait_for() {
  local description=$1
  shift
  local end=$((SECONDS + 75))
  until "$@"; do
    [ $SECONDS -lt $end ] || fail "$description"
    sleep 1
  done
  echo "OK: $description"
}

shows() { screen_text | grep -qF "$1"; }

# Stands at a place: sends its position again and again, as a real GPS does.
stand_at() {
  [ -z "${GPS_PID:-}" ] || kill "$GPS_PID" 2> /dev/null || true
  while true; do adb emu geo fix "$1" "$2" > /dev/null 2>&1; sleep 1; done &
  GPS_PID=$!
}

# Taps the element with this text or description (a regular expression).
tap() {
  local bounds
  bounds=$(screen_text | grep -oP "(text|content-desc)=\"$1\"[^>]*bounds=\"\K[^\"]+" | head -1)
  [ -n "$bounds" ] || return 1
  read -r x1 y1 x2 y2 <<< "$(tr -c '0-9\n' ' ' <<< "$bounds")"
  adb shell input tap $(((x1 + x2) / 2)) $(((y1 + y2) / 2))
}

# Scrolls down until the text is on screen.
scroll_to() {
  for _ in $(seq 15); do
    ! shows "$1" || return 0
    adb shell input swipe 500 1700 500 700 400
    sleep 1
  done
  return 1
}

read_with_vietnamese_voice() { adb logcat -d | grep -q "GeoGuide reads vi with .*voice vi"; }

# heard <place> [gps|qr]
heard() {
  [ "$(psql -h localhost -U postgres -d geoguide -Atc \
    "select count(*) from playback_logs l join pois p on p.id = l.poi_id where p.name = '$1' and l.trigger_type = '${2:-gps}'")" -ge 1 ]
}

place() { jq -r ".[$1] | \"\(.name)|\(.longitude)|\(.latitude)\"" result/pois.json; }

cleanup() {
  kill "${GPS_PID:-}" "${SERVER_PID:-}" 2> /dev/null || true
  adb logcat -d > result/logcat.txt 2>&1 || true
}
trap cleanup EXIT

start_server
curl -sf "$SERVER/api/v1/pois" > result/pois.json
IFS='|' read -r FIRST FIRST_LNG FIRST_LAT <<< "$(place 0)"
IFS='|' read -r SECOND SECOND_LNG SECOND_LAT <<< "$(place 1)"

# A slow emulator may say that its own home screen "isn't responding", on top of the app.
adb shell settings put global hide_error_dialogs 1
# The home screen may have stopped responding before that, so close a message that is already there.
adb shell am force-stop com.google.android.apps.nexuslauncher
if shows "isn't responding" || shows "isn&apos;t responding"; then tap "Wait" || true; fi
adb install -g apk/*-Signed.apk
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the first screen asks for a language" shows "English"
screenshot 1-language
wait_for "Vietnamese was chosen" tap "Tiếng Việt"
wait_for "the map opened" shows "Tự đọc khi đến gần"

# No Vietnamese voice yet: the app says so and does not pretend to read.
NO_VOICE="Điện thoại chưa có giọng đọc tiếng Việt."
wait_for "the app says that the voice is missing" shows "$NO_VOICE Chạm để tải giọng."
stand_at "$FIRST_LNG" "$FIRST_LAT"
wait_for "the phone is at '$FIRST'" shows "Gần nhất: $FIRST"
sleep 15
! shows "Đang đọc" || fail "the app claims to read without a voice"
screenshot 2-no-voice

wait_for "the visitor taps the message" tap "$NO_VOICE Chạm để tải giọng."
wait_for "the app explains the download" tap "Tải giọng"
wait_for "the phone's voice list opened" shows "Google TTS voice data"
scroll_to "Vietnamese (Vietnam)" || fail "Vietnamese is in the voice list"
screenshot 3-voice-list
wait_for "Vietnamese was chosen in the list" tap "Vietnamese \(Vietnam\)"
wait_for "the voice is being downloaded" tap "Download voice pack"

# With the voice, the place the visitor is standing at starts without leaving it first.
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "'$FIRST' started by itself" shows "Đang đọc"
wait_for "a Vietnamese voice reads it" read_with_vietnamese_voice
screenshot 4-playing
wait_for "the server counted the listen" heard "$FIRST"

# Without the server, the app must still open, show the saved places and read the next one.
kill "$SERVER_PID"
adb shell am force-stop $APP
stand_at "$SECOND_LNG" "$SECOND_LAT"
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "'$SECOND' started by itself without the server" shows "Đang đọc"
screenshot 5-offline
wait_for "the narration finished" bash -c "! adb shell uiautomator dump /dev/tty | grep -qF 'Đang đọc'"
heard "$SECOND" && fail "the listen reached a stopped server"

# Back online, the saved listen is sent.
start_server
adb shell am force-stop $APP
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the listen made offline reached the server" heard "$SECOND"
screenshot 6-online-again

# The web page behind a QR code opens the app with this link, here while the app is closed.
IFS='|' read -r THIRD _ <<< "$(place 2)"
adb shell am force-stop $APP
adb shell am start -W -a android.intent.action.VIEW -d "geoguide://p/$(jq -r '.[2].id' result/pois.json)" > /dev/null
wait_for "the link of '$THIRD' was read aloud" heard "$THIRD" qr
screenshot 7-link

# The emulator shows a room with the poster from .github/workflows/android.yml on the wall.
POSTER=$(jq -r --arg id "$POSTER_PLACE_ID" '.[] | select(.id == $id) | .name' result/pois.json)
wait_for "the scanner opened" tap "Quét QR"
wait_for "the scanner asks for a code" shows "Đưa mã QR"
adb emu automation play "$ANDROID_HOME/emulator/resources/macros/Walk_to_image_room"
(for second in 05 10 15 20; do sleep 5; screenshot "8-scanner-$second"; done) &
wait_for "the scanned code of '$POSTER' was read aloud" heard "$POSTER" qr
screenshot 9-scanned
echo "All checks passed."
