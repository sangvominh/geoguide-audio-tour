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

# Starting it has hung for an hour on one of GitHub's Macs, so each try gets 10 minutes, then the simulator's service starts afresh.
limit() { perl -e 'alarm shift; exec @ARGV' "$@"; }
boot() {
  local try
  for try in 1 2 3; do
    ! limit 600 xcrun simctl bootstatus "$1" -b > /dev/null || return 0
    echo "The virtual iPhone did not start in time (try $try)"
    limit 60 xcrun simctl shutdown "$1" || true
    killall -9 com.apple.CoreSimulator.CoreSimulatorService || true
    sleep 10
  done
  return 1
}

boot "$1"
# The shell inside the virtual iPhone loses DYLD_ROOT_PATH, and launchctl does not start without it.
# shellcheck disable=SC2016,SC2086
xcrun simctl spawn "$1" /bin/sh -c '
  export DYLD_ROOT_PATH="$SIMULATOR_ROOT"
  for service in "$@"; do launchctl disable "system/com.apple.$service" || echo "Not turned off: $service"; done
' sh $SERVICES

# They stay off from the next start on.
limit 120 xcrun simctl shutdown "$1" || echo "Shutting down took too long"
boot "$1"
echo "Background services turned off: $(xcrun simctl spawn "$1" launchctl print-disabled system | grep -cE '=> (disabled|true)' || true)"
