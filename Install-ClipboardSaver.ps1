# Install-ClipboardSaver.ps1
# This script installs Clipboard Saver on your system.

$InstallDir = "$env:LOCALAPPDATA\ClipboardSaver"
$ExeName = "ClipboardSaver.exe"
$ShortcutName = "Clipboard Saver.lnk"

Write-Host "--- Installing Clipboard Saver ---" -ForegroundColor Cyan

# 1. Build the application
Write-Host "Building application..." -ForegroundColor Gray
if (!(Test-Path "$PSScriptRoot\ClipboardSaver\ClipboardSaver.csproj")) {
    Write-Error "Project file not found at $PSScriptRoot\ClipboardSaver\ClipboardSaver.csproj"
    exit
}

dotnet publish "$PSScriptRoot\ClipboardSaver\ClipboardSaver.csproj" -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishReadyToRun=true -o "$PSScriptRoot\publish"

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed!"
    exit
}

# 2. Create directory and copy files
if (!(Test-Path $InstallDir)) {
    New-Item -ItemType Directory -Path $InstallDir | Out-Null
}

Write-Host "Deploying to $InstallDir..." -ForegroundColor Gray
Stop-Process -Name "ClipboardSaver" -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
Copy-Item "$PSScriptRoot\publish\*" $InstallDir -Recurse -Force

# 3. Create Start Menu Shortcut
$WshShell = New-Object -ComObject WScript.Shell
$ShortcutPath = "$env:APPDATA\Microsoft\Windows\Start Menu\Programs\$ShortcutName"
$Shortcut = $WshShell.CreateShortcut($ShortcutPath)
$Shortcut.TargetPath = "$InstallDir\$ExeName"
$Shortcut.WorkingDirectory = $InstallDir
$Shortcut.IconLocation = "$InstallDir\$ExeName,0"
$Shortcut.Save()

# 4. Add to Startup (Registry)
$RegPath = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
Set-ItemProperty -Path $RegPath -Name "ClipboardSaver" -Value "`"$InstallDir\$ExeName`""

# 5. Launch the app
Write-Host "Installation complete! Launching Clipboard Saver..." -ForegroundColor Green
Start-Process "$InstallDir\$ExeName"

Write-Host "Done! You can now use your hotkey (default: Ctrl+V) or right-click files to paste as files." -ForegroundColor Cyan
