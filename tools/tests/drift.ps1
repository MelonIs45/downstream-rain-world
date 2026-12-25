# Drift cells: how far one carries him, how long it takes to fill up, and where they lie.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }

$D=$a.GetType('Downstream.Gear.Drift'); function num($n){ $D.GetField($n,$sf).GetRawConstantValue() }
$ease=$D.GetMethod('Vertical',$sf); $lights=$D.GetMethod('CanLight',$sf); $charged=$D.GetMethod('Charged',$sf)
$full=num 'Full'; $weight=[double](num 'Gravity')
# One tick of a jump, as the game does it: the push while the button is held, then his weight, then the air.
function jump($g,[bool]$cell,[bool]$again){
    $y=0.0; $v=4.5; $push=8.0; $top=0.0
    foreach($t in 1..$full){
        if($cell){ $v=[double]$ease.Invoke($null,@([single]$v)) }
        if($push -gt 0){ $push-=1.5; $v+=($push+1)*0.3 }
        $v=($v-$g)*0.999; $y+=$v; if($y -gt $top){ $top=$y }
        if($again){ if($v -lt 1){ $v=8.0; $push=6.0 } } elseif($y -lt 0){ break }
    }
    $top/20
}
$plain=jump 0.9 $false $false; $light=jump $weight $true $false; $most=jump $weight $true $true
ok "it burns for 8 seconds, and warns him before it goes out" ($full -eq 320 -and (num 'Failing') -ge 40 -and (num 'Failing') -le 80)
ok "a jump goes 3 to 5 times as high ($([Math]::Round($plain,1)) tiles, then $([Math]::Round($light,1)))" ($light/$plain -gt 3 -and $light/$plain -lt 5)
ok "kicking off walls the whole time is worth about two screens, not a whole climb ($([Math]::Round($most)) tiles)" ($most -lt 80)
$v=-25.0; $y=0.0; $t=0; while($v -lt -6.5 -and $t -lt 400){ $v=[double]$ease.Invoke($null,@([single]$v))-$weight; $y-=$v; $t++ }
ok "lit in the middle of a fall, it takes over ten tiles to catch him ($([Math]::Round($y/20)))" ($t -lt 400 -and $y/20 -gt 10 -and $y/20 -lt 38)
$c=[single]0; $t=0; while(-not $lights.Invoke($null,@($c)) -and $t -lt 100000){ $c=$charged.Invoke($null,@($c)); $t++ }
ok "an empty one needs over a minute of sun, and nothing less than full will light ($([Math]::Round($t/40)) s)" ($t/40 -gt 60 -and $t/40 -lt 180 -and -not $lights.Invoke($null,@([single]($full-1))))

$above=$a.GetType('Downstream.Screens.HighTimer').GetMethod('AboveTheClouds',$sf); $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$has=@(Get-ChildItem "$world\*-rooms\*_settings*.txt" | Where-Object { [IO.File]::ReadAllText($_.FullName).Contains('DownstreamDriftCell><') } | ForEach-Object { $_.BaseName })
$heirs=@($has | Where-Object { $_ -match 'heir' }); $rooms=@($has | Where-Object { $_ -notmatch 'heir|down_' } | ForEach-Object { $_ -replace '_settings','' })
ok "there are four, two on each side ($($rooms -join ', '))" ($rooms.Count -eq 4 -and @($rooms | Where-Object { $_ -match 'dwwl|dspr_w' }).Count -eq 2)
ok 'all of them are above the clouds, where they can be filled again' (-not ($rooms | Where-Object { -not $above.Invoke($null,@([string]$_)) }))
ok "the Heir finds none$(if($heirs){': not '+($heirs -join ', ')})" (-not $heirs)
"failures: $bad"
