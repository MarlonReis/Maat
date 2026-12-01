# Build, testes com cobertura de 100% e testes de mutação com 100% de mutantes mortos.
# Falha se qualquer limite não for atingido.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

function Invoke-Step([scriptblock] $Step) {
    & $Step
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Invoke-Step { dotnet tool restore }
Invoke-Step { dotnet build Veritas.sln --configuration Release }

Get-ChildItem tests -Filter *.Tests.csproj -Recurse | ForEach-Object {
    $project = $_.FullName
    Invoke-Step { dotnet test $project --configuration Release --no-build -p:CollectCoverage=true -p:Threshold=100 '-p:ThresholdType=line%2cbranch%2cmethod' -p:CoverletOutputFormat=cobertura }
}

# Com STRYKER_DASHBOARD_API_KEY definida (no CI), o resultado também vai para o dashboard do Stryker.
$strykerArgs = @()
if ($env:STRYKER_DASHBOARD_API_KEY) {
    $version = if ($env:STRYKER_VERSION) { $env:STRYKER_VERSION } else { 'main' }
    $strykerArgs = @('--reporter', 'html', '--reporter', 'json', '--reporter', 'progress', '--reporter', 'dashboard', '--version', $version)
}

Get-ChildItem tests -Filter stryker-config.json -Recurse | ForEach-Object {
    Push-Location $_.DirectoryName
    try { Invoke-Step { dotnet stryker @strykerArgs } } finally { Pop-Location }
}
