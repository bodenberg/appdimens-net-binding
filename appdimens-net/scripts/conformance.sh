#!/usr/bin/env bash
# Checks AppDimens.Net against the shared cases of the AppDimens family (every platform answers the same ones).
# Usage:
#   ./scripts/conformance.sh                       # fetches the pinned kit from github.com/bodenberg/appdimens
#   ./scripts/conformance.sh --show 10             # options of the kit's run.py: --show N, --suite NAME
#   APPDIMENS_HUB=../../appdimens ./scripts/conformance.sh   # uses a local copy of the hub
set -euo pipefail

# Commit of the hub whose conformance/ folder is used. Move it when the shared standard changes.
KIT_COMMIT=aff33467878f0e4a354b107ffd5ae811401b0c05

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/artifacts/conformance"
if [[ -n "${APPDIMENS_HUB:-}" ]]; then
  HUB="$(cd "$APPDIMENS_HUB" && pwd)"
else
  HUB="$OUT/hub"
  [[ -d "$HUB/.git" ]] || git init -q "$HUB"
  if [[ "$(git -C "$HUB" rev-parse -q --verify HEAD || true)" != "$KIT_COMMIT" ]]; then
    git -C "$HUB" fetch -q --depth 1 https://github.com/bodenberg/appdimens "$KIT_COMMIT"
    git -C "$HUB" checkout -q --detach FETCH_HEAD
  fi
fi

cd "$ROOT"
dotnet build tests/conformance -c Release -o "$OUT/bin" -nologo -v q
python3 "$HUB/conformance/run.py" "$@" -- dotnet "$OUT/bin/AppDimens.Net.Conformance.dll"
