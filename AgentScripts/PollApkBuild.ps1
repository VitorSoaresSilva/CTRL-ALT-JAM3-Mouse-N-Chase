$ErrorActionPreference = 'Continue'
$log = "D:\Eduardo\Documents\GitHub\CTRL-ALT-JAM3-Mouse-N-Chase\Logs\Editor.log"
$apk = "D:\Eduardo\Documents\GitHub\CTRL-ALT-JAM3-Mouse-N-Chase\Builds\Android\MouseNChase-debug.apk"

for ($i = 0; $i -lt 120; $i++) {
    Start-Sleep -Seconds 45
    $tail = @(Get-Content $log -Tail 15)
    $last = $tail[-1]
    $exists = Test-Path $apk
    $size = if ($exists) { (Get-Item $apk).Length } else { 0 }
    Write-Output ("[{0}] apk={1} size={2} | {3}" -f (Get-Date -Format HH:mm:ss), $exists, $size, $last)

    if ($exists -and $size -gt 1000000) {
        Write-Output "APK_READY"
        exit 0
    }

    $joined = ($tail -join "`n")
    if ($joined -match 'Build Failed|Building Player failed|Error building Player|result of .Failed') {
        Write-Output "BUILD_FAILED"
        $tail | ForEach-Object { Write-Output $_ }
        exit 2
    }
    if ($joined -match 'result of .Succeeded|Finished building Player|Player build succeeded') {
        Write-Output "BUILD_SUCCESS_SEEN"
        exit 0
    }
    if ($joined -match 'IL2CPP|Gradle|Starting managed') {
        $hint = $tail | Where-Object { $_ -match 'IL2CPP|Gradle|Starting managed' } | Select-Object -Last 1
        Write-Output ("STAGE_HINT: " + $hint)
    }
}

Write-Output "POLL_TIMEOUT"
exit 3
