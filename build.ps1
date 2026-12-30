$ErrorActionPreference='Stop'
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fx\csc.exe" /nologo /target:winexe /win32icon:PrintPDF.ico /platform:x64 /optimize+ /out:PrintPDF.exe "/r:$fx\WPF\PresentationCore.dll" "/r:$fx\WPF\WindowsBase.dll" /r:System.Xaml.dll PrintPDF.cs
if($LASTEXITCODE){throw 'Build failed'}

