# Regenerates CountryData.g.cs from Unicode CLDR 49 JSON and libphonenumber calling codes.
# Not part of the product build. Requires network access and the .NET 10 SDK.
param(
    [string] $OutputPath
)

$ErrorActionPreference = 'Stop'
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..')
if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $repoRoot 'Source\Krypton Components\Utilities\Krypton.Toolkit.Utilities\Components\Krypton Country Chooser\Data\CountryData.g.cs'
}

$dest = Join-Path $env:TEMP 'krypton-country-src'
New-Item -ItemType Directory -Force -Path $dest | Out-Null

$files = [ordered]@{
    'codeMappings.json' = 'https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-core/supplemental/codeMappings.json'
    'territoryContainment.json' = 'https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-core/supplemental/territoryContainment.json'
    'currencyData.json' = 'https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-core/supplemental/currencyData.json'
    'territories.json' = 'https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-localenames-full/main/en/territories.json'
    'currencies.json' = 'https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-numbers-full/main/en/currencies.json'
    'CountryCodeToRegionCodeMap.java' = 'https://raw.githubusercontent.com/google/libphonenumber/master/java/libphonenumber/src/com/google/i18n/phonenumbers/CountryCodeToRegionCodeMap.java'
    'libphone-LICENSE' = 'https://raw.githubusercontent.com/google/libphonenumber/master/LICENSE'
    'ne_10m_admin_0_countries.geojson' = 'https://raw.githubusercontent.com/nvkelso/natural-earth-vector/v5.1.2/geojson/ne_10m_admin_0_countries.geojson'
    'ne_10m_populated_places.geojson' = 'https://raw.githubusercontent.com/nvkelso/natural-earth-vector/v5.1.2/geojson/ne_10m_populated_places.geojson'
}

foreach ($name in $files.Keys) {
    $out = Join-Path $dest $name
    & curl.exe -fsSL --retry 3 -o $out $files[$name]
    if ($LASTEXITCODE -ne 0) {
        throw "Download failed for $name"
    }
}

$project = Join-Path $PSScriptRoot 'GenerateCountryData\GenerateCountryData.csproj'
dotnet run --project $project -c Release -- $dest $OutputPath
if ($LASTEXITCODE -ne 0) {
    throw "Country data generation failed."
}

Copy-Item -LiteralPath (Join-Path $dest 'libphone-LICENSE') -Destination (Join-Path (Split-Path $OutputPath -Parent) 'License.libphonenumber.txt') -Force
Write-Host "Wrote $OutputPath"
