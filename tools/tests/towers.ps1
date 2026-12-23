# The two towers: which one a lamp belongs to, and where that starts the Heir.
. "$PSScriptRoot\common.ps1"
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
$R=$a.GetType('Downstream.Towers.TowerRooms'); $TW=$a.GetType('Downstream.History.Tower'); $at=$R.GetMethod('At',$sf); $start=$R.GetMethod('Start',$sf)
function side($room){ "$($at.Invoke($null,@([string]$room)))" }
function den($d,$t){ $start.Invoke($null,@([string]$d,[Enum]::Parse($TW,$t))) }
ok 'each lamp knows its side' ((side 'DWWL_T01') -eq 'West' -and (side 'DEWL_T01') -eq 'East' -and (side 'dewl_t01') -eq 'East')
ok 'a west history starts him in the west tower' ((den 'DWWL_T01' 'West') -eq 'DWWL_T01')
ok 'an east history starts him in the east tower' ((den 'DWWL_T01' 'East') -eq 'DEWL_T01')
ok 'once he has slept somewhere, he wakes there' ((den 'DGUT_S01' 'East') -eq 'DGUT_S01' -and (den 'DWWL_S01' 'East') -eq 'DWWL_S01')
$mod=(Resolve-Path "$PSScriptRoot/../../mod").Path; $west=$R.GetField('West',$sf).GetRawConstantValue(); $east=$R.GetField('East',$sf).GetRawConstantValue()
ok 'heir.json starts him in the west tower' ((Get-Content "$mod/slugbase/heir.json" -Raw | ConvertFrom-Json).features.start_room -eq $west)
$both=@($west,$east)|?{ $f=$_.ToLower(); $s="$mod/world/$($f.Split('_')[0])-rooms/$($f)_settings"; @("$s.txt","$s-downstreamheirwest.txt","$s-downstreamheireast.txt")|?{ -not ((Test-Path $_) -and ((Get-Content $_ -Raw) -match 'DownstreamBeacon') -and ((Get-Content $_ -Raw) -match 'DownstreamKeyPainting')) } }
ok 'both towers have a lamp and the painted key, in every era' (@($both).Count -eq 0)
"failures: $bad"
