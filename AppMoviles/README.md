# AppMoviles - MAUI

## Requisitos rápidos
- .NET SDK `10.0.202` (se fija con `global.json`).
- Workload MAUI instalado.
- Android SDK + Command-line Tools.

## Si falla `sdkmanager.bat` no encontrado (Windows)
Cuando PowerShell muestra que no existe:

`$env:LOCALAPPDATA\Android\Sdk\cmdline-tools\latest\bin\sdkmanager.bat`

usa este helper para localizar la ruta real automáticamente:

```powershell
pwsh -ExecutionPolicy Bypass -File .\scripts\android-sdkmanager-helper.ps1 -List
```

Para instalar paquetes Android:

```powershell
pwsh -ExecutionPolicy Bypass -File .\scripts\android-sdkmanager-helper.ps1 -Packages "platforms;android-36","system-images;android-36;google_apis;x86_64","emulator"
```

Si no encuentra `sdkmanager`:
1. Abre **Visual Studio Installer**.
2. Modifica tu instalación y marca **.NET Multi-platform App UI development**.
3. En componentes individuales, confirma **Android SDK**, **Android SDK Command-line Tools** y **Android Emulator**.
4. Reinicia terminal y repite el comando.
