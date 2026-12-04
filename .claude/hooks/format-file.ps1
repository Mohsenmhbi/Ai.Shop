# PostToolUse: format only the edited C# file.
# Whitespace-only + --folder = no MSBuild load, so it's fast even in a huge solution.

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$file = $payload.tool_input.file_path

if (-not $file -or -not $file.EndsWith('.cs')) { exit 0 }
if (-not (Test-Path $file)) { exit 0 }

Set-Location $env:CLAUDE_PROJECT_DIR
$relative = Resolve-Path -Relative $file

dotnet format whitespace --folder --include $relative *> $null

# Silent on success: zero tokens.
exit 0