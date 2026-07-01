@echo off

REM Set the full path to test.mkv
set "sonarr_episodefile_path=%~dp0..\test.mkv"

REM Run SonarrStreamline.exe from the parent directory
"%~dp0..\release\SonarrStreamline.exe"

echo.
echo SonarrStreamline has finished.
pause