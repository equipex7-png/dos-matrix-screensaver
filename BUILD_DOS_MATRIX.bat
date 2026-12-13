@echo off
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo ERROR: .NET Framework C# compiler was not found.
  echo Install the .NET Framework 4.x Developer Pack or Visual Studio Build Tools.
  pause
  exit /b 1
)
"%CSC%" /nologo /target:winexe /optimize+ /out:DOS_MATRIX.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll DosMatrix.cs
if errorlevel 1 (
  echo Build failed.
  pause
  exit /b 1
)
copy /y DOS_MATRIX.exe DOS_MATRIX.scr >nul
echo.
echo SUCCESS: DOS_MATRIX.scr created.
echo Right-click the .scr file and choose Install to preview it.
echo.
pause
