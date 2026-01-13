@echo off
chcp 65001
setlocal EnableExtensions DisableDelayedExpansion

:main
mono Bin\main.exe
exit /b
