[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$projectRoot = Split-Path -Parent $PSScriptRoot
$manifestPath = Join-Path $projectRoot 'Dracula.json'
$errors = [System.Collections.Generic.List[string]]::new()

function Add-ValidationError([string]$Message) {
    $errors.Add($Message)
}

function Test-RequiredFile([string]$RelativePath) {
    $fullPath = Join-Path $projectRoot $RelativePath
    if (-not (Test-Path -LiteralPath $fullPath -PathType Leaf)) {
        Add-ValidationError "Missing required file: $RelativePath"
    }
}

$requiredFiles = @(
    'Dracula.csproj',
    'Dracula.json',
    'project.godot',
    'export_presets.cfg',
    'README.md',
    'README.txt',
    'DraculaCode\MainFile.cs',
    'DraculaCode\Character\Dracula.cs',
    'DraculaCode\Character\DraculaVisuals.cs',
    'DraculaCode\Cards\CoreCards.cs',
    'DraculaCode\Powers\BloodPower.cs',
    'DraculaCode\Relics\CrimsonSignet.cs',
    'Dracula\images\character\dracula.png',
    'Dracula\images\character\dracula_attack.png',
    'Dracula\images\character\dracula_cast.png',
    'Dracula\images\charui\dracula_select_bg.png',
    'Dracula\scenes\screens\char_select\char_select_bg_dracula.tscn'
)
$requiredFiles | ForEach-Object { Test-RequiredFile $_ }

try {
    $manifest = Get-Content -Raw -LiteralPath $manifestPath | ConvertFrom-Json
    foreach ($property in @('id', 'name', 'author', 'description', 'version', 'min_game_version')) {
        if ($null -eq $manifest.PSObject.Properties[$property] -or [string]::IsNullOrWhiteSpace([string]$manifest.$property)) {
            Add-ValidationError "Manifest property '$property' is missing or empty."
        }
    }
    if ($null -eq $manifest.PSObject.Properties['dependencies'] -or @($manifest.dependencies).Count -eq 0) {
        Add-ValidationError "Manifest property 'dependencies' is missing or empty."
    }
    if ([string]$manifest.version -notmatch '^v?\d+\.\d+\.\d+$') {
        Add-ValidationError "Manifest version '$($manifest.version)' is not semantic version format."
    }
    if (-not ($manifest.dependencies | Where-Object { $_.id -eq 'BaseLib' -and $_.min_version })) {
        Add-ValidationError 'Manifest must declare a minimum BaseLib version.'
    }
    if (-not $manifest.has_dll -or -not $manifest.has_pck) {
        Add-ValidationError 'Manifest must declare both DLL and PCK content.'
    }
} catch {
    Add-ValidationError "Manifest JSON is invalid: $($_.Exception.Message)"
}

$localizationFiles = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Dracula\localization') -Recurse -Filter '*.json')
if ($localizationFiles.Count -eq 0) {
    Add-ValidationError 'No localization JSON files were found.'
}
foreach ($file in $localizationFiles) {
    try {
        $null = Get-Content -Raw -LiteralPath $file.FullName | ConvertFrom-Json
    } catch {
        Add-ValidationError "Invalid localization JSON '$($file.FullName.Substring($projectRoot.Length + 1))': $($_.Exception.Message)"
    }
}

$trackedFiles = @()
if (Get-Command git -ErrorAction SilentlyContinue) {
    $trackedFiles = @(git -C $projectRoot ls-files)
    if ($LASTEXITCODE -ne 0) { $trackedFiles = @() }
}
foreach ($relativePath in $trackedFiles) {
    $fullPath = Join-Path $projectRoot $relativePath
    if ((Test-Path -LiteralPath $fullPath -PathType Leaf) -and (Get-Item -LiteralPath $fullPath).Length -gt 100MB) {
        Add-ValidationError "Tracked file exceeds GitHub's 100 MB limit: $relativePath"
    }
    if ($relativePath -match '\.(dll|pdb|pck|zip)$') {
        Add-ValidationError "Generated binary is tracked by Git: $relativePath"
    }
}

if ($errors.Count -gt 0) {
    Write-Error ("Validation failed:`n - " + ($errors -join "`n - "))
    exit 1
}

$sourceCount = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'DraculaCode') -Recurse -Filter '*.cs').Count
$assetCount = @(Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Dracula\images') -Recurse -File | Where-Object { $_.Extension -ne '.import' }).Count
Write-Host "Validation passed: $sourceCount C# files, $assetCount image assets, $($localizationFiles.Count) localization files."
