@echo off

echo "%~dp0..\test.backup.mkv"
copy /Y "%~dp0..\test.backup.mkv" "%~dp0..\test.mkv"
if exist "%~dp0..\test.en.srt" del /F /Q "%~dp0..\test.en.srt"

echo Recreated test files from backup.