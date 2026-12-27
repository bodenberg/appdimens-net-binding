#!/usr/bin/env bash
# Installs the smoke test app of an Android binding on the running emulator or device, opens it in several screens
# (portrait, landscape, another density, large text) and reads the results that SelfCheck writes to logcat.
# Usage: scripts/run-binding-smoke.sh <sdps|ssps|dynamic> [path/to/app.apk]
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
FAMILY="${1:?Usage: $0 <sdps|ssps|dynamic> [apk]}"
PACKAGE="com.appdimens.$FAMILY.smoke"
APK="${2:-$(find "$ROOT/appdimens-$FAMILY-net-binding" -path '*SmokeTest/bin/Release/net10.0-android*' -name "$PACKAGE-Signed.apk" | head -1)}"
[[ -f "$APK" ]] || { echo "No smoke test APK: build AppDimens.*.SmokeTest first" >&2; exit 1; }
LOG="$(mktemp)"

restore() {
  adb shell settings put system user_rotation 0 || true
  adb shell settings put system font_scale 1.0 || true
  adb shell wm density reset || true
  rm -f "$LOG"
}
trap restore EXIT

adb install -r "$APK"
# Not monkey: it opens the app too, but turns automatic rotation back on when it ends.
ACTIVITY="$(adb shell cmd package resolve-activity --brief "$PACKAGE" | tail -1 | tr -d '\r')"
adb shell settings put system accelerometer_rotation 0

# start <name>: opens the app from zero and waits for its results
start() {
  adb shell am force-stop "$PACKAGE"
  adb logcat -c
  adb shell am start -W -n "$ACTIVITY"
  wait_for_results "$1"
}

wait_for_results() {
  for _ in $(seq 60); do
    adb logcat -d -s SELFCHECK:V AndroidRuntime:E DOTNET:E > "$LOG"
    if grep -q "FATAL EXCEPTION" "$LOG"; then echo "::error::$FAMILY crashed ($1)"; cat "$LOG"; exit 1; fi
    if grep -q "SELFCHECK DONE" "$LOG"; then
      sleep 2
      adb logcat -d -s SELFCHECK:V AndroidRuntime:E DOTNET:E > "$LOG"
      grep -o "SELFCHECK .*" "$LOG" | sed "s/^/[$1] /"
      if grep -q "SELFCHECK FAIL\|FATAL EXCEPTION" "$LOG"; then echo "::error::$FAMILY returned wrong values ($1)"; exit 1; fi
      return
    fi
    sleep 2
  done
  echo "::error::$FAMILY gave no results ($1)"
  adb logcat -d | tail -100
  exit 1
}

adb shell settings put system user_rotation 0
start portrait
# The app stays open and handles this change itself, so it also tests the cache refresh.
adb logcat -c
adb shell settings put system user_rotation 1
wait_for_results landscape
adb shell settings put system user_rotation 0
adb shell wm density 240
sleep 3
start "240 dpi"
adb shell wm density reset
adb shell settings put system font_scale 1.3
sleep 3
start "font scale 1.3"
echo "$FAMILY: every check passed in 4 screens"
