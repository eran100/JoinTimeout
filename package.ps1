# Zips the built mod as release\JoinTimeout-<version>.zip, laid out as BepInEx/plugins/JoinTimeout/.
$ErrorActionPreference = 'Stop'
$dll = "$PSScriptRoot\build\JoinTimeout.dll"
$v = [version](Get-Item $dll).VersionInfo.FileVersion
$name = "JoinTimeout-$($v.Major).$($v.Minor).$($v.Build).zip"
New-Item -ItemType Directory -Force "$PSScriptRoot\release" | Out-Null
$out = "$PSScriptRoot\release\$name"
if (Test-Path $out) { Remove-Item $out }
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::Open($out, 'Create')
try {
    foreach ($f in $dll, "$PSScriptRoot\package\README.txt") {
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $f, "BepInEx/plugins/JoinTimeout/" + (Split-Path $f -Leaf))
    }
} finally { $zip.Dispose() }
$out