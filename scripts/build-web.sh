#!/usr/bin/env bash
set -euo pipefail

sdk_dir="${TMPDIR:-/tmp}/dsa221-dotnet"
installer="$(mktemp)"
trap 'rm -f "$installer"' EXIT
curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$installer"
bash "$installer" --version 10.0.401 --install-dir "$sdk_dir" --no-path

export DOTNET_CLI_TELEMETRY_OPTOUT=1
"$sdk_dir/dotnet" publish TrafficSimulation.Web/TrafficSimulation.Web.csproj -c Release -o "$PWD/TrafficSimulation.Web/bin/vercel"
