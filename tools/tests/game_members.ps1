# Checks that everything the mod uses from the game, SlugBase and Dev Console really exists there.
. "$PSScriptRoot\common.ps1"
# The game's own copy, because Windows can block BepInEx's if it came from a downloaded zip.
Add-Type -Path "$g\RainWorld_Data\Managed\Mono.Cecil.dll"
$r=New-Object Mono.Cecil.DefaultAssemblyResolver
"$g\RainWorld_Data\Managed","$g\BepInEx\core","$g\BepInEx\plugins","$w\2933196558\newest\plugins","$w\2920528044\newest\plugins"|%{$r.AddSearchDirectory($_)}
$p=New-Object Mono.Cecil.ReaderParameters; $p.AssemblyResolver=$r
$m=[Mono.Cecil.ModuleDefinition]::ReadModule($dll,$p)
"refs: "+(($m.AssemblyReferences|%{$_.Name}) -join ', ')
$bad=0;$n=0
foreach($x in $m.GetMemberReferences()){ if($x.DeclaringType -is [Mono.Cecil.ArrayType]){continue}; $n++; $d=$null; try{$d=$x.Resolve()}catch{}; if(!$d){$bad++; "UNRESOLVED $($x.FullName)"} }
"members checked against the real game: $n, unresolved: $bad"
"failures: $bad"
