# Builds JoinTimeout.dll against the installed game. Nothing from the game is copied.
param([string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\Nuclear Option')
$ErrorActionPreference = 'Stop'
$m = "$Game\NuclearOption_Data\Managed"; $b = "$Game\BepInEx\core"
New-Item -ItemType Directory -Force "$PSScriptRoot\build" | Out-Null
$refs = @("$m\mscorlib.dll","$m\netstandard.dll","$m\System.dll","$m\System.Core.dll","$m\UnityEngine.dll","$m\UnityEngine.CoreModule.dll",
  "$m\Assembly-CSharp.dll","$m\Mirage.dll","$m\Mirage.SocketLayer.dll","$b\BepInEx.dll","$b\0Harmony.dll") | Where-Object { Test-Path $_ }
$a = @('/nologo','/noconfig','/nostdlib+','/target:library','/optimize+','/warn:4',"/out:$PSScriptRoot\build\JoinTimeout.dll") + ($refs | ForEach-Object { "/reference:$_" }) + "$PSScriptRoot\src\Plugin.cs"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" $a
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }
