@echo off
setlocal
pushd "%~dp0"
set "fx=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%fx%\csc.exe" set "fx=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
set opts=/nologo /platform:anycpu /optimize+ /codepage:65001 /r:System.Drawing.dll /r:System.Xaml.dll /r:"%fx%\WPF\WindowsBase.dll" /r:"%fx%\WPF\PresentationFramework.dll" /r:"%fx%\WPF\PresentationCore.dll"
if not exist bin mkdir bin
"%fx%\csc.exe" %opts% /target:winexe /win32icon:scan.ico /resource:Main.xaml,Main.xaml /resource:demo.jpg,demo.jpg /resource:scan.ico,scan.ico /out:bin\GlyphScan.exe Main.cs Language.cs Renderer.cs || exit /b 1
if /i "%1"=="test" (
  "%fx%\csc.exe" %opts% /target:exe /r:bin\GlyphScan.exe /out:bin\Test.exe Test.cs || exit /b 1
  pushd bin
  Test.exe || exit /b 1
  popd
)
popd
