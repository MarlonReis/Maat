#!/usr/bin/env bash
# Build, testes com cobertura de 100% e testes de mutação com 100% de mutantes mortos.
# Falha se qualquer limite não for atingido.
set -euo pipefail
cd "$(dirname "$0")"

dotnet tool restore
dotnet build Veritas.sln --configuration Release

for project in tests/*/*.Tests.csproj; do
  dotnet test "$project" --configuration Release --no-build \
    -p:CollectCoverage=true -p:Threshold=100 -p:ThresholdType=line%2cbranch%2cmethod \
    -p:CoverletOutputFormat=cobertura
done

# Com STRYKER_DASHBOARD_API_KEY definida (no CI), o resultado também é publicado no dashboard do Stryker,
# que alimenta o badge de mutação do README.
stryker_args=()
if [ -n "${STRYKER_DASHBOARD_API_KEY:-}" ]; then
  stryker_args=(--reporter html --reporter json --reporter progress --reporter dashboard --version "${STRYKER_VERSION:-main}")
fi

for project_dir in tests/*/; do
  if [ -f "${project_dir}stryker-config.json" ]; then
    (cd "$project_dir" && dotnet stryker ${stryker_args[@]+"${stryker_args[@]}"})
  fi
done
