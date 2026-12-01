param(
    [string]$KspDir = $env:KSP_DIR,
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($KspDir)) {
    throw "Set KSP_DIR or pass -KspDir with the root folder of your KSP installation."
}

$managed = Join-Path $KspDir "KSP_x64_Data\Managed"
$required = @(
    "Assembly-CSharp.dll",
    "UnityEngine.dll",
    "UnityEngine.CoreModule.dll",
    "UnityEngine.IMGUIModule.dll"
)

foreach ($assembly in $required) {
    if (-not (Test-Path (Join-Path $managed $assembly))) {
        throw "Missing $assembly in $managed. Check that KspDir points to the KSP game folder."
    }
}

$msbuildCandidates = @(
    "$env:ProgramFiles\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "$env:ProgramFiles(x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "$env:ProgramFiles\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "$env:ProgramFiles(x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "$env:ProgramFiles\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "$env:ProgramFiles(x86)\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
)

$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
if ($msbuild) {
    $msbuildPath = $msbuild.Source
} else {
    $msbuildPath = $msbuildCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if (-not $msbuildPath) {
    throw "MSBuild was not found. Install Visual Studio Build Tools with the .NET desktop development workload, or add MSBuild to PATH."
}

Write-Host "Using MSBuild: $msbuildPath"

& $msbuildPath (Join-Path $PSScriptRoot "KSE.sln") /t:Build "/p:Configuration=$Configuration" "/p:KSPDir=$KspDir"
if ($LASTEXITCODE -ne 0) {
    throw "KSE build failed (MSBuild exit code $LASTEXITCODE)."
}

Write-Host "Build complete. Plugin output: GameData\KSE\Plugins\KSE.dll"
