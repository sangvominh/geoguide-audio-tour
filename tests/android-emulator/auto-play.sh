#!/usr/bin/env bash
# Checks the main promise of GeoGuide on an Android emulator: walk near a place and the phone reads it aloud by itself,
# in Vietnamese. The emulator starts without a Vietnamese voice, like many phones, so that is checked first.
# Then it follows a tour from the first stop to the last, and one made for a visitor with 45 minutes.
# It also checks that the QR code of a place starts its introduction, from a link and through the camera.
# Expects: a running emulator, PostgreSQL on localhost, the server published to server/ the APK in apk/
# and the APK for phones, a newer version of the same app, in update/.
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
  # Ends by itself when the virtual phone is gone.
  timeout 30 adb logcat -d | grep -iE 'DOTNET|AndroidRuntime: (FATAL|java|at |Process)|TextToSpeech|geoguide' | grep -v AccessibilityNodeInfoDumper | tail -40 || true
  timeout 30 adb shell dumpsys location | grep -iE 'last location|geoguide' | head -20 || true
  exit 1
}

# Repeats a command for about a minute, or for WAIT seconds, until it succeeds.
wait_for() {
  local description=$1
  shift
  local end=$((SECONDS + ${WAIT:-75}))
  until "$@"; do
    [ $SECONDS -lt $end ] || fail "$description"
    sleep 1
  done
  echo "OK: $description"
}

shows() { screen_text | grep -qF "$1"; }
does_not_show() { local text; text=$(screen_text) && [ -n "$text" ] && ! grep -qF "$1" <<< "$text"; }
map_without_stamp() { screen_text | grep -F "Tự đọc khi đến gần" | grep -vqF "Bạn vừa nhận con dấu"; }

# Stands at a place: sends its position again and again, as a real GPS does.
stand_at() {
  [ -z "${GPS_PID:-}" ] || kill "$GPS_PID" 2> /dev/null || true
  while true; do adb emu geo fix "$1" "$2" > /dev/null 2>&1; sleep 1; done &
  GPS_PID=$!
}

# Walks along the streets to a stop of the first tour at 5 m a second, faster than people do, and then stands still.
# walk_to <stop> [<points to leave out at the start>]
walk_to() {
  kill "$GPS_PID" 2> /dev/null || true
  while read -r lng lat; do
    adb emu geo fix "$lng" "$lat" > /dev/null 2>&1
    sleep 1
  done < <(awk -v stop="$1" -v skip="${2:-0}" '$1 == stop && ++n > skip { last = $2 " " $3; print last }
    END { while (1) print last }' tests/GeoGuide.Tests/centre-tour-walk.txt) &
  GPS_PID=$!
}

# Finds the element with this text or description (a regular expression).
find_on_screen() {
  local bounds
  bounds=$(screen_text | grep -oP "(text|content-desc)=\"$1\"[^>]*bounds=\"\K[^\"]+" | head -1)
  [ -n "$bounds" ] || return 1
  read -r x1 y1 x2 y2 <<< "$(tr -c '0-9\n' ' ' <<< "$bounds")"
}

tap() {
  find_on_screen "$1" || return 1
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

# How often a place was read by itself.
listens() {
  psql -h localhost -U postgres -d geoguide -Atc \
    "select count(*) from playback_logs where poi_id = '$1' and trigger_type = 'gps'"
}

# What the app said between two stops of a tour.
said() { adb logcat -d | grep -qF "GeoGuide said: $1"; }

asleep() { adb shell dumpsys power | grep -q "mWakefulness=Asleep"; }

auto_play_runs() { adb shell dumpsys activity services $APP | grep -q "isForeground=true"; }

place() { jq -r ".[$1] | \"\(.name)|\(.longitude)|\(.latitude)\"" result/pois.json; }

has_stamps() { shows "Sổ hành trình: $1\""; }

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
# The setting stops new messages; one that came up while the emulator started must be closed.
adb shell settings put global hide_error_dialogs 1
adb logcat -G 16M
adb install -g apk/*-Signed.apk
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
first_screen() {
  ! shows "isn't responding" || tap "Wait" || true
  shows "English"
}
wait_for "the first screen asks for a language" first_screen
screenshot 1-language
wait_for "Vietnamese was chosen" tap "Tiếng Việt"
wait_for "the first story is there at once" shows "Chuyện đầu tiên của bạn"
wait_for "without a voice, the visitor can read it" shows "Bạn đọc chuyện bằng chữ nhé"
wait_for "the voice can be downloaded right there" shows "Tải giọng"
screenshot 1-first-story
# Android builds the screen again soon after the installation; a touch in that moment is lost, so people touch again.
goes_on() { shows "Tới nơi, app tự kể" || { tap "Tiếp tục"; sleep 2; shows "Tới nơi, app tự kể"; }; }
wait_for "the visitor goes on and the app explains how to walk with it" goes_on
screenshot 1-walk
wait_for "the visitor starts" tap "Bắt đầu đi"
wait_for "the map opened" shows "Tự đọc khi đến gần"

# No Vietnamese voice yet: the app says so and does not pretend to read.
NO_VOICE="Điện thoại chưa có giọng đọc tiếng Việt."
wait_for "the app says that the voice is missing" shows "$NO_VOICE"
stand_at "$FIRST_LNG" "$FIRST_LAT"
wait_for "the phone is at '$FIRST'" shows "Gần nhất: $FIRST"
sleep 15
! shows "Đang đọc" || fail "the app claims to read without a voice"
screenshot 2-no-voice

wait_for "the visitor taps the button next to it" tap "Tải giọng"
wait_for "the app explains what to do" shows "Khi có mạng"
wait_for "the visitor goes on" tap "Tải giọng"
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
sleep 1
screenshot 4-stamp

# Hearing a place to the end earned its stamp, which is in the journal.
wait_for "the first stamp was counted" has_stamps 1
wait_for "the journal was opened" tap "Sổ hành trình: 1"
wait_for "the journal shows one stamp" shows "1/$(jq length result/pois.json) con dấu"
wait_for "the stamp was earned at the place" shows "Nghe tại nơi"
screenshot 4-journal
adb shell input keyevent KEYCODE_BACK
wait_for "the map is back after the journal" shows "Tự đọc khi đến gần"
wait_for "the new stamp went away by itself" map_without_stamp

# One story started by itself; the visitor asks for the next one, reads along, and the last one follows by itself.
STORIES=$(jq '.[0].stories | length' result/pois.json)
wait_for "the next story is offered" shows "Nghe tiếp • $FIRST • 2/$STORIES"
wait_for "the visitor goes on listening" tap "Nghe"
wait_for "the second story started" shows "Đang đọc • $FIRST • 2/$STORIES"
wait_for "the visitor opens it" tap "Đang đọc • $FIRST • 2/$STORIES"
wait_for "the page shows the second story" shows "Chuyện 2/$STORIES"
sleep 5
screenshot 4-story
wait_for "the third story follows" shows "Chuyện 3/$STORIES"
wait_for "the visitor stops it" tap "Dừng"
wait_for "it can be started again" shows 'text="Nghe"'
screenshot 4-story-stopped
wait_for "the sources of the story are below" scroll_to "Nguồn"
sleep 1
screenshot 4-story-sources
adb shell input keyevent KEYCODE_BACK
wait_for "the map is back after the stories" shows "Tự đọc khi đến gần"

# Without the server, the app must still open, show the saved places and read the next one.
kill "$SERVER_PID"
adb shell am force-stop $APP
stand_at "$SECOND_LNG" "$SECOND_LAT"
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "'$SECOND' started by itself without the server" shows "Đang đọc"
screenshot 5-offline
wait_for "the narration finished" bash -c "! adb shell uiautomator dump /dev/tty | grep -qF 'Đang đọc'"
heard "$SECOND" && fail "the listen reached a stopped server"
wait_for "the first stamp was kept and the second one was earned without the server" has_stamps 2

# Back online, the saved listen is sent.
start_server
adb shell am force-stop $APP
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the listen made offline reached the server" heard "$SECOND"
screenshot 6-online-again

# The web page behind a QR code opens the app with this link, here while the app is closed.
IFS='|' read -r THIRD _ <<< "$(place 2)"
adb shell am force-stop $APP
stand_at 106.6000 10.9000 # away from every place, so only the code can start a narration
adb shell am start -W -a android.intent.action.VIEW -d "geoguide://p/$(jq -r '.[2].id' result/pois.json)" > /dev/null
wait_for "the link of '$THIRD' was read aloud" heard "$THIRD" qr
screenshot 7-qr-link

# The emulator shows a room with the poster from .github/workflows/android.yml on the wall.
POSTER=$(jq -r --arg id "$POSTER_PLACE_ID" '.[] | select(.id == $id) | .name' result/pois.json)
# The button moves when the player opens or closes, so a tap can miss it.
open_scanner() {
  shows "Đưa mã QR" || { tap "Quét QR" && sleep 2 && shows "Đưa mã QR"; }
}
wait_for "the scanner opened and asks for a code" open_scanner
adb emu automation play "$ANDROID_HOME/emulator/resources/macros/Walk_to_image_room"
(for second in 05 10 15 20; do sleep 5; screenshot "8-scanner-$second"; done) &
wait_for "the scanned code of '$POSTER' was read aloud" heard "$POSTER" qr
screenshot 9-qr-scanned

# A tour leads from stop to stop, and goes on where it was after the app was closed.
curl -sf "$SERVER/api/v1/tours" > result/tours.json
COUNT=$(jq '.[0].poiIds | length' result/tours.json)
stop_id() { jq -r ".[0].poiIds[$1 - 1]" result/tours.json; }

stop_position() { jq -r ".[] | select(.id == \"$(stop_id "$1")\") | \"\(.longitude) \(.latitude)\"" result/pois.json; }

stop_name() {
  jq -r --slurpfile pois result/pois.json ".[0].poiIds[$1 - 1] as \$id | \$pois[0][] | select(.id == \$id) | .name" result/tours.json
}

stand_at 106.6000 10.9000
wait_for "the list of tours opened" tap "Tour đi bộ"
wait_for "the first tour is shown" shows "Bắt đầu"
wait_for "the visitor has 45 minutes" tap "45 phút"
wait_for "the app says that this is too far for a tour" shows "Chỗ này quá xa"
screenshot 10-tours
wait_for "the first tour was started" tap "Bắt đầu"
wait_for "the tour asks for stop 1" shows "Điểm tiếp theo 1/$COUNT"
wait_for "the app said the way to stop 1" said "Điểm tiếp theo là $(stop_name 1), ở phía đông nam, cách khoảng"
screenshot 11-tour-started
stand_at $(stop_position 1)
wait_for "stop 1 was read and the tour asks for stop 2" shows "Điểm tiếp theo 2/$COUNT"
screenshot 12-tour-stop-1
times_said() { adb logcat -d | grep -cF "GeoGuide said: $1"; }
wait_for "the app said the way to stop 2" said "Điểm tiếp theo là $(stop_name 2)"
# The button rests for up to 3 seconds after something was said.
said_again() {
  tap "Nghe lại chỉ đường"
  sleep 15
  [ "$(times_said "Điểm tiếp theo là $(stop_name 2)")" -ge 2 ]
}
wait_for "the app said it again when the visitor asked" said_again
screenshot 12-tour-way
adb shell am force-stop $APP
stand_at 106.6000 10.9000
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the tour goes on after the app was closed" shows "Điểm tiếp theo 2/$COUNT"

# The visitor turns the screen off, puts the phone away and walks the rest of the tour without touching it.
# Between two stops in the middle there is no network.
OFFLINE_FROM=$((COUNT / 2 + 1))
OFFLINE_TO=$((OFFLINE_FROM + 1))
adb shell input keyevent KEYCODE_SLEEP
wait_for "the screen is off" asleep
declare -A BEFORE
counted_once() { [ $(($(listens "$(stop_id "$1")") - BEFORE[$1])) -eq 1 ]; }
# A stop next to the one just heard is read right away, without telling the way to it.
sent_beyond() {
  said "Điểm tiếp theo là $(stop_name $(($1 + 1)))" \
    || { [ $(($1 + 2)) -le "$COUNT" ] && said "Điểm tiếp theo là $(stop_name $(($1 + 2)))"; }
}
for ((stop = 2; stop <= COUNT; stop++)); do BEFORE[$stop]=$(listens "$(stop_id $stop)"); done
for ((stop = 2; stop <= COUNT; stop++)); do
  [ $stop -ne $OFFLINE_FROM ] || adb shell cmd connectivity airplane-mode enable
  [ $stop -ne $((OFFLINE_TO + 1)) ] || adb shell cmd connectivity airplane-mode disable
  # The app has just been opened again, and would read stop 1 again if the walk began there.
  walk_to $stop $([ $stop -ne 2 ] || echo 28)
  if [ $stop -lt "$COUNT" ]; then
    WAIT=240 wait_for "stop $stop was read and the app said the way on" sent_beyond $stop
  else
    WAIT=240 wait_for "stop $stop was read and the app said that the tour is finished" said "Bạn đã đi hết tour."
  fi
  asleep || fail "the screen went on by itself"
done
said "Sắp tới " || fail "the app never said that a stop is near"
for turn in "Rẽ phải vào đường Pasteur" "Rẽ trái vào đường Lê Thánh Tôn" "Rẽ phải vào đường Đồng Khởi"; do
  said "$turn" || fail "the app never said '$turn'"
done
! said "Bạn đi lệch đường" || fail "the app lost a visitor who walked along the streets"
adb logcat -d | grep -F "GeoGuide said: " > result/said.txt || true
for ((stop = 2; stop <= COUNT; stop++)); do
  wait_for "the server counted stop $stop once" counted_once $stop
done
adb shell input keyevent KEYCODE_WAKEUP
adb shell wm dismiss-keyguard
wait_for "the tour is finished" shows "Bạn đã đi hết tour."
screenshot 13-tour-finished
wait_for "the tour was ended" tap "Kết thúc"
wait_for "all places are back" shows "Tour đi bộ"

# At home, far from the tour, its stories follow one another without a tap.
FAR_LNG=106.6000
FAR_LAT=10.9000
# Close enough to a flat map to tell which place is nearest.
FAR_NEAREST=$(jq -r --argjson lng $FAR_LNG --argjson lat $FAR_LAT '
  min_by(((.latitude - $lat) | . * .) + (((.longitude - $lng) * 0.982) | . * .)) | .name' result/pois.json)
stand_at $FAR_LNG $FAR_LAT
wait_for "the visitor is far away, nearest to '$FAR_NEAREST'" shows "Gần nhất: $FAR_NEAREST ("
wait_for "the list of tours opened again" tap "Tour đi bộ"
wait_for "the tour was started from afar" tap "Bắt đầu"
wait_for "the visitor listens to the tour from afar" tap "Nghe cả tour từ đây"
wait_for "the first stop is told" shows "Đang đọc • $(stop_name 1)"
screenshot 13-tour-from-afar
WAIT=240 wait_for "the second stop follows by itself" shows "Đang đọc • $(stop_name 2)"
wait_for "the visitor stopped it" tap "Dừng"
wait_for "the tour can be heard from afar again" shows "Nghe cả tour từ đây"
wait_for "the visitor ends the tour" tap "Kết thúc"
wait_for "the app asks before ending" tap "K(ết thúc|ẾT THÚC)"
wait_for "all places are back after listening from afar" shows "Tour đi bộ"

# A tour made from the time the visitor has starts where the visitor stands. The server does not know it.
next_stop() { screen_text | grep -oP "Điểm tiếp theo $1/\d+: \K[^\"]+?(?= \([\d.,]+ k?m\)\"|\")" | head -1; }
finished_or_at() { shows "Bạn đã đi hết tour." || shows "Điểm tiếp theo $1/"; }

stand_at "$FIRST_LNG" "$FIRST_LAT"
wait_for "the visitor is back at '$FIRST'" shows "Gần nhất: $FIRST"
wait_for "the list of tours opened again" tap "Tour đi bộ"
wait_for "the visitor has 45 minutes at '$FIRST'" tap "45 phút"
wait_for "a tour was made" shows "Tour 45 phút của bạn"
screenshot 20-built-tour
wait_for "the tour that was made is started" tap "Bắt đầu"
wait_for "stop 1 was read and the tour asks for stop 2" shows "Điểm tiếp theo 2/"
adb shell am force-stop $APP
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the tour that was made goes on after the app was closed" shows "Điểm tiếp theo 2/"
screenshot 21-built-tour-goes-on
stop=2
until shows "Bạn đã đi hết tour."; do
  NAME=$(next_stop $stop)
  [ -n "$NAME" ] || fail "the tour does not say where stop $stop is"
  stand_at $(jq -r --arg name "$NAME" '.[] | select(.name == $name) | "\(.longitude) \(.latitude)"' result/pois.json)
  stop=$((stop + 1))
  wait_for "'$NAME' was read" finished_or_at $stop
done
wait_for "the tour that was made is ended" tap "Kết thúc"

# How long the voice really reads, to compare with the estimate in TourPlanner.
psql -h localhost -U postgres -d geoguide -c "select p.name, max(l.duration_seconds) as seconds from playback_logs l join pois p on p.id = l.poi_id group by p.name"

# The notification has a button to stop.
stop_from_notification() { tap "Dừng" || { tap "Expand" && false; }; }
auto_play_runs || fail "auto-play does not run in the background"
adb shell cmd statusbar expand-notifications
sleep 2
screenshot 13-notification
wait_for "the visitor stopped it from the notification" stop_from_notification
wait_for "auto-play ended" bash -c "! adb shell dumpsys activity services $APP | grep -q isForeground=true"
adb shell cmd statusbar collapse
wait_for "the app says that auto-play is off" shows "Đang tắt."
wait_for "the app still knows where the visitor is" shows "Gần nhất: "

# The page of a place, and what the app says when something is missing.
hides() { shows "Tự đọc khi đến gần" && ! shows "$1"; }

stand_at "$SECOND_LNG" "$SECOND_LAT"
wait_for "the visitor is back at '$SECOND'" shows "Gần nhất: $SECOND"
screenshot 14-cards
wait_for "the list of all places opened" tap "Xem tất cả"
wait_for "the list can be searched" shows "Tìm địa điểm"
screenshot 14-all-places
wait_for "the search box is ready" tap "Tìm địa điểm"
adb shell input text "nha%stho%sduc"
wait_for "a place is found without typing accents" shows "Nhà thờ Đức Bà"
wait_for "the other places are left out" does_not_show "$SECOND"
screenshot 14-search
adb shell input keyevent KEYCODE_MOVE_END
for _ in $(seq 12); do adb shell input keyevent KEYCODE_DEL; done
wait_for "a place was chosen in the list" tap "$SECOND"
wait_for "its page opened" shows "Quay lại"
screenshot 14-place
adb shell input keyevent KEYCODE_BACK
wait_for "the list is back" shows "Tìm địa điểm"
adb shell input keyevent KEYCODE_BACK
wait_for "the map is back" shows "Tự đọc khi đến gần"

# The old and the recent photo of a place: the line between them can be dragged to both sides.
PHOTOS="Đang hiện ảnh: "
OLD_YEAR="Khoảng 1895"
NEW_YEAR="2011"
shows_only() { find_on_screen "$PHOTOS$1[^\"]*" && ! find_on_screen "$PHOTOS$OLD_YEAR[^\"]*; $NEW_YEAR[^\"]*"; }

# Drags from one place to another on the photos, both in percent of their width.
drag_photos() {
  find_on_screen "$PHOTOS[^\"]*" || fail "the photos are on screen"
  local y=$(((y1 + y2) / 2)) width=$((x2 - x1))
  adb shell input swipe $((x1 + width * $1 / 100)) $y $((x1 + width * $2 / 100)) $y 800
}

# A slow emulator notices the start of a drag late, and then the line stops short. A visitor would drag again.
drag_until_only() {
  drag_photos "$2" "$3"
  sleep 1
  shows_only "$1"
}

CATHEDRAL="Nhà thờ Đức Bà"
stand_at $(jq -r --arg name "$CATHEDRAL" '.[] | select(.name == $name) | "\(.longitude) \(.latitude)"' result/pois.json)
wait_for "the visitor is at '$CATHEDRAL'" shows "Gần nhất: $CATHEDRAL"
wait_for "'$CATHEDRAL' was chosen in the list" tap "$CATHEDRAL"
wait_for "its page opened" shows "Quay lại"
screenshot 20-place
wait_for "its page offers two photos below the story" scroll_to "So ảnh xưa và nay"
# Its edge may be all that is in sight, under the listen button.
adb shell input swipe 500 1500 500 1000 400
sleep 1
screenshot 20-place-with-photos
wait_for "the photos were opened" tap "So ảnh xưa và nay"
wait_for "both photos are shown" find_on_screen "$PHOTOS$OLD_YEAR[^\"]*; $NEW_YEAR[^\"]*"
sleep 4
screenshot 21-photos
wait_for "only the old photo is left" drag_until_only "$OLD_YEAR" 50 95
screenshot 22-old-photo
wait_for "only the recent photo is left" drag_until_only "$NEW_YEAR" 90 5
screenshot 23-recent-photo
adb shell input keyevent KEYCODE_BACK
wait_for "the page of the place is back" shows "So ảnh xưa và nay"
adb shell input keyevent KEYCODE_BACK
wait_for "the map is back after the photos" shows "Tự đọc khi đến gần"

NO_INTERNET="Không có mạng."
adb shell cmd connectivity airplane-mode enable
wait_for "the app says that there is no internet" shows "$NO_INTERNET"
screenshot 15-no-internet
adb shell cmd connectivity airplane-mode disable
wait_for "the message went away with internet" hides "$NO_INTERNET"

GPS_OFF="Vị trí trên điện thoại đang tắt."
adb shell settings put secure location_mode 0
wait_for "the app says that location is off" shows "$GPS_OFF"
screenshot 16-location-off
adb shell settings put secure location_mode 3
wait_for "the message went away with location" hides "$GPS_OFF"

# Taking the permission away closes the app.
adb shell pm revoke $APP android.permission.ACCESS_FINE_LOCATION
adb shell pm revoke $APP android.permission.ACCESS_COARSE_LOCATION
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the app asks for location access" shows "App chưa được phép dùng vị trí"
screenshot 17-no-permission

# The build for phones installs over this one and keeps what was saved. It talks to the real server, so it stays offline.
version() { adb shell dumpsys package $APP | grep -oP 'versionCode=\K[0-9]+' | head -1; }

OLD_VERSION=$(version)
# One stamp for every place that was heard to the end.
STAMPS=$(psql -h localhost -U postgres -d geoguide -Atc "select count(distinct poi_id) from playback_logs")
adb shell cmd connectivity airplane-mode enable
adb install -r update/*-Signed.apk || fail "the new version did not install over the old one"
[ "$(version)" -gt "$OLD_VERSION" ] || fail "the version is still $OLD_VERSION"
echo "OK: version $(version) was installed over version $OLD_VERSION"
adb shell pm grant $APP android.permission.ACCESS_COARSE_LOCATION
adb shell pm grant $APP android.permission.ACCESS_FINE_LOCATION
stand_at 106.6000 10.9000
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "the new version still has the saved places" shows "Gần nhất: "
wait_for "the new version still has the $STAMPS stamps" has_stamps "$STAMPS"
screenshot 18-updated

# A new visitor whose phone has the voice hears the first story right after choosing a language, even without a network.
adb shell pm clear $APP > /dev/null
adb shell monkey -p $APP -c android.intent.category.LAUNCHER 1 > /dev/null
wait_for "a new visitor chooses Vietnamese" tap "Tiếng Việt"
wait_for "the first story started by itself" shows "Đang đọc"
sleep 1
screenshot 19-first-story

# Android builds the screen again when the text size changes. The visitor must not lose the first story.
adb shell settings put system font_scale 1.15
sleep 5
wait_for "the first story is still there after the text size changed" shows "Chuyện đầu tiên của bạn"
wait_for "it is still being read" shows "Đang đọc"
screenshot 19-larger-text
adb shell settings put system font_scale 1.0
sleep 5
wait_for "the visitor goes on while it is read" tap "Tiếp tục"
wait_for "the app asks for the location only now" shows "Cho phép dùng vị trí"
screenshot 20-ask-location
wait_for "the visitor listens at home" tap "Để sau, tôi nghe ở nhà"
wait_for "the story goes on over the map" shows "Đang đọc"
screenshot 21-story-goes-on

# The whole app in English, with larger text.
adb shell settings put system font_scale 1.3
sleep 5
wait_for "the languages are offered" tap "VI"
wait_for "the visitor chose English" tap "English"
wait_for "the places have English names" shows "Ben Thanh Market"
wait_for "the player says the name in English too" shows "Now playing • Ben Thanh Market"
screenshot 22-english-map
wait_for "the list of tours opened" tap "Walking tours"
wait_for "the tours have English names" shows "The heart of Saigon"
screenshot 23-english-tours
adb shell input keyevent KEYCODE_BACK
wait_for "the list of all places opened" tap "See all"
wait_for "the list can be searched in English" shows "Search places"
screenshot 24-english-places
wait_for "a place was chosen in the list" tap "Ben Thanh Market"
wait_for "the name on the street signs is shown too" shows "Chợ Bến Thành"
screenshot 25-english-story
adb shell settings put system font_scale 1.0
echo "All checks passed."
