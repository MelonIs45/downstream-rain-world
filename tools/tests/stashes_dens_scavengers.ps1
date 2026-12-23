# Stash, lizard den and scavenger records.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$s\common\Rain World\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
$J=[Reflection.Assembly]::LoadFrom("$s\workshop\content\312520\2933196558\newest\plugins\Newtonsoft.Json.dll").GetType('Newtonsoft.Json.JsonConvert')
$a=[Reflection.Assembly]::LoadFrom($dll)
$HT=$a.GetType('Downstream.History.ForebearHistory');$bf=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
function call($o,$m,$v){ ,$HT.GetMethod($m,$bf).Invoke($o,[object[]]$v) }
$h=[Activator]::CreateInstance($HT,$true)
$items=[string[]](1..20|%{"ID.-1.$_<oA>Rock<oA>DGUT_S01.22.16.-1"})
call $h 'SetStash' @([string]'DGUT_S01',$items)|Out-Null; call $h 'SetStash' @([string]'dgut_s01',[string[]]$items[0..14])|Out-Null
ok 'one stash per shelter, 12 items at most' ($h.Stashes.Count -eq 1 -and $h.Stashes[0].Items.Count -eq 12)
call $h 'SetStash' @([string]'DWWL_S01',[string[]]@($items[0]))|Out-Null; call $h 'SetStash' @([string]'DGUT_S01',[string[]]@())|Out-Null
ok 'emptying a shelter forgets its stash' ($h.Stashes.Count -eq 1 -and $h.Stashes[0].Room -eq 'DWWL_S01')
call $h 'AddLizardKill' @([string]'DGUT_A02',[int]2)|Out-Null; ok 'half a den is not wiped out' (-not (call $h 'IsWipedOut' @([string]'DGUT_A02')))
call $h 'AddLizardKill' @([string]'dgut_a02',[int]2)|Out-Null; ok 'the whole den is' ((call $h 'IsWipedOut' @([string]'DGUT_A02')) -and -not (call $h 'IsWipedOut' @([string]'DGUT_A03')))
$ST=$a.GetType('Downstream.History.Standing'); $x=[Activator]::CreateInstance($ST,$true); $ST.GetField('Region').SetValue($x,'DGUT'); $ST.GetField('Like').SetValue($x,[single]-0.4); $h.Scavengers.Add($x)
$ser=$J.GetMethods()|?{$_.Name -eq 'SerializeObject' -and $_.GetParameters().Count -eq 1}|select -First 1
$des=$J.GetMethods()|?{$_.Name -eq 'DeserializeObject' -and !$_.IsGenericMethod -and $_.GetParameters().Count -eq 2 -and $_.GetParameters()[1].ParameterType -eq [type]}|select -First 1
$c=$HT.GetMethod('Copy',$bf).Invoke($h,@()); $t=$ser.Invoke($null,[object[]]@($h.PSObject.BaseObject)); ok 'copies have everything' ($ser.Invoke($null,[object[]]@($c.PSObject.BaseObject)) -eq $t)
$h.Stashes[0].Items.Clear(); $h.Dens.Clear(); $h.Scavengers.Clear(); ok 'and share nothing' ($c.Stashes[0].Items.Count -eq 1 -and $c.Dens[0].Killed -eq 2 -and $c.Scavengers.Count -eq 1)
$b=$des.Invoke($null,@([string]$t,[type]$HT)); ok 'saving and loading keeps everything' ($ser.Invoke($null,[object[]]@($b.PSObject.BaseObject)) -eq $t)
$old=$des.Invoke($null,@('{"Version":1,"Tower":1,"Spears":[],"Ropes":[]}',[type]$HT)); ok 'histories from 0.4.0 still load' ($old.Stashes.Count -eq 0 -and $old.Dens.Count -eq 0 -and $old.Scavengers.Count -eq 0)
"failures: $bad"
