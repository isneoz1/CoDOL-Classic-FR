@echo off
rem Fabrique CoDOL-Classic-FR.exe avec le compilateur C# fourni dans Windows.
rem Il faut placer CoDOL-Classic-FR.zip dans ce dossier.
cd /d "%~dp0"
set NET=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
if not exist CoDOL-Classic-FR.zip (
  echo Placez CoDOL-Classic-FR.zip dans ce dossier, puis recommencez.
  pause
  exit /b 1
)
"%NET%\csc.exe" /nologo /codepage:65001 /optimize+ /debug- /target:winexe /out:CoDOL-Classic-FR.exe /win32icon:icone.ico /win32manifest:app.manifest /lib:"%NET%\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /resource:CoDOL-Classic-FR.zip,francais.zip /resource:Fenetre.xaml,Fenetre.xaml Coeur.cs Programme.cs
if errorlevel 1 (echo La fabrication a echoue.) else (echo CoDOL-Classic-FR.exe est pret.)
pause
