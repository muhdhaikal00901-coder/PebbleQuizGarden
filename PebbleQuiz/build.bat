@echo off
rem Builds the game with the C# compiler that is already part of Windows 10 and 11.
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (echo The C# compiler was not found. Open PebbleQuiz.csproj in Visual Studio instead. & pause & exit /b 1)
if not exist bin mkdir bin
"%CSC%" -nologo -target:winexe -main:PebbleQuiz.Program -out:bin\PebbleQuizGarden.exe @files.rsp
if errorlevel 1 (echo Build failed. The lines above say why. & pause & exit /b 1)
echo Done. Your game is bin\PebbleQuizGarden.exe
pause
