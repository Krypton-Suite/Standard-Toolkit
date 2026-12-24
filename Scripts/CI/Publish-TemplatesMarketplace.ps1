# Submits a channel-specific Krypton templates VSIX to the Visual Studio Marketplace.
# Authentication uses Visual Studio Marketplace Trusted Publishing (GitHub Actions OIDC).
# The publishing job must have id-token: write and be authorized by the publisher's
# Trusted Publishing policy for this repository, workflow, and GitHub environment.
# VSMARKETPLACE_PRIVATE=false makes the listing public. Any other value keeps it private.

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string] $VsixPath,

    [Parameter(Mandatory = $true)]
    [string] $RepoRoot,

    [Parameter(Mandatory = $true)]
    [ValidateSet('alpha', 'canary', 'rc', 'stable', 'lts')]
    [string] $Channel,

    [Parameter(Mandatory = $false)]
    [ValidatePattern('^[1-9][0-9]{2,}
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $VsixPath -PathType Leaf)) {
    throw "VSIX was not found: $VsixPath"
}

if ([string]::IsNullOrWhiteSpace($RepoRoot) -or -not (Test-Path -LiteralPath $RepoRoot -PathType Container)) {
    throw "Repository root was not found: $RepoRoot"
}

# GitHub Actions exposes these variables to jobs granted id-token: write.
# Fail explicitly rather than silently falling back to a PAT or cached credentials.
if ([string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_URL) -or
    [string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_TOKEN)) {
    throw "GitHub Actions OIDC credentials are unavailable. Ensure this publishing job has 'id-token: write' permission and runs in GitHub Actions."
}

$manifestPath = Join-Path $RepoRoot 'Templates\Marketplace\publishManifest.json'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    throw "Missing Marketplace publish manifest: $manifestPath"
}

try {
    $manifestObject = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
}
catch {
    throw "Could not parse Marketplace publish manifest '$manifestPath': $($_.Exception.Message)"
}

if ([string]::IsNullOrWhiteSpace([string]$manifestObject.publisher)) {
    throw "Marketplace publish manifest must specify the publisher identifier."
}

if ($manifestObject.publisher -ne 'KryptonSuite') {
    throw "Marketplace manifest publisher '$($manifestObject.publisher)' does not match the KryptonSuite Trusted Publishing publisher."
}

$identityInternalName = switch ($Channel) {
    'alpha'  { 'Krypton.Suite.StandardToolkit.Templates.Alpha' }
    'canary' { 'Krypton.Suite.StandardToolkit.Templates.Canary' }
    'rc'     { 'Krypton.Suite.StandardToolkit.Templates.RC' }
    'stable' { 'Krypton.Suite.StandardToolkit.Templates' }
    'lts' {
        if ([string]::IsNullOrWhiteSpace($LtsVersion) -or $LtsVersion -notmatch '^[1-9][0-9]{2,}

$manifestObject.identity.internalName = $identityInternalName
$manifestObject.private = ($env:VSMARKETPLACE_PRIVATE -ne 'false')

# Keep the channel-specific manifest beside overview.md so relative asset paths resolve.
$channelManifestPath = Join-Path (Split-Path -Parent $manifestPath) ("publishManifest.$Channel" + $(if ($Channel -eq 'lts') { "-v$LtsVersion" } else { '' }) + ".json")
$manifestJson = $manifestObject | ConvertTo-Json -Depth 20
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllText($channelManifestPath, $manifestJson, $utf8NoBom)

$publisherScript = Join-Path $RepoRoot 'Scripts\CI\Get-VsixPublisher.ps1'
if (-not (Test-Path -LiteralPath $publisherScript -PathType Leaf)) {
    throw "VsixPublisher locator script was not found: $publisherScript"
}

$publisher = (& $publisherScript | Select-Object -Last 1)
if ([string]::IsNullOrWhiteSpace([string]$publisher) -or
    -not (Test-Path -LiteralPath ([string]$publisher) -PathType Leaf)) {
    throw "Get-VsixPublisher.ps1 did not return an existing VsixPublisher.exe path."
}

Write-Host "Using VsixPublisher: $publisher"
Write-Host "Marketplace publisher: $($manifestObject.publisher)"
Write-Host "Marketplace channel: $Channel"
if ($Channel -eq 'lts') { Write-Host "Marketplace LTS toolkit version: V$LtsVersion" }
Write-Host "Marketplace internal name: $identityInternalName"
Write-Host "Marketplace listing private: $($manifestObject.private)"
Write-Host "Authentication: GitHub Actions OIDC (no PAT)"
Write-Host "Publishing VSIX: $VsixPath"

try {
    & $publisher publish -payload $VsixPath -publishManifest $channelManifestPath -oidc
    $exitCode = $LASTEXITCODE
    if ($exitCode -ne 0) {
        throw "VsixPublisher exited with code $exitCode while publishing through Marketplace Trusted Publishing."
    }
    Write-Host "Visual Studio Marketplace publication completed successfully for '$Channel'."
}
finally {
    if (Test-Path -LiteralPath $channelManifestPath) {
        Remove-Item -LiteralPath $channelManifestPath -Force
    }
}
)]
    [string] $LtsVersion
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $VsixPath -PathType Leaf)) {
    throw "VSIX was not found: $VsixPath"
}

if ([string]::IsNullOrWhiteSpace($RepoRoot) -or -not (Test-Path -LiteralPath $RepoRoot -PathType Container)) {
    throw "Repository root was not found: $RepoRoot"
}

# GitHub Actions exposes these variables to jobs granted id-token: write.
# Fail explicitly rather than silently falling back to a PAT or cached credentials.
if ([string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_URL) -or
    [string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_TOKEN)) {
    throw "GitHub Actions OIDC credentials are unavailable. Ensure this publishing job has 'id-token: write' permission and runs in GitHub Actions."
}

$manifestPath = Join-Path $RepoRoot 'Templates\Marketplace\publishManifest.json'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    throw "Missing Marketplace publish manifest: $manifestPath"
}

try {
    $manifestObject = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
}
catch {
    throw "Could not parse Marketplace publish manifest '$manifestPath': $($_.Exception.Message)"
}

if ([string]::IsNullOrWhiteSpace([string]$manifestObject.publisher)) {
    throw "Marketplace publish manifest must specify the publisher identifier."
}

if ($manifestObject.publisher -ne 'KryptonSuite') {
    throw "Marketplace manifest publisher '$($manifestObject.publisher)' does not match the KryptonSuite Trusted Publishing publisher."
}

$identityInternalName = switch ($Channel) {
    'alpha'  { 'Krypton.Suite.StandardToolkit.Templates.Alpha' }
    'canary' { 'Krypton.Suite.StandardToolkit.Templates.Canary' }
    'rc'     { 'Krypton.Suite.StandardToolkit.Templates.RC' }
    'stable' { 'Krypton.Suite.StandardToolkit.Templates' }
}

$manifestObject.identity.internalName = $identityInternalName
$manifestObject.private = ($env:VSMARKETPLACE_PRIVATE -ne 'false')

# Keep the channel-specific manifest beside overview.md so relative asset paths resolve.
$channelManifestPath = Join-Path (Split-Path -Parent $manifestPath) "publishManifest.$Channel.json"
$manifestJson = $manifestObject | ConvertTo-Json -Depth 20
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllText($channelManifestPath, $manifestJson, $utf8NoBom)

$publisherScript = Join-Path $RepoRoot 'Scripts\CI\Get-VsixPublisher.ps1'
if (-not (Test-Path -LiteralPath $publisherScript -PathType Leaf)) {
    throw "VsixPublisher locator script was not found: $publisherScript"
}

$publisher = (& $publisherScript | Select-Object -Last 1)
if ([string]::IsNullOrWhiteSpace([string]$publisher) -or
    -not (Test-Path -LiteralPath ([string]$publisher) -PathType Leaf)) {
    throw "Get-VsixPublisher.ps1 did not return an existing VsixPublisher.exe path."
}

Write-Host "Using VsixPublisher: $publisher"
Write-Host "Marketplace publisher: $($manifestObject.publisher)"
Write-Host "Marketplace channel: $Channel"
Write-Host "Marketplace internal name: $identityInternalName"
Write-Host "Marketplace listing private: $($manifestObject.private)"
Write-Host "Authentication: GitHub Actions OIDC (no PAT)"
Write-Host "Publishing VSIX: $VsixPath"

try {
    & $publisher publish -payload $VsixPath -publishManifest $channelManifestPath -oidc
    $exitCode = $LASTEXITCODE
    if ($exitCode -ne 0) {
        throw "VsixPublisher exited with code $exitCode while publishing through Marketplace Trusted Publishing."
    }
    Write-Host "Visual Studio Marketplace publication completed successfully for '$Channel'."
}
finally {
    if (Test-Path -LiteralPath $channelManifestPath) {
        Remove-Item -LiteralPath $channelManifestPath -Force
    }
}
) {
            throw 'The LTS channel requires -LtsVersion with a numeric toolkit major version (for example 125).'
        }
        "Krypton.Suite.StandardToolkit.Templates.LTS.V$LtsVersion"
    }
}

$manifestObject.identity.internalName = $identityInternalName
$manifestObject.private = ($env:VSMARKETPLACE_PRIVATE -ne 'false')

# Keep the channel-specific manifest beside overview.md so relative asset paths resolve.
$channelManifestPath = Join-Path (Split-Path -Parent $manifestPath) "publishManifest.$Channel.json"
$manifestJson = $manifestObject | ConvertTo-Json -Depth 20
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllText($channelManifestPath, $manifestJson, $utf8NoBom)

$publisherScript = Join-Path $RepoRoot 'Scripts\CI\Get-VsixPublisher.ps1'
if (-not (Test-Path -LiteralPath $publisherScript -PathType Leaf)) {
    throw "VsixPublisher locator script was not found: $publisherScript"
}

$publisher = (& $publisherScript | Select-Object -Last 1)
if ([string]::IsNullOrWhiteSpace([string]$publisher) -or
    -not (Test-Path -LiteralPath ([string]$publisher) -PathType Leaf)) {
    throw "Get-VsixPublisher.ps1 did not return an existing VsixPublisher.exe path."
}

Write-Host "Using VsixPublisher: $publisher"
Write-Host "Marketplace publisher: $($manifestObject.publisher)"
Write-Host "Marketplace channel: $Channel"
Write-Host "Marketplace internal name: $identityInternalName"
Write-Host "Marketplace listing private: $($manifestObject.private)"
Write-Host "Authentication: GitHub Actions OIDC (no PAT)"
Write-Host "Publishing VSIX: $VsixPath"

try {
    & $publisher publish -payload $VsixPath -publishManifest $channelManifestPath -oidc
    $exitCode = $LASTEXITCODE
    if ($exitCode -ne 0) {
        throw "VsixPublisher exited with code $exitCode while publishing through Marketplace Trusted Publishing."
    }
    Write-Host "Visual Studio Marketplace publication completed successfully for '$Channel'."
}
finally {
    if (Test-Path -LiteralPath $channelManifestPath) {
        Remove-Item -LiteralPath $channelManifestPath -Force
    }
}
)]
    [string] $LtsVersion
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $VsixPath -PathType Leaf)) {
    throw "VSIX was not found: $VsixPath"
}

if ([string]::IsNullOrWhiteSpace($RepoRoot) -or -not (Test-Path -LiteralPath $RepoRoot -PathType Container)) {
    throw "Repository root was not found: $RepoRoot"
}

# GitHub Actions exposes these variables to jobs granted id-token: write.
# Fail explicitly rather than silently falling back to a PAT or cached credentials.
if ([string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_URL) -or
    [string]::IsNullOrWhiteSpace($env:ACTIONS_ID_TOKEN_REQUEST_TOKEN)) {
    throw "GitHub Actions OIDC credentials are unavailable. Ensure this publishing job has 'id-token: write' permission and runs in GitHub Actions."
}

$manifestPath = Join-Path $RepoRoot 'Templates\Marketplace\publishManifest.json'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    throw "Missing Marketplace publish manifest: $manifestPath"
}

try {
    $manifestObject = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
}
catch {
    throw "Could not parse Marketplace publish manifest '$manifestPath': $($_.Exception.Message)"
}

if ([string]::IsNullOrWhiteSpace([string]$manifestObject.publisher)) {
    throw "Marketplace publish manifest must specify the publisher identifier."
}

if ($manifestObject.publisher -ne 'KryptonSuite') {
    throw "Marketplace manifest publisher '$($manifestObject.publisher)' does not match the KryptonSuite Trusted Publishing publisher."
}

$identityInternalName = switch ($Channel) {
    'alpha'  { 'Krypton.Suite.StandardToolkit.Templates.Alpha' }
    'canary' { 'Krypton.Suite.StandardToolkit.Templates.Canary' }
    'rc'     { 'Krypton.Suite.StandardToolkit.Templates.RC' }
    'stable' { 'Krypton.Suite.StandardToolkit.Templates' }
}

$manifestObject.identity.internalName = $identityInternalName
$manifestObject.private = ($env:VSMARKETPLACE_PRIVATE -ne 'false')

# Keep the channel-specific manifest beside overview.md so relative asset paths resolve.
$channelManifestPath = Join-Path (Split-Path -Parent $manifestPath) "publishManifest.$Channel.json"
$manifestJson = $manifestObject | ConvertTo-Json -Depth 20
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllText($channelManifestPath, $manifestJson, $utf8NoBom)

$publisherScript = Join-Path $RepoRoot 'Scripts\CI\Get-VsixPublisher.ps1'
if (-not (Test-Path -LiteralPath $publisherScript -PathType Leaf)) {
    throw "VsixPublisher locator script was not found: $publisherScript"
}

$publisher = (& $publisherScript | Select-Object -Last 1)
if ([string]::IsNullOrWhiteSpace([string]$publisher) -or
    -not (Test-Path -LiteralPath ([string]$publisher) -PathType Leaf)) {
    throw "Get-VsixPublisher.ps1 did not return an existing VsixPublisher.exe path."
}

Write-Host "Using VsixPublisher: $publisher"
Write-Host "Marketplace publisher: $($manifestObject.publisher)"
Write-Host "Marketplace channel: $Channel"
Write-Host "Marketplace internal name: $identityInternalName"
Write-Host "Marketplace listing private: $($manifestObject.private)"
Write-Host "Authentication: GitHub Actions OIDC (no PAT)"
Write-Host "Publishing VSIX: $VsixPath"

try {
    & $publisher publish -payload $VsixPath -publishManifest $channelManifestPath -oidc
    $exitCode = $LASTEXITCODE
    if ($exitCode -ne 0) {
        throw "VsixPublisher exited with code $exitCode while publishing through Marketplace Trusted Publishing."
    }
    Write-Host "Visual Studio Marketplace publication completed successfully for '$Channel'."
}
finally {
    if (Test-Path -LiteralPath $channelManifestPath) {
        Remove-Item -LiteralPath $channelManifestPath -Force
    }
}
