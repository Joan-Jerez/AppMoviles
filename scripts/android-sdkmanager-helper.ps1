param(
    [switch]$List,
    [string[]]$Packages
)

$ErrorActionPreference = 'Stop'

function Get-SdkManagerPath {
    $candidates = @()

    if ($env:ANDROID_SDK_ROOT) {
        $candidates += (Join-Path $env:ANDROID_SDK_ROOT 'cmdline-tools\\latest\\bin\\sdkmanager.bat')
        $candidates += (Join-Path $env:ANDROID_SDK_ROOT 'cmdline-tools\\bin\\sdkmanager.bat')
        $candidates += (Join-Path $env:ANDROID_SDK_ROOT 'tools\\bin\\sdkmanager.bat')

        $cmdlineToolsRoot = Join-Path $env:ANDROID_SDK_ROOT 'cmdline-tools'
        if (Test-Path $cmdlineToolsRoot) {
            Get-ChildItem -Path $cmdlineToolsRoot -Directory | ForEach-Object {
                $candidates += (Join-Path $_.FullName 'bin\\sdkmanager.bat')
            }
        }
    }

    if ($env:LOCALAPPDATA) {
        $localSdk = Join-Path $env:LOCALAPPDATA 'Android\\Sdk'
        $candidates += (Join-Path $localSdk 'cmdline-tools\\latest\\bin\\sdkmanager.bat')
        $candidates += (Join-Path $localSdk 'cmdline-tools\\bin\\sdkmanager.bat')
        $candidates += (Join-Path $localSdk 'tools\\bin\\sdkmanager.bat')

        $cmdlineToolsRoot = Join-Path $localSdk 'cmdline-tools'
        if (Test-Path $cmdlineToolsRoot) {
            Get-ChildItem -Path $cmdlineToolsRoot -Directory | ForEach-Object {
                $candidates += (Join-Path $_.FullName 'bin\\sdkmanager.bat')
            }
        }
    }

    $candidates += @(
        'C:\\Program Files (x86)\\Android\\android-sdk\\cmdline-tools\\latest\\bin\\sdkmanager.bat',
        'C:\\Program Files (x86)\\Android\\android-sdk\\tools\\bin\\sdkmanager.bat'
    )

    $first = $candidates | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    return $first
}

$sdkManager = Get-SdkManagerPath

if (-not $sdkManager) {
    Write-Host 'No se encontró sdkmanager.bat en rutas comunes.' -ForegroundColor Red
    Write-Host 'Instala/actualiza Android SDK Command-line Tools desde Visual Studio Installer o Android Studio.' -ForegroundColor Yellow
    Write-Host 'Luego define ANDROID_SDK_ROOT apuntando a tu carpeta SDK (ej: C:\\Users\\TU_USUARIO\\AppData\\Local\\Android\\Sdk).' -ForegroundColor Yellow
    exit 1
}

Write-Host "Usando sdkmanager: $sdkManager" -ForegroundColor Green

if ($List) {
    & $sdkManager --list
}

if ($Packages -and $Packages.Count -gt 0) {
    & $sdkManager $Packages
}

if (-not $List -and (-not $Packages -or $Packages.Count -eq 0)) {
    Write-Host 'Sin acciones. Usa -List o -Packages "platforms;android-36","system-images;android-36;google_apis;x86_64","emulator"' -ForegroundColor Cyan
}
