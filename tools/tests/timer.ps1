# Where the cycle timer is empty for the Forebear: every room above the clouds, and only rooms where no rain falls.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$above=$a.GetType('Downstream.Screens.HighTimer').GetMethod('AboveTheClouds',$sf); $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$high=@(); $rain=@()
foreach($f in Get-ChildItem "$world\*-rooms\*_settings.txt","$world\gates\*_settings.txt"){
    $room=$f.Name.Replace('_settings.txt','')
    if($above.Invoke($null,@($room))){ $high+=$room; if([IO.File]::ReadAllText($f.FullName) -notmatch 'DangerType: None'){ $rain+=$room } }
}
ok "$($high.Count) rooms are above the clouds" ($high.Count -ge 20)
ok "no rain falls in any of them$(if($rain){': not '+($rain -join ', ')})" (-not $rain)
ok 'all of the Twin Spires count' (@(Get-ChildItem "$world\dspr-rooms\dspr_*_settings.txt" | Where-Object { $high -notcontains $_.Name.Replace('_settings.txt','') }).Count -eq 0)
ok 'the shelters and rooms lower down keep their timer' (-not (@('DEWL_S01','DWWL_S01','DEWL_D02','DWWL_C02','DGUT_E01','DROT_E01','GATE_DCAN_DEWL') | Where-Object { $above.Invoke($null,@([string]$_)) }))
"failures: $bad"
