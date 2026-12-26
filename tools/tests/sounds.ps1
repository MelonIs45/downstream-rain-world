# Background sounds and danger music: every file is one the game has, each place keeps its voice in both eras, and the futures sound different.
. "$PSScriptRoot\common.ps1"
foreach($n in "RainWorld_Data\Managed\UnityEngine.CoreModule.dll","BepInEx\utils\PUBLIC-Assembly-CSharp.dll"){ [void][Reflection.Assembly]::LoadFrom("$g\$n") }
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$assets="$g\RainWorld_Data\StreamingAssets"; $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$have=@{}; Get-ChildItem "$assets\loadedsoundeffects\ambient" -Filter *.ogg | ForEach-Object { $have[$_.Name]=1 }
$missing=@{}; $voices=@{}; $changed=@(); $none=@(); $loud=@(); $seen=@{}
foreach($f in Get-ChildItem "$world/*-rooms/*_settings.txt","$world/gates/*_settings.txt" | Where-Object { $_.Name -notlike 'su_*' -and $_.FullName -notlike '*su-rooms*' }){
    $room=$f.Name -replace '_settings.txt',''; $heard=@()
    foreach($era in '','-downstreamheirwest','-downstreamheireast'){
        $m=[regex]::Matches([IO.File]::ReadAllText(($f.FullName -replace '_settings.txt',"_settings$era.txt")),'OMNI><([^>]+)><[^>]+><[^>]+><([\d.]+)')
        if(-not $m.Count){ $none+="$room$era"; continue }
        foreach($s in $m){ $n=$s.Groups[1].Value; if(-not $have[$n]){ $missing[$n]=1 }; $v=[double]::Parse($s.Groups[2].Value,[Globalization.CultureInfo]::InvariantCulture); if($v -lt 0.15 -or $v -gt 0.5){ $loud+=$room } }
        $heard+=$m[0].Groups[1].Value; $seen["$era"]+=@($m | ForEach-Object { $_.Groups[1].Value })
    }
    if(@($heard | Sort-Object -Unique).Count -ne 1){ $changed+=$room }
}
ok "every room has sound in every era$(if($none){': not '+($none -join ', ')})" (-not $none)
ok "every recording is one of the game's$(if($missing.Count){': not '+($missing.Keys -join ', ')})" (-not $missing.Count)
ok "each place keeps its own voice in both eras$(if($changed){': not '+($changed -join ', ')})" (-not $changed)
ok "volumes are in the game's own range$(if($loud){': not '+($loud -join ', ')})" (-not $loud)
ok 'thunder is only in the east, and winter only in the west' (($seen['-downstreamheireast'] -contains 'AM_RAIN-QuietThunder.ogg') -and ($seen['-downstreamheirwest'] -notcontains 'AM_RAIN-QuietThunder.ogg') -and ($seen['-downstreamheirwest'] -contains 'AM_ENV-WinterHum.ogg') -and ($seen[''] -notcontains 'AM_ENV-WinterHum.ogg'))
$banks=@{}; foreach($r in Get-ChildItem "$world/d*/properties.txt"){ $b=[regex]::Match([IO.File]::ReadAllText($r.FullName),'proceduralMusicBank: (\w+)').Groups[1].Value; $banks[$r.Directory.Name]=$b }
$silent=@($banks.Keys | Where-Object { -not $banks[$_] -or -not (Test-Path "$assets\music\procedural\$($banks[$_]).txt") })
ok "every region has danger music of its own ($(($banks.Keys | Sort-Object | ForEach-Object { "$_ $($banks[$_])" }) -join ', '))" ($banks.Count -ge 6 -and -not $silent -and @($banks.Values | Sort-Object -Unique).Count -eq $banks.Count)
$a=[Reflection.Assembly]::LoadFrom($dll); $songs=[Collections.IDictionary]$a.GetType('Downstream.Screens.ArrivalSongs').GetField('Songs').GetValue($null); $names=@($songs.Values | ForEach-Object { $_.Item1 })
$lost=@($names | Where-Object { -not (Test-Path "$assets\music\songs\$_.mp3") }); $mute=@($banks.Keys | Where-Object { @($songs.Keys) -notcontains $_ })
ok "every region has an arrival song of its own that the game has$(if($lost -or $mute){': not '+(($lost+$mute) -join ', ')})" (-not $lost -and -not $mute -and @($names | Sort-Object -Unique).Count -eq $songs.Count)
"failures: $bad"
