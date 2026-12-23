# Rope records, and that older saved histories still load.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$s\common\Rain World\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
$J=[Reflection.Assembly]::LoadFrom("$s\workshop\content\312520\2933196558\newest\plugins\Newtonsoft.Json.dll").GetType('Newtonsoft.Json.JsonConvert')
$a=[Reflection.Assembly]::LoadFrom($dll)
$HT=$a.GetType('Downstream.History.ForebearHistory');$PR=$a.GetType('Downstream.History.PlacedRopes');$WR=$a.GetType('Downstream.History.WallRope');$bf=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
function rope($r,$x,$y,$wy){ $o=[Activator]::CreateInstance($WR,$true); $WR.GetField('Room').SetValue($o,[string]$r);$WR.GetField('X').SetValue($o,[int]$x);$WR.GetField('Y').SetValue($o,[int]$y);$WR.GetField('WallY').SetValue($o,[int]$wy); ,$o }
$add=$PR.GetMethod('Add',$bf); $rf=$PR.GetField('Ropes'); $pr1=[Activator]::CreateInstance($PR,$true)
foreach($i in 1..35){[void]$add.Invoke($pr1,[object[]]@((rope 'SU_WALLTEST' $i 39 1).PSObject.BaseObject))}; [void]$add.Invoke($pr1,[object[]]@((rope 'su_walltest' 35 39 1).PSObject.BaseObject)); [void]$add.Invoke($pr1,[object[]]@((rope 'HI_A01' 1 1 1).PSObject.BaseObject))
$l=$rf.GetValue($pr1); ok 'ropes: 30 per region, no repeats, other regions kept' ($l.Count -eq 31 -and $WR.GetField('X').GetValue($l[0]) -eq 6)
$ser=$J.GetMethods()|?{$_.Name -eq 'SerializeObject' -and $_.GetParameters().Count -eq 1}|select -First 1
$des=$J.GetMethods()|?{$_.Name -eq 'DeserializeObject' -and !$_.IsGenericMethod -and $_.GetParameters().Count -eq 2 -and $_.GetParameters()[1].ParameterType -eq [type]}|select -First 1
$hh=[Activator]::CreateInstance($HT,$true); $HT.GetField('Ropes').SetValue($hh,$l); $c=$HT.GetMethod('Copy',$bf).Invoke($hh,@()); $l.Clear()
ok 'the Heir gets his own copy' ($HT.GetField('Ropes').GetValue($c).Count -eq 31)
$t=$ser.Invoke($null,[object[]]@($c.PSObject.BaseObject)); $b=$des.Invoke($null,@([string]$t,[type]$HT)); ok 'ropes survive saving and loading' ($ser.Invoke($null,[object[]]@($b.PSObject.BaseObject)) -eq $t)
$old=$des.Invoke($null,@('{"Version":1,"Tower":1,"Spears":[{"Room":"SU_C04","X":10,"Y":5,"Horizontal":true}]}',[type]$HT)); ok 'histories saved before ropes existed still load' ($HT.GetField('Spears').GetValue($old).Count -eq 1 -and $HT.GetField('Ropes').GetValue($old).Count -eq 0)
$sf=[Reflection.BindingFlags]'Static,NonPublic,Public'; $keys=@('HistoryStore','SlotProgress','PlacedRopes','FoundStashes'|%{$a.GetType("Downstream.History.$_").GetFields($sf)}|?{$_.IsLiteral -and $_.FieldType -eq [string]}|%{$_.GetRawConstantValue()})
$clash=@(foreach($x in $keys){foreach($y in $keys){if($x -ne $y -and $y.StartsWith($x)){"$x/$y"}}}); ok "save keys don't clash ($($keys -join ', '))" ($keys.Count -eq 6 -and $clash.Count -eq 0)
"failures: $bad"
