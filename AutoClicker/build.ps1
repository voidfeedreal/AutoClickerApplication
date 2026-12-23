# Builds AutoClicker.exe with the C# compiler that ships with Windows.
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /out:"$PSScriptRoot\AutoClicker.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "$PSScriptRoot\AutoClicker.cs"
exit $LASTEXITCODE
