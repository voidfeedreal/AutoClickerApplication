@echo off
if exist "%~dp0AutoClicker\AutoClicker.exe" (start "" "%~dp0AutoClicker\AutoClicker.exe") else (start "" "%~dp0AutoClicker.exe")
