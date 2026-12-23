# Cling resin and the rimecoat: how high a grip gets him, what is recorded, where resin lies, and when a buried rimecoat strikes.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }

$R=$a.GetType('Downstream.Gear.Resin'); function num($t,$n){ $t.GetField($n,$sf).GetRawConstantValue() }
$sag=$R.GetMethod('Sag',$sf); $renew=$R.GetMethod('CanRenew',$sf); $hold=num $R 'HoldTime'; $give=num $R 'GiveTime'
$up=0.0; $v=[double](num $R 'LeapSpeed'); while($v -gt 0){ $up+=$v; $v-=0.9 }
ok "a leap carries him 3.5 to 5 tiles ($([Math]::Round($up/20,1)))" ($up/20 -gt 3.5 -and $up/20 -lt 5)
ok 'it holds for 4 to 6 seconds, then slips slowly' ($hold -ge 160 -and $hold -le 240 -and $sag.Invoke($null,@([int]$hold)) -eq 0 -and $sag.Invoke($null,@([int]0)) -gt 4 -and $sag.Invoke($null,@([int]($give/2))) -lt $sag.Invoke($null,@([int]0)))
ok "a fresh grip can't be wasted while the old one holds" (-not $renew.Invoke($null,@([int]$hold)) -and $renew.Invoke($null,@([int]$give)))

$kind=$a.GetType('Downstream.History.ForebearHistory'); $add=$kind.GetMethod('AddResin',$if); $list=$kind.GetField('Resin',$if); $h=[Activator]::CreateInstance($kind,$true)
function put($o,$room,$x,$wall){ [void]$add.Invoke($o,@([string]$room,[int]$x,[int]7,[int]$wall)) }
put $h 'DGUT_A09' 58 1; put $h 'DGUT_A09' 58 -1; $one=@($list.GetValue($h))
ok 'one handhold to a tile, and the newest wins' ($one.Count -eq 1 -and $one[0].GetType().GetField('Wall',$if).GetValue($one[0]) -eq -1)
foreach($i in 1..40){ put $h 'DMID_B02' $i 1 }; $all=@($list.GetValue($h)); $fx=$all[0].GetType().GetField('X',$if)
ok 'each region keeps its 30 newest' ($all.Count -eq 31 -and $fx.GetValue($all[1]) -eq 11 -and $fx.GetValue($all[30]) -eq 40)
$copy=$kind.GetMethod('Copy',$if).Invoke($h,@()); put $h 'DEWL_A02' 3 1
ok 'the copy the Heir gets has them, and stays as it was' (@($list.GetValue($copy)).Count -eq 31 -and @($list.GetValue($h)).Count -eq 32)

# Resin must lie in rooms with ground or a platform under it. check_rooms.py looks at the ground, so only count it here.
$world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$with=@(Get-ChildItem "$world/*-rooms/*_settings.txt" | Where-Object { [IO.File]::ReadAllText($_.FullName).Contains('DownstreamClingResin><') } | ForEach-Object { $_.Name -replace '_settings.txt','' })
ok "resin lies in at least five rooms and three regions ($($with -join ', '))" ($with.Count -ge 5 -and @($with | ForEach-Object { $_.Split('_')[0] } | Sort-Object -Unique).Count -ge 3)

$rules=$a.GetType('Downstream.Creatures.Ambush'); $st=$rules.GetMethod('Strikes',$sf); function strikes($x,$y,$v,$quiet){ $st.Invoke($null,@([single]$x,[single]$y,[single]$v,[bool]$quiet)) }
ok 'it strikes at a walker 5 tiles off, on either side, and not at 7' ((strikes 100 0 4 $false) -and (strikes -100 0 4 $false) -and -not (strikes 140 0 4 $false))
ok 'creeping past or standing still at 3 tiles is safe, but stepping on it is not' (-not (strikes 60 0 2.5 $true) -and -not (strikes 60 0 0 $false) -and (strikes 20 0 2.5 $true))
ok 'jumping over it is safe' (-not (strikes 0 70 8 $false))
ok 'the snow shakes long enough to react, over a quarter of a second' ((num $rules 'Warning') / 40 -gt 0.25)

$N=$a.GetType('Downstream.Futures.Newcomers'); $count=$N.GetMethod('Rimecoats',$sf); $T=$a.GetType('Downstream.History.Tower')
$west=$count.Invoke($null,@([Enum]::ToObject($T,0))); $east=$count.Invoke($null,@([Enum]::ToObject($T,1)))
ok "there are more in the deeper snow ($west west, $east east)" ($west -ge 1 -and $east -gt $west)
$den=(num $N 'RimecoatDen').ToLower(); $missing=@(foreach($r in $den,"${den}east"){ if(-not [IO.File]::ReadAllText("$world/$($r.Split('_')[0])-rooms/$r.txt").Contains(',5')){ $r } })
ok "its room has a den in both futures$(if($missing){': not '+($missing -join ', ')})" (-not $missing)
"failures: $bad"
