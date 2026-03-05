# Clipboard Saver Installer Script
# Run this from PowerShell to "Install" the app on your system

$AppName = "ClipboardSaver"
$InstallDir = Join-Path $env:LOCALAPPDATA $AppName
$ExeName = "$AppName.exe"
$SourceDir = "c:\Users\yassi\Desktop\Clipboard Saver - windows\ClipboardSaver"
$PublishDir = Join-Path $SourceDir "bin\Release\net8.0-windows\win-x64\publish"

Write-Host "--- Installing Clipboard Saver ---" -ForegroundColor Cyan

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
Copy-Item "$PublishDir\*" $InstallDir -Recurse -Force
if (Test-Path "$SourceDir\app_logo.png") { Copy-Item "$SourceDir\app_logo.png" $InstallDir -Force }

# 3. Create Desktop Shortcut
Write-Host "[3/4] Creating Desktop shortcut..."
$WshShell = New-Object -ComObject WScript.Shell
$ShortcutPath = Join-Path ([Environment]::GetFolderPath("Desktop")) "$AppName.lnk"
$Shortcut = $WshShell.CreateShortcut($ShortcutPath)
$Shortcut.TargetPath = "$InstallDir\$ExeName"
$Shortcut.WorkingDirectory = $InstallDir
$Shortcut.IconLocation = "$InstallDir\$ExeName,0"
$Shortcut.Save()

# 4. Setup Startup
Write-Host "[4/4] Setting up startup entry..."
$StartupFolder = [Environment]::GetFolderPath("Startup")
$StartupShortcutPath = Join-Path $StartupFolder "$AppName.lnk"
$StartupShortcut = $WshShell.CreateShortcut($StartupShortcutPath)
$StartupShortcut.TargetPath = "$InstallDir\$ExeName"
$StartupShortcut.WorkingDirectory = $InstallDir
$StartupShortcut.Save()

Write-Host "`nInstallation Complete!" -ForegroundColor Green
Write-Host "You can now find $AppName on your Desktop and it will start automatically with Windows."
Write-Host "Launch it now: & '$InstallDir\$ExeName'"
