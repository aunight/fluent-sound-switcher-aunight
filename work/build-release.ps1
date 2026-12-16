# Build the installer into outputs\. Publishing is separate:
#   powershell -ExecutionPolicy Bypass -File work\publish-release.ps1
$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
function Run([string]$label,[scriptblock]$command){
  Write-Host "== $label"
  & $command
  if($LASTEXITCODE -ne 0){throw "$label failed with exit code $LASTEXITCODE"}
}
$env:FSS_RELEASE_URL='https://github.com/aunight/fluent-sound-switcher-aunight/releases'
if(-not (Test-Path 'work\build-tools\node_modules')){Run 'npm ci' {npm ci --prefix work/build-tools}}
New-Item outputs\release-20261104 -ItemType Directory -Force | Out-Null
Run 'patch UI' {node work/update-current-ui.cjs work/fluent-before-session-order-20261101.exe outputs/release-20261104/fluent-sound-switcher.exe}
Run 'patch update endpoint' {node work/patch-update-endpoint.cjs outputs/release-20261104/fluent-sound-switcher.exe}
$csc='C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$helperSources=@('FluentAppMeter','FluentGlass','FluentProcessPeak','FluentInputPeak','FluentAppIcons','FluentDeviceSettings','FluentAsioInfo','FluentAbletonMeter','FluentReleaseCheck') | ForEach-Object {"$PWD\work\$_.cs"}
Run 'compile helper' {& $csc /nologo /target:winexe /platform:x64 /main:FluentAppMeter /reference:System.Web.Extensions.dll /reference:System.Drawing.dll /reference:System.Xml.dll "/out:$PWD\outputs\release-20261104\FluentAppMeter.exe" $helperSources}
Run 'compile launcher' {& $csc /nologo /target:winexe /platform:x64 /reference:System.Windows.Forms.dll "/out:$PWD\outputs\release-20261104\FluentSoundSwitcher.exe" "$PWD\work\FluentLauncher.cs"}
Copy-Item LICENSE outputs\release-20261104\LICENSE.txt -Force
$iscc=@('work\inno-compiler\ISCC.exe','..\inno-compiler\ISCC.exe','C:\Program Files (x86)\Inno Setup 6\ISCC.exe') | Where-Object {Test-Path $_} | Select-Object -First 1
if(-not $iscc){throw 'ISCC.exe not found (Inno Setup 6)'}
Run 'build installer' {& $iscc work\FluentSoundSwitcher.iss}
$installer=Get-ChildItem outputs\FluentSoundSwitcher-*-Setup-x64.exe | Sort-Object LastWriteTime -Descending | Select-Object -First 1
Write-Host "Installer: $($installer.FullName)"
Write-Host "SHA256: $((Get-FileHash $installer.FullName -Algorithm SHA256).Hash.ToLowerInvariant())"
