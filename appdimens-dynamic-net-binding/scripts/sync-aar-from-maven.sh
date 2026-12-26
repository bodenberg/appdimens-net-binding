#!/usr/bin/env bash
# See ../../scripts/sync-aar-from-maven.sh. Usage: ./scripts/sync-aar-from-maven.sh [version]
exec "$(dirname "${BASH_SOURCE[0]}")/../../scripts/sync-aar-from-maven.sh" dynamic "${1:-${AAR_VERSION:-}}"
