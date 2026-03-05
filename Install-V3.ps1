# Clipboard Saver V3 Installer Script
# This uses the Native Paste Engine for 100% reliable pasting!

# Fast self-elevation check
if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host "Requesting Administrator privileges..." -ForegroundColor Yellow
    Start-Process PowerShell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`"" -Verb RunAs
    exit
}

$AppName = "ClipboardSaverV3"
$InstallDir = Join-Path $env:LOCALAPPDATA "\Programs\$AppName"
$ExeName = "ClipboardSaverApp.exe"
$SourceDir = "c:\Users\yassi\Desktop\Clipboard Saver - windows\ClipboardSaverV3"
$PublishDir = Join-Path $SourceDir "bin\Release\net8.0-windows\win-x64\publish"

Write-Host "--- Installing Clipboard Saver V3 (Native Paste Engine) ---" -ForegroundColor Cyan

# 1. Build and Publish
Write-Host "[1/4] Building single-file executable..."
Set-Location $SourceDir
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishReadyToRun=true | Out-Null

if (-not (Test-Path $PublishDir\$ExeName)) {
    Write-Error "Build failed. Could not find executable at $PublishDir\$ExeName"
    exit
}

# 2. Setup Install Directory
Write-Host "[2/4] Setting up files at $InstallDir..."
if (-not (Test-Path $InstallDir)) { New-Item -ItemType Directory -Path $InstallDir | Out-Null }

# Ensure no old process is locking the file
Stop-Process -Name "ClipboardSaverApp" -Force -ErrorAction SilentlyContinue | Out-Null
Start-Sleep -Seconds 1

Copy-Item "$PublishDir\*" $InstallDir -Recurse -Force

# 3. Create Desktop Shortcut
Write-Host "[3/4] Creating Desktop shortcut..."
$WshShell = New-Object -ComObject WScript.Shell
$ShortcutPath = Join-Path ([Environment]::GetFolderPath("Desktop")) "Clipboard Saver V3.lnk"
$Shortcut = $WshShell.CreateShortcut($ShortcutPath)
$Shortcut.TargetPath = "$InstallDir\$ExeName"
$Shortcut.WorkingDirectory = $InstallDir
$Shortcut.Save()

# 4. Setup Startup
Write-Host "[4/4] Setting up startup entry..."
$StartupFolder = [Environment]::GetFolderPath("Startup")
$StartupShortcutPath = Join-Path $StartupFolder "Clipboard Saver V3.lnk"
$StartupShortcut = $WshShell.CreateShortcut($StartupShortcutPath)
$StartupShortcut.TargetPath = "$InstallDir\$ExeName"
$StartupShortcut.WorkingDirectory = $InstallDir
$StartupShortcut.Save()

# Register context menu explicitly
Write-Host "[5/5] Registering Context Menu (Paste Here) ..."
& "$InstallDir\$ExeName" "/reg"

Write-Host "`nInstallation Complete!" -ForegroundColor Green
Write-Host "V3 uses native Explorer capabilities (Ctrl+V) making it immune to Windows 11 tab bugs!"
Write-Host "Launch it now using the shortcut on your Desktop."

Write-Host "Press Enter to exit..."
Read-Host
