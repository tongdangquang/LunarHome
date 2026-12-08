# Dot-source this file:  . .\env.ps1
# Uses the user-local toolchain in .toolchain (no admin rights needed).
$root = $PSScriptRoot
$env:DOTNET_ROOT = "$root\.toolchain\dotnet"
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$env:ANDROID_HOME = "$root\.toolchain\android-sdk"
$env:ANDROID_SDK_ROOT = $env:ANDROID_HOME
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:DOTNET_NOLOGO = "1"
