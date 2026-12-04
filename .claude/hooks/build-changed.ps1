# Stop hook: build only projects whose .cs files changed.
# Exit 2 = Claude must keep working and fix the errors shown on stderr.

$payload = [Console]::In.ReadToEnd() | ConvertFrom-Json

# Already continuing because of this hook? Don't loop forever.
if ($payload.stop_hook_active) { exit 0 }

Set-Location $env:CLAUDE_PROJECT_DIR

$changed = @(git diff --name-only HEAD) + @(git ls-files --others --exclude-standard) |
    Where-Object { $_ -like '*.cs' } |
    Sort-Object -Unique

if (-not $changed) { exit 0 }

$projects = foreach ($f in $changed) {
    $full = Resolve-Path $f -ErrorAction SilentlyContinue
    if (-not $full) { continue }               # deleted file

    $dir = Split-Path $full -Parent
    while ($dir -and -not (Get-ChildItem $dir -Filter *.csproj -ErrorAction SilentlyContinue)) {
        $dir = Split-Path $dir -Parent
    }
    if ($dir) { (Get-ChildItem $dir -Filter *.csproj | Select-Object -First 1).FullName }
}
$projects = $projects | Sort-Object -Unique

$failed = $false
foreach ($p in $projects) {
    $out = dotnet build $p --nologo -v q "-clp:ErrorsOnly" 2>&1
    if ($LASTEXITCODE -ne 0) {
        $failed = $true
        [Console]::Error.WriteLine("Build failed: $p")
        $out | Select-Object -Last 30 | ForEach-Object { [Console]::Error.WriteLine($_) }
    }
}

if ($failed) { exit 2 }
exit 0