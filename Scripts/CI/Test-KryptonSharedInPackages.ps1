# Verifies packable Krypton module .nupkg files include Krypton.Shared.dll under lib/<tfm>/.
# Dot-source this script, then call Test-KryptonSharedInPackages after msbuild Pack.
#
# Parameters:
#   -Configuration          Release, Canary, Nightly, etc. (searches artifacts/packages and Bin/Packages)
#   -PackageSearchPaths     Additional glob paths for .nupkg files
#   -SkipIfSharedProjectMissing  Exit 0 when Krypton.Shared.csproj is absent (LTS branches without Shared)
#   -MinimumMajorVersion    Exit 0 when the evaluated toolkit major version is below this value (V120+ Shared)

function Get-KryptonToolkitMajorVersion {
    param(
        [string]$Configuration = 'Release',
        [string]$RepoRoot = ''
    )

    if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
        $RepoRoot = if ($null -ne $env:GITHUB_WORKSPACE -and $env:GITHUB_WORKSPACE -ne '') {
            $env:GITHUB_WORKSPACE
        }
        else {
            (Get-Location).Path
        }
    }

    if ([string]::IsNullOrWhiteSpace($Configuration)) {
        $Configuration = 'Release'
    }

    $projectCandidates = @(
        'Source/Krypton Components/Core/Krypton.Toolkit/Krypton.Toolkit 2022.csproj',
        'Source/Krypton Components/Krypton.Toolkit/Krypton.Toolkit 2022.csproj'
    ) | ForEach-Object { Join-Path $RepoRoot $_ }
    $proj = $projectCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (-not $proj) {
        Write-Error "Krypton.Toolkit project not found under '$RepoRoot/Source/Krypton Components' (checked Core and legacy layouts)."
    }

    $versionProperties = @('LibraryVersion', 'AssemblyVersion', 'Version')
    foreach ($property in $versionProperties) {
        $evaluated = (& dotnet msbuild $proj -getProperty:$property -p:Configuration=$Configuration -nologo -v:q).Trim()
        if ($evaluated -match '^(\d+)\.') {
            return [int]$Matches[1]
        }
    }

    Write-Error "Could not resolve Krypton toolkit major version from MSBuild (tried: $($versionProperties -join ', '))."
}

function Test-PackageRequiresKryptonShared {
    param(
        [Parameter(Mandatory = $true)]
        [string]$PackageFileName
    )

    if ($PackageFileName -match '\.snupkg$') {
        return $false
    }

    $packageId = [System.IO.Path]::GetFileNameWithoutExtension($PackageFileName)
    $roots = @(
        'Krypton.Toolkit',
        'Krypton.Ribbon',
        'Krypton.Navigator',
        'Krypton.Docking',
        'Krypton.Workspace',
        'Krypton.Standard.Toolkit'
    )

    foreach ($root in $roots) {
        if ($packageId.Equals($root, [System.StringComparison]::OrdinalIgnoreCase)) {
            return $true
        }

        if ($packageId.StartsWith("$root.", [System.StringComparison]::OrdinalIgnoreCase)) {
            return $true
        }
    }

    return $false
}

function Test-NupkgContainsKryptonShared {
    param(
        [Parameter(Mandatory = $true)]
        [System.IO.FileInfo]$Package
    )

    Add-Type -AssemblyName System.IO.Compression.FileSystem

    $zip = [System.IO.Compression.ZipFile]::OpenRead($Package.FullName)
    try {
        $SharedEntries = @(
            $zip.Entries |
                Where-Object { $_.FullName -match '(?i)^lib/[^/]+/Krypton\.Shared\.dll$' }
        )

        return $SharedEntries.Count -gt 0
    }
    finally {
        $zip.Dispose()
    }
}

function Test-NupkgDeclaresKryptonSharedDependency {
    # Krypton.Shared is never published to nuget.org; a nuspec <dependency id="Krypton.Shared"> makes
    # consumer restore fail with NU1101 (#3908), so packages must bundle the DLL instead of depending on it.
    param(
        [Parameter(Mandatory = $true)]
        [System.IO.FileInfo]$Package
    )

    Add-Type -AssemblyName System.IO.Compression.FileSystem

    $zip = [System.IO.Compression.ZipFile]::OpenRead($Package.FullName)
    try {
        $nuspecEntry = $zip.Entries | Where-Object { $_.FullName -match '(?i)^[^/]+\.nuspec$' } | Select-Object -First 1
        if ($null -eq $nuspecEntry) {
            return $false
        }

        $reader = New-Object System.IO.StreamReader($nuspecEntry.Open())
        try {
            [xml]$nuspec = $reader.ReadToEnd()
        }
        finally {
            $reader.Dispose()
        }

        $dependencies = @($nuspec.GetElementsByTagName('dependency') | Where-Object { $_.id -eq 'Krypton.Shared' })
        return $dependencies.Count -gt 0
    }
    finally {
        $zip.Dispose()
    }
}

function Test-KryptonSharedInPackages {
    param(
        [string]$Configuration = '',
        [string[]]$PackageSearchPaths = @(),
        [switch]$SkipIfSharedProjectMissing,
        [int]$MinimumMajorVersion = 0
    )

    $ErrorActionPreference = 'Stop'

    $repoRoot = if ($null -ne $env:GITHUB_WORKSPACE -and $env:GITHUB_WORKSPACE -ne '') {
        $env:GITHUB_WORKSPACE
    }
    else {
        (Get-Location).Path
    }

    $msbuildConfiguration = if ([string]::IsNullOrWhiteSpace($Configuration)) { 'Release' } else { $Configuration }

    if ($MinimumMajorVersion -gt 0) {
        $major = Get-KryptonToolkitMajorVersion -Configuration $msbuildConfiguration -RepoRoot $repoRoot
        if ($major -lt $MinimumMajorVersion) {
            Write-Host "::notice:: Major version $major is below $MinimumMajorVersion; skipping Krypton.Shared NuGet package verification."
            return
        }
    }

    $SharedCandidates = @(
        'Source/Krypton Components/Core/Krypton.Shared/Krypton.Shared.csproj',
        'Source/Krypton Components/Krypton.Shared/Krypton.Shared.csproj'
    ) | ForEach-Object { Join-Path $repoRoot $_ }
    $SharedProject = $SharedCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if ($SkipIfSharedProjectMissing -and -not $SharedProject) {
        Write-Host '::notice:: Krypton.Shared project not present; skipping NuGet package verification.'
        return
    }

    if (-not (Test-Path -LiteralPath $SharedProject)) {
        Write-Error "Krypton.Shared project not found at '$SharedProject'."
    }

    $searchPaths = [System.Collections.Generic.List[string]]::new()
    if (-not [string]::IsNullOrWhiteSpace($Configuration)) {
        $searchPaths.Add("artifacts/packages/$Configuration/*.nupkg")
        $searchPaths.Add("Bin/Packages/$Configuration/*.nupkg")
        $searchPaths.Add("Artefacts/Packages/$Configuration/*.nupkg")
    }

    foreach ($path in $PackageSearchPaths) {
        if (-not [string]::IsNullOrWhiteSpace($path)) {
            $searchPaths.Add($path)
        }
    }

    if ($searchPaths.Count -eq 0) {
        $searchPaths.Add('artifacts/packages/*/*.nupkg')
        $searchPaths.Add('Bin/Packages/*/*.nupkg')
        $searchPaths.Add('Artefacts/Packages/*/*.nupkg')
    }

    $packages = @()
    foreach ($pattern in $searchPaths) {
        $packages += Get-ChildItem -Path $pattern -ErrorAction SilentlyContinue
    }

    $packages = @($packages | Where-Object { $_ -ne $null } | Sort-Object FullName -Unique)

    if ($packages.Count -eq 0) {
        Write-Error "No .nupkg files found. Searched: $($searchPaths -join '; ')"
    }

    $requiredPackages = @($packages | Where-Object { Test-PackageRequiresKryptonShared -PackageFileName $_.Name })
    if ($requiredPackages.Count -eq 0) {
        Write-Error "Found $($packages.Count) .nupkg file(s), but none match packable Krypton module package IDs."
    }

    $failures = [System.Collections.Generic.List[string]]::new()
    foreach ($package in $requiredPackages) {
        if (Test-NupkgDeclaresKryptonSharedDependency -Package $package) {
            $failures.Add($package.Name)
            Write-Host "::error file=$($package.FullName)::$($package.Name) declares a nuspec dependency on Krypton.Shared, which is not published to nuget.org (NU1101, #3908)"
            continue
        }

        if (Test-NupkgContainsKryptonShared -Package $package) {
            Write-Host "OK: $($package.Name) contains lib/*/Krypton.Shared.dll and no Krypton.Shared dependency"
            continue
        }

        $failures.Add($package.Name)
        Write-Host "::error file=$($package.FullName)::Missing lib/*/Krypton.Shared.dll in $($package.Name)"
    }

    if ($failures.Count -gt 0) {
        throw "Krypton.Shared.dll verification failed for $($failures.Count) package(s): $($failures -join ', ')"
    }

    Write-Host "Verified Krypton.Shared.dll in $($requiredPackages.Count) Krypton module package(s)."
}
