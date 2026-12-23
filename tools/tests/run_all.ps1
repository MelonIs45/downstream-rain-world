# Runs every test at once, and prints anything that failed. Needs Windows PowerShell:
#   powershell -ExecutionPolicy Bypass -File tools\tests\run_all.ps1
$jobs=Get-ChildItem $PSScriptRoot -Filter *.ps1 | Where-Object { $_.Name -notin 'common.ps1','run_all.ps1' } | ForEach-Object {
    Start-Job -Name $_.BaseName -ArgumentList $_.FullName { param($f) & powershell -NoProfile -ExecutionPolicy Bypass -File $f 2>&1 | ForEach-Object { "$_" } } }
$bad=0
foreach($job in $jobs){
    $lines=@(Receive-Job $job -Wait)
    # No final count means the test itself broke.
    if($lines -contains 'failures: 0'){ "passed  $($job.Name)" } else { $bad++; "FAILED  $($job.Name)"; $lines | Where-Object { $_ -notmatch '^ok ' } | ForEach-Object { "        $_" } }
    Remove-Job $job
}
exit $bad
