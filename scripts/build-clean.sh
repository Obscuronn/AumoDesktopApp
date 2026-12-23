#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../AumoDesktop"
dotnet build-server shutdown >/dev/null 2>&1 || true
rm -rf obj bin
dotnet restore
dotnet build --no-incremental "$@"