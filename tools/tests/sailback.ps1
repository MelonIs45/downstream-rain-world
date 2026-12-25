# The sailback: its numbers, how it finds its way through made-up rooms, and whether the rooms it lives in have enough ledges to pass.
. "$PSScriptRoot\common.ps1"
[void][Reflection.Assembly]::LoadFrom("$g\RainWorld_Data\Managed\UnityEngine.CoreModule.dll")
[void][Reflection.Assembly]::LoadFrom("$g\BepInEx\utils\PUBLIC-Assembly-CSharp.dll")
$a=[Reflection.Assembly]::LoadFrom($dll); $sf=[Reflection.BindingFlags]'Static,Public,NonPublic'; $if=[Reflection.BindingFlags]'Instance,Public,NonPublic'
$script:bad=0; function ok($n,$c){ if($c){"ok   $n"}else{$script:bad++;"FAIL $n"} }
Add-Type @'
public static class Rooms {
  public static bool[][,] Read(string text) {
    var L=text.Replace("\r","").Split('\n'); var s=L[1].Split('|'); var d=s[0].Split('*'); int w=int.Parse(d[0]),h=int.Parse(d[1]),water=s.Length>1?int.Parse(s[1]):-1;
    var t=L[11].Split('|'); var shut=new bool[w,h]; var footing=new bool[w,h];
    for(int x=0;x<w;x++)for(int y=0;y<h;y++){ char c=t[x*h+h-1-y][0]; shut[x,y]=c=='1'||c=='2'||y<=water; footing[x,y]=c=='1'||c=='3'; }
    return new[]{shut,footing}; }
  // Open air inside a border, with a wall across the middle up to a given height.
  public static bool[,] Box(int w,int h,int wall) { var b=new bool[w,h]; for(int x=0;x<w;x++)for(int y=0;y<h;y++) b[x,y]=x==0||y==0||x==w-1||y==h-1||(x==w/2&&y<wall); return b; }
}
'@
$S=$a.GetType('Downstream.Creatures.Soaring'); function num($n){ $S.GetField($n,$sf).GetRawConstantValue() }
$rise=$a.GetType('Downstream.Gear.Glide').GetField('RiseSpeed',$sf).GetRawConstantValue()
ok 'a sail seed is always the quicker way up' ($rise -gt 1.5*(num 'Rise') -and (num 'RiseLaden') -lt (num 'Rise'))
ok 'with a rider it sinks unless the air is rising' ((num 'FlapLaden') -lt 0.5)
ok 'he has well over a second to jump off once it shudders' ((num 'Warning')/40 -ge 1.5)
$most=$S.GetProperty('Furthest',$sf).GetValue($null); ok "one ride lifts him $([Math]::Round($most)) tiles at the very most, which is under two screens" ($most -lt 76)
ok 'it slows down for ledges' ((num 'Skim') -lt (num 'Cruise'))

$T=$a.GetType('Downstream.Creatures.Airways'); $Kind=$a.GetType('Downstream.Creatures.Airways+Column'); $V=$T.GetConstructors($if)[0]; $Spot=$T.GetMethod('Way').GetParameters()[0].ParameterType
function made($shut,$footing,$columns){ $l=[Array]::CreateInstance($Kind,@($columns).Count); $i=0; foreach($one in $columns){ $l.SetValue([Activator]::CreateInstance($Kind,[object[]]$one),$i); $i++ }; ,$V.Invoke(@($shut,$footing,$l)) }
function at($x,$y){ [Activator]::CreateInstance($Spot,@($x,$y)) }
$box=[Rooms]::Box(60,40,20); $air=made $box $box @([pscustomobject]@{v=1} | ForEach-Object { ,@(10,2,16,36) })
$way=$T.GetMethod('Way').Invoke($air,@((at 50 8))); $none=[single]::MaxValue
ok 'it finds its way over a wall' ($way[8,8] -lt $none -and $way[8,8] -gt 45)
ok 'it is nowhere inside the wall' ($way[30,5] -eq $none)
$sealed=[Rooms]::Box(60,40,40); $air2=made $sealed $sealed @([pscustomobject]@{v=1} | ForEach-Object { ,@(10,2,16,36) })
ok 'it knows when there is no way' ($T.GetMethod('Way').Invoke($air2,@((at 50 8)))[8,8] -eq $none)
# Followed one step at a time, it arrives without ever being in the wall.
$p=at 8 8; $through=$false; for($i=0;$i -lt 60 -and -not ($p.x -eq 50 -and $p.y -eq 8);$i++){ $p=$T.GetMethod('Ahead').Invoke($air,@($way,$p,9)); if($box[$p.x,$p.y]){$through=$true} }
ok "it gets there in $i turns" ($p.x -eq 50 -and $p.y -eq 8 -and -not $through)

$N=$a.GetType('Downstream.Futures.Newcomers'); $homes=$N.GetMethod('Sailbacks',$sf); $world=(Resolve-Path "$PSScriptRoot/../../mod/world").Path
$rooms=@(foreach($heir in $false,$true){ foreach($h in $homes.Invoke($null,@($heir))){ $h.Item1 } }) | Sort-Object -Unique
foreach($r in $rooms){
    $file=@(Get-ChildItem "$world\*-rooms\$r.txt")[0].FullName; $text=[IO.File]::ReadAllText($file)
    $columns=@(foreach($m in [regex]::Matches([IO.File]::ReadAllText($file.Replace('.txt','_settings.txt')),'DownstreamUpdraft><([\d.-]+)><([\d.-]+)><([\d.]+)~([\d.]+)')){ $n=1..4 | ForEach-Object { [double]$m.Groups[$_].Value/20 }; ,@([int][Math]::Floor($n[0]),[int][Math]::Floor($n[1]),[int][Math]::Floor($n[0]+$n[2]),[int][Math]::Floor($n[1]+$n[3])) })
    $read=[Rooms]::Read($text); $sky=made $read[0] $read[1] $columns; $reach=@{}
    foreach($one in $sky.Columns){ foreach($l in $T.GetMethod('From').Invoke($sky,@($one,0))){ $reach["$($l.x),$($l.y)"]=$l } }
    $cut=0; if($reach.Count){ $w0=$T.GetMethod('Way').Invoke($sky,@((at $sky.Columns[0].Middle ($sky.Columns[0].Bottom+5)))); foreach($l in $reach.Values){ if($w0[$l.x,$l.y] -eq $none){$cut++} } }
    $easy=0; foreach($one in $sky.Columns){ foreach($l in $T.GetMethod('From').Invoke($sky,@($one,0))){ $y=[Math]::Min([int][Math]::Ceiling($S.GetMethod('Needed',$sf).Invoke($null,@(($l.x-$one.Middle),$l.y))),$one.Top); if($T.GetMethod('Easy').Invoke($sky,@($T.GetMethod('Way').Invoke($sky,@($l)),(at $one.Middle $y),$l))){$easy++} } }
    ok "${r}: $easy of its glides are clear, with no squeezing" ($easy -ge 5)
    ok "${r}: a den, and $($reach.Count) ledges it can pass, none cut off" ($text.Contains(',5') -and $reach.Count -ge 5 -and $cut -eq 0)
}
# The shaft in DEWL_C06 is two tiles wide. It got stuck there once, so it must not try that ledge from any height.
$file=@(Get-ChildItem "$world\*-rooms\DEWL_C06.txt")[0].FullName; $read=[Rooms]::Read([IO.File]::ReadAllText($file)); $sky=made $read[0] $read[1] @([pscustomobject]@{v=1} | ForEach-Object { ,@(98,0,106,101) })
$way=$T.GetMethod('Way').Invoke($sky,@((at 116 38))); $tries=@(foreach($y in 40,60,80,93){ $T.GetMethod('Easy').Invoke($sky,@($way,(at 102 $y),(at 116 38))) })
ok 'it leaves the narrow shaft in DEWL_C06 alone' ($tries -notcontains $true)
"failures: $bad"
