# The linewalker: how long he gets to let go, how a rope goes in, what is forgotten once it is eaten, and where they live.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }

$D=$a.GetType('Downstream.Creatures.Dinner'); function num($n){ $D.GetField($n,$sf).GetRawConstantValue() }
ok 'it stiffens for over half a second first' ((num 'Warning')/40 -gt 0.5)
ok 'a rope with him on it goes in faster than he can climb down, and slowly otherwise' ((num 'Hauling') -gt 2.5 -and (num 'Reeling') -lt 1)
ok 'he has time to stab free, within the 30 steps the game allows' ((num 'Hold') -ge 20 -and (num 'Hold') -lt 30)
ok 'a throw is hard, but not deadly by itself on a wall' ((num 'Throw') -gt 12 -and (num 'Throw') -lt 35)

$after=$D.GetMethod('After',$sf); function after($along,$length,$eaten){ $after.Invoke($null,@([single]$along,[single]$length,[single]$eaten)) }
ok 'he goes up with the rope, and stays the same way from its end' ([Math]::Abs((after 0.5 400 100)-1/3) -lt 0.001)
ok 'he stops at the top, and the very end stays the end' ((after 0.1 400 100) -eq 0 -and (after 1 400 100) -eq 1 -and (after 0.5 20 20) -eq 0)

# An eaten rope is forgotten, and only that one.
$W=$a.GetType('Downstream.History.WallRope'); $isAt=$W.GetMethod('IsAt',$if); $rope=[Activator]::CreateInstance($W,$true)
$W.GetField('Room',$if).SetValue($rope,'DCAN_A02'); $W.GetField('X',$if).SetValue($rope,30); $W.GetField('Y',$if).SetValue($rope,28)
ok 'only the rope in that room and place counts' ($isAt.Invoke($rope,@('DCAN_A02',30,28)) -and -not $isAt.Invoke($rope,@('DCAN_A02',31,28)) -and -not $isAt.Invoke($rope,@('DCAN_B04',30,28)))

$N=$a.GetType('Downstream.Futures.Newcomers'); $homes=$N.GetMethod('Linewalkers',$sf); $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$then=@($homes.Invoke($null,@($false))); $later=@($homes.Invoke($null,@($true)))
ok "there are some in both eras ($($then.Count) and $($later.Count))" ($then.Count -ge 2 -and $later.Count -ge 2)
$missing=@(foreach($r in @($then+$later | Sort-Object -Unique)){ foreach($f in Get-ChildItem "$world/dcan-rooms" | Where-Object { $_.Name -match "^$r(east)?\.txt$" }){ if(-not [IO.File]::ReadAllText($f.FullName).Contains(',5')){ $f.Name } } })
ok "each of their rooms has a den$(if($missing){': not '+($missing -join ', ')})" (-not $missing)
ok 'none live on the mast, which is climbed on ropes' (-not (@($then+$later) -match '_E\d|_X\d'))
"failures: $bad"
