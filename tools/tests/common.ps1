# Shared by the test scripts. They load the built mod outside the game, so build it first.
# If Steam's library is somewhere else, set it before running them: $env:STEAMAPPS = 'D:\SteamLibrary\steamapps'
$ErrorActionPreference='Stop'
$s=if($env:STEAMAPPS){$env:STEAMAPPS}else{'C:\Program Files (x86)\Steam\steamapps'}
$g="$s\common\Rain World"; $w="$s\workshop\content\312520"
$dll=(Resolve-Path "$PSScriptRoot\..\..\mod\plugins\Downstream.dll").Path
