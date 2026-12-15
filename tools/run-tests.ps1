# Runs the EditMode and/or PlayMode tests from a terminal and prints a summary.
# Needs the Unity Editor closed. With it open, run the tests through the Unity MCP server.
#
#   pwsh tools/run-tests.ps1                  # both suites
#   pwsh tools/run-tests.ps1 -Platform EditMode
#   pwsh tools/run-tests.ps1 -Unity "C:\path\to\Unity.exe"
#
# Exits 0 when every suite run passes, 1 otherwise.
param(
    [ValidateSet("EditMode", "PlayMode", "Both")]
    [string]$Platform = "Both",
    [string]$Unity,
    [string]$OutDir = (Join-Path ([IO.Path]::GetTempPath()) "ruined-king-tests")
)

$project = Split-Path $PSScriptRoot -Parent

function Find-Unity {
    $version = (Select-String -Path (Join-Path $project "ProjectSettings/ProjectVersion.txt") -Pattern '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value.Trim()
    $roots = @()
    $hubSetting = Join-Path $env:APPDATA "UnityHub/secondaryInstallPath.json"
    if (Test-Path $hubSetting) {
        $custom = (Get-Content $hubSetting -Raw | ConvertFrom-Json)
        if ($custom) { $roots += $custom }
    }
    $roots += Join-Path $env:ProgramFiles "Unity/Hub/Editor"
    foreach ($root in $roots) {
        $exe = Join-Path $root "$version/Editor/Unity.exe"
        if (Test-Path $exe) { return $exe }
    }
    throw "Unity $version not found under: $($roots -join ', '). Pass -Unity <path to Unity.exe>."
}

if (-not $Unity) { $Unity = Find-Unity }
function Test-ProjectOpen {
    # An editor with this project open holds Temp/UnityLockfile exclusively.
    $lock = Join-Path $project "Temp/UnityLockfile"
    if (-not (Test-Path $lock)) { return $false }
    try { [IO.File]::Open($lock, 'Open', 'ReadWrite', 'None').Close(); return $false }
    catch [IO.FileNotFoundException], [IO.DirectoryNotFoundException] { return $false }
    catch { return $true }
}

if (Test-ProjectOpen) {
    "A Unity editor has this project open. Close it, or run the tests through the Unity MCP server."
    exit 1
}
New-Item -ItemType Directory -Force $OutDir | Out-Null

$platforms = if ($Platform -eq "Both") { "EditMode", "PlayMode" } else { , $Platform }
$allPassed = $true

foreach ($p in $platforms) {
    $results = Join-Path $OutDir "$p.xml"
    $log = Join-Path $OutDir "$p.log"
    Remove-Item $results -ErrorAction SilentlyContinue

    $timer = [Diagnostics.Stopwatch]::StartNew()
    # Wait on the process, never on its output, so a child process holding the pipe cannot hang the run.
    $proc = Start-Process -FilePath $Unity -PassThru -WindowStyle Hidden -ArgumentList @(
        "-batchmode", "-nographics", "-projectPath", "`"$project`"",
        "-runTests", "-testPlatform", $p,
        "-testResults", "`"$results`"", "-logFile", "`"$log`"")
    $proc.WaitForExit()
    $seconds = [int]$timer.Elapsed.TotalSeconds

    if (-not (Test-Path $results)) {
        $allPassed = $false
        "${p}: no results (exit $($proc.ExitCode), ${seconds}s). Log: $log"
        Select-String -Path $log -Pattern 'error CS\d+' | Select-Object -First 20 | ForEach-Object { "  $($_.Line.Trim())" }
        continue
    }

    [xml]$xml = Get-Content $results
    $run = $xml.'test-run'
    "${p}: $($run.result) total=$($run.total) passed=$($run.passed) failed=$($run.failed) skipped=$($run.skipped) (${seconds}s)"
    foreach ($case in $xml.SelectNodes("//test-case[@result='Failed']")) {
        "  FAILED $($case.fullname)"
        $message = $case.SelectSingleNode("failure/message")
        if ($message) { "    $($message.InnerText.Trim() -replace '\s*\r?\n\s*', ' | ')" }
    }
    if ($run.result -notlike "Passed*") { $allPassed = $false }
}

if ($allPassed) { exit 0 } else { exit 1 }
