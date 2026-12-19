@echo off
rem Builds MetricThread.exe with the .NET Framework compiler that ships with Windows (nothing to install).
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /optimize+ /out:"%~dp0MetricThread.exe" /r:System.Windows.Forms.dll /r:System.Drawing.dll "%~dp0src\MetricThread.cs"
