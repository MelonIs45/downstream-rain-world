# Spear records: limits, copies, saving and loading, and save keys that don't clash.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$s\common\Rain World\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
$J=[Reflection.Assembly]::LoadFrom("$s\workshop\content\312520\2933196558\newest\plugins\Newtonsoft.Json.dll").GetType('Newtonsoft.Json.JsonConvert')
$a=[Reflection.Assembly]::LoadFrom($dll)
$HT=$a.GetType('Downstream.History.ForebearHistory'); $bf=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$add=$HT.GetMethod('AddSpear',$bf); $rem=$HT.GetMethod('RemoveSpear',$bf); $cp=$HT.GetMethod('Copy',$bf); $sp=$HT.GetField('Spears'); $tw=$HT.GetField('Tower')
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
function new{ [Activator]::CreateInstance($HT,$true) }
function cnt($h){ $sp.GetValue($h).Count }
$h=new
[void]$add.Invoke($h,@('SU_C04',10,5,$true)); [void]$add.Invoke($h,@('SU_C04',10,5,$true)); ok 'same spot is recorded once' ((cnt $h) -eq 1)
ok 'pulling it out forgets it, ignoring letter case' ($rem.Invoke($h,@('su_c04',10,5)) -and (cnt $h) -eq 0)
ok 'removing a missing spear does nothing' (-not $rem.Invoke($h,@('SU_C04',1,1)))
[void]$add.Invoke($h,@('HI_A01',3,3,$false)); 1..35|%{[void]$add.Invoke($h,@([string]'SU_A22',([int]$_).PSObject.BaseObject,[int]7,[bool]$true))}
$su=@($sp.GetValue($h)|?{$_.GetType().GetField('Room').GetValue($_) -eq 'SU_A22'}); $f=$su[0].GetType().GetField('X')
ok 'limit of 30 per region keeps the newest' ($su.Count -eq 30 -and $f.GetValue($su[0]) -eq 6 -and $f.GetValue($su[29]) -eq 35)
ok 'other regions are not touched by the limit' ((cnt $h) -eq 31)
$tw.SetValue($h,[Enum]::ToObject($tw.FieldType,1))
$c=$cp.Invoke($h,@()); [void]$rem.Invoke($h,@('HI_A01',3,3)); ok 'copies are independent' ((cnt $c) -eq 31 -and (cnt $h) -eq 30)
$ser=$J.GetMethods()|?{$_.Name -eq 'SerializeObject' -and $_.GetParameters().Count -eq 1}|select -First 1
$des=$J.GetMethods()|?{$_.Name -eq 'DeserializeObject' -and !$_.IsGenericMethod -and $_.GetParameters().Count -eq 2 -and $_.GetParameters()[1].ParameterType -eq [type]}|select -First 1
$t=$ser.Invoke($null,[object[]]@($c.PSObject.BaseObject)); $b=$des.Invoke($null,@([string]$t,[type]$HT))
ok 'saving and loading keeps everything' ((cnt $b) -eq 31 -and "$($tw.GetValue($b))" -eq 'East' -and $ser.Invoke($null,[object[]]@($b.PSObject.BaseObject)) -eq $t)
"sample: " + $t.Substring(0,150)
$K=$a.GetType('Downstream.History.HistoryStore'); $S2=$a.GetType('Downstream.History.SlotProgress'); $sf=[Reflection.BindingFlags]'Static,NonPublic,Public'
$keys=@(($K.GetFields($sf)+$S2.GetFields($sf))|?{$_.IsLiteral}|%{$_.GetRawConstantValue()}); $clash=@(foreach($x in $keys){foreach($y in $keys){if($x -ne $y -and $y.StartsWith($x)){"$x/$y"}}})
ok "save keys don't clash ($($keys -join ', '))" ($clash.Count -eq 0)
"failures: $bad"
