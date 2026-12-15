# Sets the Unity MCP package's editor preferences on this machine, as the editor
# connection decision asks: telemetry off, no client config rewrite, stdio, screenshots
# in captures/, and every tool outside core, testing and docs switched off.
# They are EditorPrefs, kept per machine in the registry, so run this once per machine
# with the Unity editor closed. Some keys cannot be set from the package's own window.
#
#   pwsh tools/set-mcp-prefs.ps1
$ErrorActionPreference = 'Stop'
$key = 'HKCU:\Software\Unity Technologies\Unity Editor 5.x'

function Get-PrefName([string]$name) {
    [int64]$h = 5381
    foreach ($b in [Text.Encoding]::UTF8.GetBytes($name)) { $h = (($h * 33) -band [int64]4294967295) -bxor $b }
    return "${name}_h$h"
}
function Set-PrefBool([string]$name, [bool]$value) {
    Set-ItemProperty -Path $key -Name (Get-PrefName $name) -Value ([int]$value) -Type DWord
}
function Set-PrefString([string]$name, [string]$value) {
    $bytes = [Text.Encoding]::UTF8.GetBytes($value) + [byte]0
    Set-ItemProperty -Path $key -Name (Get-PrefName $name) -Value ([byte[]]$bytes) -Type Binary
}

# A running editor may hold these in memory and write over them.
if (Get-Process Unity -ErrorAction SilentlyContinue) { "Unity is running. Close it first."; exit 1 }
# The key exists only once some Unity editor has run on this machine.
if (-not (Test-Path $key)) { New-Item -Path $key | Out-Null }

Set-PrefBool 'MCPForUnity.AutoRegisterEnabled' $false
Set-PrefBool 'MCPForUnity.TelemetryDisabled' $true
Set-PrefBool 'MCPForUnity.UseHttpTransport' $false
Set-PrefBool 'MCPForUnity.AutoStartOnLoad' $false
Set-PrefString 'MCPForUnity_ScreenshotsFolder' 'captures'

$off = 'blender_bridge', 'execute_code', 'generate_audio', 'generate_image', 'generate_model',
       'import_model', 'import_model_file', 'manage_animation', 'manage_probuilder', 'manage_profiler',
       'manage_scriptable_object', 'manage_shader', 'manage_texture', 'manage_ui', 'manage_vfx'
foreach ($tool in $off) { Set-PrefBool "MCPForUnity.ToolEnabled.$tool" $false }

$k = Get-Item $key
$k.Property | Where-Object { $_ -like 'MCPForUnity*' -and $_ -notlike '*Window*' } | Sort-Object | ForEach-Object {
    $v = $k.GetValue($_)
    if ($v -is [byte[]]) { $v = [Text.Encoding]::UTF8.GetString($v).TrimEnd([char]0) }
    "$_ = $v"
}
