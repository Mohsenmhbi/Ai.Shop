# PreToolUse hook: blocks dangerous shell commands before they run.
# Exit code 2 = block the call; stderr is shown to Claude as the reason.

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json
$command = [string]$payload.tool_input.command

if (-not $command) { exit 0 }

$patterns = @(
    'rm -rf', 'rm -fr', 'Remove-Item -Recurse',
    'git push --force', 'git push -f', 'git reset --hard', 'git clean -fd',
    'DROP DATABASE', 'DROP TABLE', 'TRUNCATE TABLE',
    'dotnet ef database drop', 'dotnet ef database update', 'dotnet ef migrations remove',
    'appsettings.Production.json'
)

foreach ($p in $patterns) {
    if ($command.IndexOf($p, [StringComparison]::OrdinalIgnoreCase) -ge 0) {
        [Console]::Error.WriteLine("Blocked by project hook: command contains '$p'. Ask the user to run it manually.")
        exit 2
    }
}

exit 0