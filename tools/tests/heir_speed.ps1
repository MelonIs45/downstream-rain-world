# The Heir's speed at each amount of food, against the table in the game plan.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
$a=[Reflection.Assembly]::LoadFrom($dll)
$t=$a.GetType('Downstream.Heir.HeirPace'); $S=[Reflection.BindingFlags]'Static,Public,NonPublic'
function pace($p,$q,$st){ $f=$t.GetMethod('Fullness',$S).Invoke($null,@([int]$p,[int]$q,[int]8)); $o=$t.GetMethod('At',$S).Invoke($null,@([single]$f,[bool]$st)); [pscustomobject]@{F=$f;Run=$t.GetField('Run').GetValue($o);Climb=$t.GetField('Climb').GetValue($o);Crawl=$t.GetField('Crawl').GetValue($o)} }
$bad=0
function expect($n,$v,$e){ if([math]::Abs($v-$e) -gt 0.0051){$script:bad++; "FAIL $n got $v want $e"} else {"ok   $n = {0:N3} (want $e)" -f $v} }
"-- gameplan table"
foreach($r in @(@(0,1.0,1.0),@(3,1.28,1.30),@(5,1.47,1.50),@(8,1.75,1.80))){ $x=pace $r[0] 0 $false; expect "$($r[0]) pips run" $x.Run $r[1]; expect "$($r[0]) pips climb" $x.Climb $r[2] }
expect 'full crawl' (pace 8 0 $false).Crawl 1.6
"-- starving"; expect 'empty run' (pace 0 0 $true).Run 0.875; expect 'full run' (pace 8 0 $true).Run 1.27; expect 'full climb' (pace 8 0 $true).Climb 1.1; expect 'full crawl' (pace 8 0 $true).Crawl 1.2
"-- quarters rise steadily, never past full, starving never faster than fed"
$prev=-1; foreach($p in 0..8){foreach($q in 0..3){ $x=pace $p $q $false; $y=pace $p $q $true; if($x.Run -lt $prev){$bad++;"FAIL drop at $p.$q"}; if($x.Run -gt 1.7501){$bad++;"FAIL over max at $p.$q"}; if($y.Run -ge $x.Run -or $y.Climb -ge $x.Climb -or $y.Crawl -ge $x.Crawl){$bad++;"FAIL starving faster at $p.$q"}; $prev=$x.Run }}
"failures: $bad"
