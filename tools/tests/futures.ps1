# The two futures: how long each day is, how cold each room is and how long the Heir lasts in it, which gates fail, and what became of the scavengers.
. "$PSScriptRoot\common.ps1"
foreach($n in 'UnityEngine.CoreModule'){ [void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\$n.dll") }
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$west=[Enum]::ToObject($a.GetType('Downstream.History.Tower'),0); $east=[Enum]::ToObject($a.GetType('Downstream.History.Tower'),1)

$day=$a.GetType('Downstream.Futures.Future').GetMethod('DayLength',$sf)
$dw=$day.Invoke($null,@($west)); $de=$day.Invoke($null,@($east))
ok 'days are longer in the west future and shorter in the east' ($dw -gt 1 -and $dw -lt 1.3 -and $de -lt 1 -and $de -gt 0.6)

$F=$a.GetType('Downstream.Futures.FailedGates').GetMethod('For',$sf)
function failed($t,$open){ (@($F.Invoke($null,@($t,[bool]$open)))|%{$_.GetType().GetField('Gate',$if).GetValue($_)}|sort) -join ',' }
ok 'her lean pulls the canopy gate open after a west ending' ((failed $west $false) -eq 'GATE_DWWL_DCAN')
ok 'the wall falls on the Middens gate after an east ending' ((failed $east $false) -eq 'GATE_DMID_DWWL')
ok 'an open sluice bursts the Gutterlands gate' ((failed $west $true) -eq 'GATE_DGUT_DSLU,GATE_DWWL_DCAN' -and (failed $east $true) -eq 'GATE_DGUT_DSLU,GATE_DMID_DWWL')
# Every room something broke into needs a den for it.
$world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path; $missing=@()
foreach($f in @($F.Invoke($null,@($east,$true)))+@($F.Invoke($null,@($west,$true)))){ foreach($p in $f.GetType().GetField('Prowlers',$if).GetValue($f)){
    $r=$p.Item1.ToLower(); $dens=([regex]::Matches([IO.File]::ReadAllText("$world/$($r.Split('_')[0])-rooms/$r.txt"),',5\b')).Count
    if($dens -lt 1 -or -not $p.Item2){ $missing+=$r } } }
ok "what came through has a den to live in$(if($missing){': not '+($missing -join ', ')})" (-not $missing)

$S=$a.GetType('Downstream.Futures.Settlement'); $St=$a.GetType('Downstream.History.Standing'); $L=[Collections.Generic.List`1].MakeGenericType($St)
function standing($pairs){ $list=[Activator]::CreateInstance($L); foreach($p in $pairs){ $x=[Activator]::CreateInstance($St,$true); $St.GetField('Region',$if).SetValue($x,[string]$p[0]); $St.GetField('Like',$if).SetValue($x,[single]$p[1]); $list.Add($x) }; "$($S.GetMethod('From',$sf).Invoke($null,@(,$list)))" }
ok 'friends leave a town, enemies a ruin, and strangers a camp' ((standing @(,@('DMID',0.6))) -eq 'Town' -and (standing @(,@('DMID',-0.6))) -eq 'Ruin' -and (standing @()) -eq 'Camp' -and (standing @(,@('DMID',0.1))) -eq 'Camp')
ok 'the Middens count before everywhere else' ((standing @(@('',-0.9),@('DMID',0.6))) -eq 'Town' -and (standing @(@('',-0.9),@('SU',0.6))) -eq 'Ruin')
$kinds=$a.GetType('Downstream.Futures.Settled'); $lit=$S.GetMethod('Lit',$sf); $pop=$S.GetMethod('Scavengers',$sf)
function lit($k,$r){ $lit.Invoke($null,@([Enum]::Parse($kinds,$k),[int]$r)) }; function pop($k,$n){ $pop.Invoke($null,@([Enum]::Parse($kinds,$k),[int]$n)) }
ok 'more lanterns the better they did' ((lit 'Ruin' 0) -and -not (lit 'Ruin' 1) -and (lit 'Camp' 1) -and -not (lit 'Camp' 2) -and (lit 'Town' 2))
ok 'a town is busy and a ruin never quite empty' ((pop 'Town' 2) -eq 3 -and (pop 'Camp' 7) -eq 7 -and (pop 'Ruin' 7) -eq 4 -and (pop 'Ruin' 1) -eq 1)

# How cold each room says it is.
function cold($room,$era){ $m=[regex]::Match([IO.File]::ReadAllText("$world/$($room.Split('_')[0])-rooms/$($room)_settings$era.txt"),'DownstreamCold><0><0><([\d.]+)'); if($m.Success){[double]::Parse($m.Groups[1].Value,[Globalization.CultureInfo]::InvariantCulture)}else{0} }
$w='-downstreamheirwest'; $e='-downstreamheireast'
ok 'the west side freezes, harder in the east future' ((cold 'dmid_a02' $w) -gt 0 -and (cold 'dwwl_b01' $w) -gt 0 -and (cold 'dmid_a02' $e) -gt (cold 'dmid_a02' $w) -and (cold 'dwwl_b01' $e) -gt (cold 'dwwl_b01' $w))
ok 'it never freezes for the Forebear, underground, in shelters or in the lowlands' (-not ((cold 'dmid_a02' ''),(cold 'dmid_a03' $e),(cold 'dmid_c01' $e),(cold 'dmid_s01' $e),(cold 'dgut_a01' $e),(cold 'dslu_b01' $w),(cold 'dewl_b01' $e)|?{$_ -ne 0}))

# The game's own sum for how fast a slugcat freezes, with ours on top. Checked against Creature.HypothermiaUpdate in the game's code.
function il([double]$x,[double]$y,[double]$v){ [Math]::Max(0.0,[Math]::Min(1.0,($v-$x)/($y-$x))) }
function lasts([double]$from,[int]$cycle,[double]$scale){
    $h=0.0; $t=[int]($from*$cycle)+1; $began=$t; $mass=il 50 -10 0.7; $hard=$cycle+32000; $numb=0
    # Ten ticks at a time is close enough, and much sooner.
    while($h -lt 2 -and $t -lt $began+80000){
        $gain=0.00005*(il ($cycle*0.1) ($cycle*0.95) $t)+0.0016*(il 0 $hard $t)+0.6/(9100-3750*(il 0 ($cycle+4300) $t))+0.6/8200
        $gain=$gain*(il -0.5 1 ([Math]::Min(1.0,$t/$cycle)))*$mass
        if($h -gt 1.5){$gain*=2.3}elseif($h -gt 0.8){$gain*=0.5}
        $h+=[Math]::Min(0.0055,$gain)*$scale*10; $t+=10
        if(-not $numb -and $h -ge 0.8){$numb=($t-$began)/40}
    }
    [pscustomobject]@{Numb=[int]$numb; Dead=[int](($t-$began)/40)}
}
# A middling day of ten minutes, before each future changes it.
$west0=lasts 0 (24000*$dw) (cold 'dmid_a02' $w); $east0=lasts 0 (24000*$de) (cold 'dmid_a02' $e)
$westEnd=lasts 1 (24000*$dw) (cold 'dmid_a02' $w); $eastEnd=lasts 1 (24000*$de) (cold 'dmid_a02' $e)
"     from waking: west numb after $($west0.Numb) s and dead after $($west0.Dead) s; east $($east0.Numb) s and $($east0.Dead) s"
"     once the cycle is over: west dead after $($westEnd.Dead) s, east $($eastEnd.Dead) s"
ok 'there is time to cross a few rooms before he goes numb' ($west0.Numb -ge 240 -and $east0.Numb -ge 180)
ok 'nobody can stay out all day without warming up' ($west0.Dead -lt 24000*$dw/40*1.25 -and $east0.Dead -lt 24000*$de/40)
ok 'being out after the end kills, a little slower than rain would' ($westEnd.Dead -lt 240 -and $eastEnd.Dead -lt 150 -and $eastEnd.Dead -gt 30)

# Whichever side costs the Forebear more on his way up should cost the Heir less, and the other way about.
# The spires' gates are the exception: whichever he starts in, that is his first, and it must cost 1 both ways.
$costs=$a.GetType('Downstream.Gate.HeirGates').GetField('Costs',$sf).GetValue($null); $odd=@()
foreach($line in Get-Content "$world/../modify/world/gates/locks.txt"){ $p=$line.Replace('[ADD]','') -split ' : '; if(-not $costs.ContainsKey($p[0])){ $odd+=$p[0]; continue }
    $his=$costs[$p[0]]; if($p[0] -match 'DSPR'){ if($his.Item1 -ne '1' -or $his.Item2 -ne '1'){ $odd+=$p[0] }; continue }
    if([Math]::Sign([int]$p[1]-[int]$p[2]) -ne -[Math]::Sign([int]$his.Item1-[int]$his.Item2)){ $odd+=$p[0] } }
ok "every gate is dear one way for the Forebear and the other way for the Heir$(if($odd){': not '+($odd -join ', ')})" (-not $odd)
# The map has to know which side of each gate a region is on. The game's file says so with SWAPMAPSYMBOL.
$from=$a.GetType('Downstream.Gate.HeirGates').GetMethod('From',$sf); $wrong=@()
foreach($line in Get-Content "$world/../modify/world/gates/locks.txt"){ $p=$line.Replace('[ADD]','') -split ' : '; $n=$p[0].Split('_'); $his=$costs[$p[0]]
    if($p.Count -gt 3){ $left=$n[2]; $right=$n[1] }else{ $left=$n[1]; $right=$n[2] }
    if($from.Invoke($null,@([string]$left,[string]$p[0])) -ne $his.Item1 -or $from.Invoke($null,@([string]$right,[string]$p[0])) -ne $his.Item2){ $wrong+=$p[0] } }
ok "the Heir's map shows what each gate asks from the side he is on$(if($wrong){': not '+($wrong -join ', ')})" (-not $wrong)
ok "other regions' gates are left alone" ($null -eq $from.Invoke($null,@('SU','GATE_SU_HI')))
"failures: $bad"
