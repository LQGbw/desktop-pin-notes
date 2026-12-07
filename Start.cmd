@echo off
setlocal
set "BUILD=%LOCALAPPDATA%\DesktopNotes\bin"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Windows .NET Framework 4.x compiler was not found.
  echo Please enable or install .NET Framework 4.8, then try again.
  pause
  exit /b 1
)
if not exist "%BUILD%" mkdir "%BUILD%"
"%CSC%" /nologo /target:winexe /win32icon:"%~dp0Assets\Sticky.ico" /optimize+ /codepage:65001 /out:"%BUILD%\Sticky.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Xml.dll "%~dp0DesktopNotes.cs"
if errorlevel 1 (
  echo.
  echo Build failed. If DesktopNotes is running, exit it from the tray and retry.
  pause
  exit /b 1
)
xcopy "%~dp0Assets" "%BUILD%\Assets\" /E /I /Y >nul
start "" "%BUILD%\Sticky.exe"
