#!/usr/bin/env bash
# Replaces the AARs embedded in one Android binding with another version from Maven Central: Jars/*.aar, the
# reference metadata in Maven/ and <AppDimensAarVersion> in the binding project. Nothing in the repository changes
# unless every file was downloaded and matches its published SHA-1.
#
# Usage: scripts/sync-aar-from-maven.sh <sdps|ssps|dynamic> [version]
#   Without a version it repeats the current one.
#   MAVEN_REPO=... reads another repository: a mirror when Maven Central answers 429
#   (https://maven-central.storage-download.googleapis.com/maven2) or a local one (file:///path/to/repository).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
FAMILY="${1:-}"
case "$FAMILY" in
  sdps) NAME=Sdps ;;
  ssps) NAME=Ssps ;;
  dynamic) NAME=Dynamic ;;
  *) echo "Usage: $0 <sdps|ssps|dynamic> [version]" >&2; exit 2 ;;
esac

PROJECT_DIR="$ROOT/appdimens-$FAMILY-net-binding/AppDimens.$NAME.Binding"
PROJECT="$PROJECT_DIR/AppDimens.$NAME.Binding.csproj"
CURRENT="$(sed -n 's:.*<AppDimensAarVersion>\(.*\)</AppDimensAarVersion>.*:\1:p' "$PROJECT")"
[[ -n "$CURRENT" ]] || { echo "No <AppDimensAarVersion> in $PROJECT" >&2; exit 1; }
VERSION="${2:-$CURRENT}"
[[ "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+[A-Za-z0-9.-]*$ ]] || { echo "Not a version: $VERSION" >&2; exit 2; }
BASE_URL="${MAVEN_REPO:-https://repo1.maven.org/maven2}/io/github/bodenberg"

MAIN="appdimens-$FAMILY"
MODULES=("$MAIN")
if [[ "$FAMILY" == dynamic ]]; then
  for m in logarithmic fluid fill diagonal power density fit resize units perimeter interpolated percent auto; do
    MODULES+=("$MAIN-$m")
  done
  # The custom module was first published after 3.2.0.
  if [[ "$VERSION" != 3.2.0 && "$(printf '%s\n' 3.2.0 "$VERSION" | sort -V | tail -1)" == "$VERSION" ]]; then
    MODULES+=("$MAIN-custom")
  fi
fi

WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT
mkdir "$WORK/Jars" "$WORK/Maven"

fetch() { curl -fsSL --retry 8 --retry-delay 5 --retry-all-errors "$1" -o "$2"; }
# download <artifact> <file suffix> <folder>
download() {
  local file="$1-$VERSION$2" sum
  fetch "$BASE_URL/$1/$VERSION/$file" "$WORK/$3/$file"
  # A local repository made by publishToMavenLocal has no checksums; a remote one always has.
  if [[ "$BASE_URL" != file://* ]]; then
    fetch "$BASE_URL/$1/$VERSION/$file.sha1" "$WORK/sha1"
    sum="$(cut -c1-40 "$WORK/sha1")"
    echo "$sum  $WORK/$3/$file" | sha1sum --check --quiet
  fi
}

echo "Reading ${#MODULES[@]} artifact(s) of $MAIN $VERSION from $BASE_URL"
for m in "${MODULES[@]}"; do
  download "$m" .aar Jars
  download "$m" .pom Maven
  download "$m" .module Maven
done
# A local repository may come from a build without the javadoc jar; it is only reference material.
download "$MAIN" -javadoc.jar Maven || [[ "$BASE_URL" == file://* ]]

mkdir -p "$PROJECT_DIR/Jars" "$PROJECT_DIR/Maven"
find "$PROJECT_DIR/Jars" -maxdepth 1 -name "$MAIN-*.aar" -delete
find "$PROJECT_DIR/Maven" -maxdepth 1 -name "$MAIN-*" -delete
cp "$WORK"/Jars/* "$PROJECT_DIR/Jars/"
cp "$WORK"/Maven/* "$PROJECT_DIR/Maven/"
sed -i "s:<AppDimensAarVersion>.*</AppDimensAarVersion>:<AppDimensAarVersion>$VERSION</AppDimensAarVersion>:" "$PROJECT"

echo "$MAIN: $CURRENT -> $VERSION"
ls -1 "$PROJECT_DIR/Jars"
