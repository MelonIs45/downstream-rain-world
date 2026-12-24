# The routes creatures take: every room has them, for every water level it can have, and the right ones are used.
. "$PSScriptRoot\common.ps1"
foreach($n in 'UnityEngine.CoreModule'){ [void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\$n.dll") }
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$P=$a.GetType('Downstream.Sluice.WaterPaths'); $W=$a.GetType('Downstream.Sluice.WaterLevels')
$change=$P.GetMethod('Change',$sf); $fits=$P.GetMethod('Fits',$sf); $file=$P.GetMethod('FileName',$sf); $find=$W.GetMethod('TryFind',$sf); $read=$W.GetMethod('Read',$sf)
function room($size,$nodes,$maps,$tiles){ [string[]]@('X',$size,'','','','','','','',$nodes,$maps,$tiles) }
function change($r,$level,$copy){ $change.Invoke($null,[object[]]@([string[]]$r,[int]$level,[string[]]$copy)) }

$r=[string[]](room '9*9|-1|0' '20|1|' 'dry' 'walls'); $done=change $r 8 (room '9*9|8|0' '20|2|' 'wet' 'walls')
ok 'the water and the routes change together, in the same lines' ($done -and $r[1] -eq '9*9|8|0' -and $r[9] -eq '20|2|' -and $r[10] -eq 'wet')
$cases=@{ 'made for other walls'=(room '9*9|8|0' '20|2|' 'wet' 'moved'); 'made for another level'=(room '9*9|7|0' '20|2|' 'wet' 'walls'); 'never finished'=(room '9*9|8|0' '0|2|' 'wet' 'walls'); 'missing'=$null }
foreach($c in $cases.Keys){ $r=[string[]](room '9*9|-1|0' '20|1|' 'dry' 'walls'); $done=change $r 8 $cases[$c]; ok "routes $c are not used, and the water still changes" (-not $done -and $r[1] -eq '9*9|8|0' -and $r[10] -eq $null) }

$mod=(Resolve-Path "$PSScriptRoot/../../mod").Path; $n=0; $copies=0; $lost=@(); $known=@{}
foreach($f in @(Get-ChildItem "$mod/world/*-rooms/*.txt")+@(Get-ChildItem "$mod/world/gates/*.txt") | Where-Object { $_.Name -notmatch '_settings' }){
    $l=[IO.File]::ReadAllLines($f.FullName); $n++
    if(-not $fits.Invoke($null,[object[]]@([string[]]$l,[string[]]$l))){ $lost+=$f.BaseName; continue }
    $s="$($f.DirectoryName)/$($f.BaseName)_settings.txt"; $q=[object[]]@([string]$(if(Test-Path $s){[IO.File]::ReadAllText($s)}else{''}),0,0)
    if(-not $find.Invoke($null,$q)){ continue }
    foreach($level in @($q[1],$q[2] | Where-Object { $_ -ne $read.Invoke($null,@([string]$l[1])) })){
        $name=$file.Invoke($null,@([string]$f.BaseName,[int]$level)); $known[(Split-Path $name -Leaf)]=1; $copies++; $c="$mod/$name"
        $t=[string[]]$l.Clone(); if(-not (Test-Path $c) -or -not (change $t $level ([IO.File]::ReadAllLines($c)))){ $lost+="$($f.BaseName) at $level" }
    }
}
ok "all $n rooms and $copies other water levels have routes (if not, run tools/bake_rooms.py): $($lost -join ', ')" ($n -gt 60 -and $copies -gt 10 -and $lost.Count -eq 0)
$extra=@(Get-ChildItem "$mod/world/downstream-water/*.txt" | Where-Object { -not $known[$_.Name] }); ok "no copies are left from levels no longer used: $($extra.Name -join ', ')" ($extra.Count -eq 0)
"failures: $bad"
