@echo off
setlocal
cd /d "%~dp0"
set "app=HaberturkAnakumandaTicker"
set "vswhere=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%vswhere%" goto :error
set "build="
for /f "usebackq delims=" %%i in (`"%vswhere%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do if not defined build set "build=%%i"
if not defined build goto :error
"%build%" "%app%\%app%.csproj" /nologo /v:minimal /p:Configuration=Debug
if errorlevel 1 goto :error
start "" "%app%\bin\Debug\%app%.exe" --panel-prova
exit /b
:error
echo Panel provasi derlenemedi. Visual Studio ve NuGet paketlerini kontrol edin.
pause
exit /b 1
