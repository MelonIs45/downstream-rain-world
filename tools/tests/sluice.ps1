# The great sluice: which water level each era gets, how it is written into a room, and that history remembers it.
. "$PSScriptRoot\common.ps1"
foreach($n in 'UnityEngine.CoreModule'){ [void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\$n.dll") }
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$W=$a.GetType('Downstream.Sluice.WaterLevels'); $choose=$W.GetMethod('Choose',$sf); $write=$W.GetMethod('Rewrite',$sf); $read=$W.GetMethod('Read',$sf); $parse=$W.GetMethod('TryParse',$sf)
function lvl($heir,$open){ $choose.Invoke($null,@([bool]$heir,[bool]$open,[int]15,[int]-1,[int]20)) }
ok 'the Forebear finds the usual water' ((lvl $false $false) -eq 15)
ok 'opening it floods both eras' ((lvl $false $true) -eq 20 -and (lvl $true $true) -eq 20)
ok 'left shut, it is dry for the Heir' ((lvl $true $false) -eq -1)
function rw($s,$n){ $write.Invoke($null,@([string]$s,[int]$n)) }
ok 'only the level changes in the line' ((rw '136*38|15|0' 20) -eq '136*38|20|0')
ok 'water can be taken away and added' ((rw '136*38|15|0' -1) -eq '136*38|-1|0' -and (rw '68*38|-1|0' 8) -eq '68*38|8|0' -and (rw '68*38' 8) -eq '68*38|8|0')
ok 'levels are read back' ($read.Invoke($null,@('136*38|15|0')) -eq 15 -and $read.Invoke($null,@('136*38|-1|0')) -eq -1 -and $read.Invoke($null,@('136*38')) -eq -1)
$p=[object[]]@('-1~20',0,0); ok 'levels in settings are read' ($parse.Invoke($null,$p) -and $p[1] -eq -1 -and $p[2] -eq 20)
$find=$W.GetMethod('TryFind',$sf); $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
function found($file){ $q=[object[]]@([string][IO.File]::ReadAllText("$world/$file"),0,0); "$($find.Invoke($null,$q)) $($q[1]) $($q[2])" }
ok 'levels are found in real settings files' ((found 'dslu-rooms/dslu_a02_settings.txt') -eq 'True -1 18' -and (found 'dslu-rooms/dslu_b01_settings.txt') -eq 'True 32 10' -and (found 'dslu-rooms/dslu_a03_settings.txt') -eq 'False -1 -1')
$H=$a.GetType('Downstream.History.ForebearHistory'); $f=$H.GetField('SluiceOpen',$if); $h1=[Activator]::CreateInstance($H,$true); $f.SetValue($h1,$true)
ok 'history keeps it when copied, and it starts shut' ($f.GetValue($H.GetMethod('Copy',$if).Invoke($h1,@())) -and -not $f.GetValue([Activator]::CreateInstance($H,$true)))
"failures: $bad"
