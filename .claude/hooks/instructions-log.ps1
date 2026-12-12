# InstructionsLoaded hook: logs which instruction files load, when, and why.
$payload = [Console]::In.ReadToEnd()
$logFile = Join-Path $env:CLAUDE_PROJECT_DIR '.claude\instructions.log'
Add-Content -Path $logFile -Value ("{0}  {1}" -f (Get-Date -Format 'HH:mm:ss'), $payload)
exit 0