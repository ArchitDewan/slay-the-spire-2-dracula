[CmdletBinding()]
param(
    [string]$Sts2Path,
    [string]$GodotPath,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    [string]$OutputDirectory = 'release',
    [switch]$SkipPck,
    [switch]$NoRestore
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$projectRoot = $PSScriptRoot
$projectFile = Join-Path $projectRoot 'Dracula.csproj'
$manifestPath = Join-Path $projectRoot 'Dracula.json'
$validatorPath = Join-Path $projectRoot 'tools\validate-project.ps1'

function Resolve-Tool {
    param(
        [string]$ExplicitPath,
        [string[]]$CommandNames,
        [string[]]$FallbackPaths,
        [string]$DisplayName
    )

    if ($ExplicitPath) {
        if (Test-Path -LiteralPath $ExplicitPath -PathType Leaf) {
            return (Resolve-Path -LiteralPath $ExplicitPath).Path
        }
        throw "$DisplayName was not found at '$ExplicitPath'."
    }

    foreach ($fallbackPath in $FallbackPaths) {
        if (Test-Path -LiteralPath $fallbackPath -PathType Leaf) {
            return (Resolve-Path -LiteralPath $fallbackPath).Path
        }
    }

    foreach ($commandName in $CommandNames) {
        $command = Get-Command $commandName -ErrorAction SilentlyContinue
        if ($command) { return $command.Source }
    }

    throw "$DisplayName was not found. Pass its path explicitly."
}

Write-Host '[1/5] Validating source and assets...'
& $validatorPath
if ($LASTEXITCODE -ne 0) { throw 'Project validation failed.' }

$manifest = Get-Content -Raw -LiteralPath $manifestPath | ConvertFrom-Json
$modId = [string]$manifest.id
$version = [string]$manifest.version
if (-not $version.StartsWith('v')) { $version = "v$version" }

$dotnetFallback = Join-Path $projectRoot '..\tmp\dotnet9\dotnet.exe'
$dotnet = Resolve-Tool -CommandNames @('dotnet') -FallbackPaths @($dotnetFallback) -DisplayName '.NET SDK'
if ([System.IO.Path]::GetFullPath($dotnet) -eq [System.IO.Path]::GetFullPath($dotnetFallback)) {
    $bundledDotnetHome = Join-Path $projectRoot '..\tmp\dotnet-home'
    $bundledNugetPackages = Join-Path $bundledDotnetHome '.nuget\packages'
    if (Test-Path -LiteralPath $bundledDotnetHome) { $env:DOTNET_CLI_HOME = (Resolve-Path -LiteralPath $bundledDotnetHome).Path }
    if (Test-Path -LiteralPath $bundledNugetPackages) { $env:NUGET_PACKAGES = (Resolve-Path -LiteralPath $bundledNugetPackages).Path }
}

if ($Sts2Path) {
    $gameAssembly = Join-Path $Sts2Path 'data_sts2_windows_x86_64\sts2.dll'
    if (-not (Test-Path -LiteralPath $gameAssembly -PathType Leaf)) {
        throw "Slay the Spire 2 assemblies were not found below '$Sts2Path'."
    }
}

Write-Host '[2/5] Compiling C# project...'
$buildArguments = @('build', $projectFile, '-c', $Configuration, '-p:SkipModDeploy=true')
if ($Sts2Path) { $buildArguments += "-p:Sts2Path=$Sts2Path" }
if ($NoRestore) { $buildArguments += '--no-restore' }
& $dotnet @buildArguments
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE." }

$compiledDll = Join-Path $projectRoot ".godot\mono\temp\bin\$Configuration\$modId.dll"
if (-not (Test-Path -LiteralPath $compiledDll -PathType Leaf)) {
    throw "The expected build output was not created: $compiledDll"
}

$outputRoot = if ([System.IO.Path]::IsPathRooted($OutputDirectory)) {
    [System.IO.Path]::GetFullPath($OutputDirectory)
} else {
    [System.IO.Path]::GetFullPath((Join-Path $projectRoot $OutputDirectory))
}
$releaseName = "$modId-$version"
$releaseRoot = Join-Path $outputRoot $releaseName
$modRoot = Join-Path $releaseRoot $modId

if (Test-Path -LiteralPath $releaseRoot) {
    $resolvedOutput = [System.IO.Path]::GetFullPath($outputRoot).TrimEnd('\') + '\'
    $resolvedRelease = [System.IO.Path]::GetFullPath($releaseRoot)
    if (-not $resolvedRelease.StartsWith($resolvedOutput, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to clean release path outside '$outputRoot'."
    }
    Remove-Item -LiteralPath $releaseRoot -Recurse -Force
}

$temporaryPackPath = $null
if (-not $SkipPck) {
    Write-Host '[3/5] Exporting isolated Godot asset pack...'
    $godotFallback = Join-Path $projectRoot '..\tmp\godot-4.5.1\Godot_v4.5.1-stable_mono_win64\Godot_v4.5.1-stable_mono_win64_console.exe'
    $godot = Resolve-Tool -ExplicitPath $GodotPath -CommandNames @('godot4', 'godot') -FallbackPaths @($godotFallback) -DisplayName 'Godot 4.5 Mono'
    $temporaryRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("dracula-build-" + [guid]::NewGuid().ToString('N'))
    $temporaryPackPath = Join-Path $temporaryRoot "$modId.pck"
    $temporaryUserData = Join-Path $temporaryRoot 'godot-user'
    New-Item -ItemType Directory -Path $temporaryUserData -Force | Out-Null
    $originalAppData = $env:APPDATA
    $originalLocalAppData = $env:LOCALAPPDATA
    try {
        $env:APPDATA = $temporaryUserData
        $env:LOCALAPPDATA = $temporaryUserData
        & $godot --headless --path $projectRoot --export-pack 'BasicExport' $temporaryPackPath
        if ($LASTEXITCODE -ne 0) { throw "Godot export failed with exit code $LASTEXITCODE." }
        if (-not (Test-Path -LiteralPath $temporaryPackPath -PathType Leaf)) { throw 'Godot did not produce the expected PCK.' }
    } finally {
        $env:APPDATA = $originalAppData
        $env:LOCALAPPDATA = $originalLocalAppData
    }
} else {
    Write-Host '[3/5] Skipping Godot asset pack as requested.'
}

Write-Host '[4/5] Staging release files...'
New-Item -ItemType Directory -Path $modRoot -Force | Out-Null
Copy-Item -LiteralPath $compiledDll -Destination (Join-Path $modRoot "$modId.dll")
Copy-Item -LiteralPath $manifestPath -Destination (Join-Path $modRoot "$modId.json")
Copy-Item -LiteralPath (Join-Path $projectRoot 'README.txt') -Destination (Join-Path $modRoot 'README.txt')
if ($temporaryPackPath) {
    Copy-Item -LiteralPath $temporaryPackPath -Destination (Join-Path $modRoot "$modId.pck")
    Remove-Item -LiteralPath (Split-Path -Parent $temporaryPackPath) -Recurse -Force
}

Write-Host '[5/5] Creating versioned archive and checksum...'
New-Item -ItemType Directory -Path $outputRoot -Force | Out-Null
$zipPath = Join-Path $outputRoot "$releaseName.zip"
if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }
Compress-Archive -LiteralPath $modRoot -DestinationPath $zipPath -CompressionLevel Optimal
$hash = Get-FileHash -LiteralPath $zipPath -Algorithm SHA256
$checksumPath = "$zipPath.sha256"
Set-Content -LiteralPath $checksumPath -Value "$($hash.Hash.ToLowerInvariant())  $([System.IO.Path]::GetFileName($zipPath))" -Encoding ascii

Write-Host ''
Write-Host "Release:  $zipPath"
Write-Host "Checksum: $checksumPath"
Write-Host "SHA-256:  $($hash.Hash.ToLowerInvariant())"
