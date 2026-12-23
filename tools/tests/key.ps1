# The key and the deep gate: patterns are steady and varied, copies cover all five, and only the right order opens it.
. "$PSScriptRoot\common.ps1"
$managed="$g\RainWorld_Data\Managed"
foreach($n in 'UnityEngine.CoreModule','Assembly-CSharp-firstpass'){ if(Test-Path "$managed\$n.dll"){ [void][Reflection.Assembly]::LoadFrom("$managed\$n.dll") } }
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$P=$a.GetType('Downstream.Gate.KeyPattern'); $from=$P.GetMethod('From',$sf); $whole=$P.GetMethod('IsWhole',$sf); $sprite=$P.GetMethod('Sprite',$sf)
function pat([int]$n){ ,($from.Invoke($null,@($n))) }
# PowerShell wraps lists, and the mod's own methods want them bare.
function isw($p){ $list=$null; if($null -ne $p){ $list=$p.PSObject.BaseObject }; $whole.Invoke($null,[object[]](,$list)) }
function txt($p){ @($p) -join ' ' }
ok 'a seed always gives the same pattern' ((txt (pat 1234)) -eq (txt (pat 1234)))
$all=0..999|%{ txt (pat $_) }
ok "a thousand seeds give many patterns ($(@($all|Select-Object -Unique).Count))" (@($all|Select-Object -Unique).Count -gt 900)
$counts=@{}; $all|%{ $_ -split ' ' }|%{ $counts[$_]++ }
ok "all six symbols turn up about as often ($(($counts.Keys|sort|%{$counts[$_]}) -join ', '))" ($counts.Count -eq 6 -and ($counts.Values|?{$_ -lt 700 -or $_ -gt 970}).Count -eq 0)
ok 'patterns are five long' ((isw (pat 5)) -and -not (isw (New-Object 'Collections.Generic.List[int]')) -and -not (isw $null))
ok 'six different symbols' (@(0..5|%{$sprite.Invoke($null,@([int]$_))}|Select-Object -Unique).Count -eq 6)
$show=$P.GetField('WornCopies',$sf).GetValue($null)
ok 'three worn copies cover all five places, two or three each' ($show.Count -eq 3 -and @($show|%{$_}|Select-Object -Unique).Count -eq 5 -and @($show|?{$_.Count -lt 2 -or $_.Count -gt 3}).Count -eq 0)
$GA=$a.GetType('Downstream.Gate.GateAttempts'); $enter=$GA.GetMethod('Enter',$if)
$key=[int[]](0,1,2,3,3)
function try5($t,$s,$can){ $r=''; foreach($x in $s){ $r="$($enter.Invoke($t,@([int]$x,[Collections.Generic.IList[int]]$key,[bool]$can)))" }; $r }
$t=[Activator]::CreateInstance($GA,$true)
ok 'the right order opens it, repeats included' ((try5 $t (0,1,2,3) $true) -eq 'Waiting' -and (try5 $t (,3) $true) -eq 'Opened')
$t=[Activator]::CreateInstance($GA,$true)
ok 'two wrong tries, then the right one, still opens it' ((try5 $t (1,0,2,3,3) $true) -eq 'Wrong' -and (try5 $t (5,5,5,5,5) $true) -eq 'Wrong' -and (try5 $t $key $true) -eq 'Opened')
$t=[Activator]::CreateInstance($GA,$true)
[void](try5 $t (5,5,5,5,5) $true); [void](try5 $t (5,5,5,5,5) $true)
ok 'three wrong tries flood it, and then nothing works' ((try5 $t (5,5,5,5,5) $true) -eq 'Flooded' -and (try5 $t $key $true) -eq 'Flooded')
$t=[Activator]::CreateInstance($GA,$true)
ok 'it never opens for the Forebear' ((try5 $t $key $false) -eq 'Wrong')
"failures: $bad"
