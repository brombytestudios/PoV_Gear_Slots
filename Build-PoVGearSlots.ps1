<#
.SYNOPSIS
Baut das Plugin "PoV Gear Slots" nach Tools\PoVGearSlots\dist\Senfdeckel-PoVGearSlots\.

.DESCRIPTION
- Kompiliert mit dem in Windows enthaltenen csc.exe (.NET Framework 4, C# 5), wie die anderen eigenen Plugins.
- Referenzen: BepInEx.dll und 0Harmony.dll aus dem BepInExPack in downloads\ (Version laut Tools\mods.json),
  Valheim- und Unity-Dateien aus server\valheim_server_Data\Managed. Path of Valheiman, SeneaL UI/API,
  AdventureBackpacks und Hunter_Legacy werden nicht referenziert (Zugriff per Reflection und Harmony).
- Ergebnis: dist\Senfdeckel-PoVGearSlots\PoVGearSlots.dll und dist\Senfdeckel-PoVGearSlots.sha256.txt.
  Gehoert nur zu den Spielern nach BepInEx\plugins\Senfdeckel-PoVGearSlots\ (nicht auf den Server).

- -Test baut die Testfassung (csc /define:TESTBUILD) nach test\Senfdeckel-PoVGearSlots\: Sie spielt nach dem Einloggen
  die Ablaeufe selbst durch und schreibt "GEARTEST ok/FEHLER" ins Log. Nie verteilen; dist\ bleibt dabei unberuehrt.

.EXAMPLE
.\Tools\PoVGearSlots\Build-PoVGearSlots.ps1
.\Tools\PoVGearSlots\Build-PoVGearSlots.ps1 -Test
#>
[CmdletBinding()]
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$root = Split-Path -Parent (Split-Path -Parent $here)
$src = Join-Path $here 'src'
$kind = if ($Test) { 'test' } else { 'dist' }
$out = Join-Path $here "$kind\Senfdeckel-PoVGearSlots"

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'csc.exe (.NET Framework 4) nicht gefunden.' }

$mods = Get-Content (Join-Path $root 'Tools\mods.json') -Raw | ConvertFrom-Json
$bep = $mods.packages | Where-Object { $_.kind -eq 'bepinex' } | Select-Object -First 1
$core = Join-Path $root ("downloads\{0}-{1}-{2}\extracted\BepInExPack_Valheim\BepInEx\core" -f $bep.namespace, $bep.name, $bep.version)
foreach ($n in 'BepInEx.dll', '0Harmony.dll') { if (-not (Test-Path (Join-Path $core $n))) { throw "$n fehlt in $core. Erst Tools\Install-Mods.ps1 -DownloadOnly." } }

$managed = Join-Path $root 'server\valheim_server_Data\Managed'
$gameNames = 'assembly_valheim.dll', 'assembly_utils.dll', 'assembly_guiutils.dll', 'UnityEngine.dll', 'UnityEngine.CoreModule.dll', 'netstandard.dll'
$gameRefs = $gameNames | ForEach-Object { Join-Path $managed $_ } | Where-Object { Test-Path $_ }
foreach ($n in 'assembly_valheim.dll', 'assembly_utils.dll', 'assembly_guiutils.dll', 'UnityEngine.CoreModule.dll') {
    if (-not ($gameRefs | Where-Object { $_ -like "*\$n" })) { throw "$n fehlt in $managed." }
}

if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out | Out-Null

$dll = Join-Path $out 'PoVGearSlots.dll'
$refArgs = @(("/r:" + (Join-Path $core 'BepInEx.dll')), ("/r:" + (Join-Path $core '0Harmony.dll')), '/r:System.dll', '/r:System.Core.dll') +
           ($gameRefs | ForEach-Object { "/r:$_" })
$defines = @()
if ($Test) { $defines += '/define:TESTBUILD' }
& $csc /nologo /target:library /platform:anycpu /optimize+ /codepage:65001 /warnaserror+ @defines ("/out:" + $dll) @refArgs `
    (Join-Path $src 'PoVGearSlots.cs')
if ($LASTEXITCODE -ne 0) { throw 'Kompilieren fehlgeschlagen.' }

$lines = foreach ($f in Get-ChildItem $out -File) { '{0}  {1}  {2} Byte' -f (Get-FileHash $f.FullName -Algorithm SHA256).Hash, $f.Name, $f.Length }
$lines | Set-Content (Join-Path $here "$kind\Senfdeckel-PoVGearSlots.sha256.txt") -Encoding ASCII
$lines | ForEach-Object { Write-Host $_ }
Write-Host "Gebaut: $out (gegen BepInEx aus $($bep.name) $($bep.version), Valheim aus server\)"
