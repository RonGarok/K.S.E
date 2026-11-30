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

$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
if (-not $msbuild) {
    throw "MSBuild was not found. Install Visual Studio with the .NET desktop development workload."
}

& $msbuild.Source (Join-Path $PSScriptRoot "KSE.sln") /t:Build "/p:Configuration=$Configuration" "/p:KSPDir=$KspDir"
if ($LASTEXITCODE -ne 0) {
    throw "KSE build failed (MSBuild exit code $LASTEXITCODE)."
}

Write-Host "Build complete. Plugin output: GameData\KSE\Plugins\KSE.dll"
