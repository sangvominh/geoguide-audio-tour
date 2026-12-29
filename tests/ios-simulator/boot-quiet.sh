#!/usr/bin/env bash
# Starts the virtual iPhone $1 without Apple's background work that GeoGuide does not use.
# A new virtual iPhone scans photos, fills the search index, updates widgets and so on, and on GitHub's Macs that took
# the whole processor for up to 30 minutes, so that the voice did not start in time.
# The voice, location, network and home screen services stay on.
set -euo pipefail

SERVICES="
  mediaanalysisd mediaanalysisd.service photoanalysisd photosface
  searchd spotlightknowledged spotlightknowledged.updater suggestd parsecd proactiveeventtrackerd
  intelligenceplatformd knowledgeconstructiond mlhostd mlruntimed siriactionsd
  chronod liveactivitiesd newsd weatherd tipsd gamed
  apsd appstored itunesstored amsengagementd passd financed
  cloudd homed healthd fitcore fitnesscoachingd fitnessintelligenced
  calaccessd remindd ScreenTimeAgent UsageTrackingAgent triald geoanalyticsd
"

xcrun simctl bootstatus "$1" -b > /dev/null
# The shell inside the virtual iPhone loses DYLD_ROOT_PATH, and launchctl does not start without it.
# shellcheck disable=SC2016,SC2086
xcrun simctl spawn "$1" /bin/sh -c '
  export DYLD_ROOT_PATH="$SIMULATOR_ROOT"
  for service in "$@"; do launchctl disable "system/com.apple.$service" || echo "Not turned off: $service"; done
' sh $SERVICES

# They stay off from the next start on.
xcrun simctl shutdown "$1"
xcrun simctl bootstatus "$1" -b > /dev/null
echo "Background services turned off: $(xcrun simctl spawn "$1" launchctl print-disabled system | grep -cE '=> (disabled|true)' || true)"
