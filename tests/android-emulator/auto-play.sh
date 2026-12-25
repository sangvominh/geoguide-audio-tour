#!/usr/bin/env bash
# Checks the main promise of GeoGuide on an Android emulator: walk near a place and the phone reads it aloud by itself.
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
  adb logcat -d | grep -iE 'DOTNET|AndroidRuntime: (FATAL|java|at |Process)|TextToSpeech|geoguide' | tail -40 || true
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

tap() {
  local bounds
  bounds=$(screen_text | grep -oP "text=\"$1\"[^>]*bounds=\"\K[^\"]+" | head -1)
  [ -n "$bounds" ] || return 1
  read -r x1 y1 x2 y2 <<< "$(tr -c '0-9\n' ' ' <<< "$bounds")"
  adb shell input tap $(((x1 + x2) / 2)) $(((y1 + y2) / 2))
}

heard() {
  [ "$(psql -h localhost -U postgres -d geoguide -Atc \
    "select count(*) from playback_logs l join pois p on p.id = l.poi_id where p.name = '$1' and l.trigger_type = 'gps'")" -ge 1 ]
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

adb install -g apk/*-Signed.apk
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the first screen asks for a language" shows "English"
screenshot 1-language
wait_for "English was chosen" tap "English"
wait_for "the map opened" shows "Play when I am near"

stand_at "$FIRST_LNG" "$FIRST_LAT"
wait_for "'$FIRST' started by itself" shows "Now playing"
screenshot 2-playing
wait_for "the server counted the listen" heard "$FIRST"

# Without the server, the app must still open, show the saved places and read the next one.
kill "$SERVER_PID"
adb shell am force-stop $APP
stand_at "$SECOND_LNG" "$SECOND_LAT"
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "'$SECOND' started by itself without the server" shows "Now playing"
screenshot 3-offline
wait_for "the narration finished" bash -c "! adb shell uiautomator dump /dev/tty | grep -qF 'Now playing'"
heard "$SECOND" && fail "the listen reached a stopped server"

# Back online, the saved listen is sent.
start_server
adb shell am force-stop $APP
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the listen made offline reached the server" heard "$SECOND"
screenshot 4-online-again

# The rest of the interface, in Vietnamese.
open_app() { adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null; }
hides() { ! shows "$1"; }

wait_for "the language menu opened" tap "EN"
wait_for "Vietnamese was chosen" tap "Tiếng Việt"
wait_for "the interface is in Vietnamese" shows "Tự đọc khi đến gần"
screenshot 5-vietnamese
wait_for "a place was chosen in the list" tap "$SECOND"
wait_for "its page opened" shows "Quay lại"
screenshot 6-place
adb shell input keyevent KEYCODE_BACK
wait_for "the map is back" shows "Tự đọc khi đến gần"

NO_INTERNET="Không có mạng."
adb shell cmd connectivity airplane-mode enable
wait_for "the app says that there is no internet" shows "$NO_INTERNET"
screenshot 7-no-internet
adb shell cmd connectivity airplane-mode disable
wait_for "the message went away with internet" hides "$NO_INTERNET"

GPS_OFF="Vị trí trên điện thoại đang tắt."
adb shell settings put secure location_mode 0
wait_for "the app says that location is off" shows "$GPS_OFF"
screenshot 8-location-off
adb shell settings put secure location_mode 3
wait_for "the message went away with location" hides "$GPS_OFF"

# Taking the permission away closes the app.
adb shell pm revoke $APP android.permission.ACCESS_FINE_LOCATION
adb shell pm revoke $APP android.permission.ACCESS_COARSE_LOCATION
open_app
wait_for "the app asks for location access" shows "App chưa được phép dùng vị trí"
screenshot 9-no-permission
echo "All checks passed."
