@echo off
setlocal EnableExtensions EnableDelayedExpansion
chcp 65001 >nul
if exist "%~dp0FUnlocker.exe" (
  start "" "%~dp0FUnlocker.exe"
  exit /b 0
)
 title FUnlocker - Offline Windows Repair
color 1F
set "LOG=%~dp0WinRE-repair.log"
 echo ============================================================ > "%LOG%"
 echo FUnlocker - Offline Windows Repair >> "%LOG%"
 echo Started: %DATE% %TIME% >> "%LOG%"
 echo ============================================================ >> "%LOG%"
cls
 echo  FUnlocker  ^|  OFFLINE RECOVERY
 echo  -----------------------------------------------
 echo  Searching for installed Windows directories...
set COUNT=0
for %%D in (C D E F G H I J K L M N O P Q R S T U V W Y Z) do (
  if exist "%%D:\Windows\System32\config\SYSTEM" (
    set /a COUNT+=1
    set "FOUND!COUNT!=%%D:"
    echo   !COUNT!^) %%D:\Windows
  )
)
if "%COUNT%"=="0" (
  echo  No Windows installation found on mounted volumes.
  echo  Check BitLocker status and assign a drive letter if needed.
  echo  No installation found. >> "%LOG%"
  goto :END
)
echo.
set /p PICK=Select Windows installation number: 
set "OSDRIVE="
for /l %%N in (1,1,%COUNT%) do if "!PICK!"=="%%N" set "OSDRIVE=!FOUND%%N!"
if not defined OSDRIVE (
 echo Invalid selection.
 goto :END
)
set "OSROOT=%OSDRIVE%\Windows"
echo.
echo Selected: %OSROOT%
echo Selected: %OSROOT%>> "%LOG%"
echo.
echo  [1] Offline SFC - repair protected system files and fonts
echo  [2] Offline DISM - restore component store
echo  [3] Run DISM ScanHealth
echo  [4] Run SFC followed by DISM
echo  [5] Check disk (read-only scan)
echo  [6] Open command prompt
echo  [0] Exit
echo.
set /p ACTION=Choose action: 
if "%ACTION%"=="1" goto :SFC
if "%ACTION%"=="2" goto :DISM
if "%ACTION%"=="3" goto :SCAN
if "%ACTION%"=="4" goto :BOTH
if "%ACTION%"=="5" goto :CHK
if "%ACTION%"=="6" goto :SHELL
if "%ACTION%"=="0" goto :END
goto :END
:SFC
echo Running offline SFC... This can take a while.
sfc /scannow /offbootdir=%OSDRIVE%\ /offwindir=%OSROOT% >> "%LOG%" 2>&1
goto :DONE
:DISM
echo Running offline DISM RestoreHealth...
dism /Image:%OSDRIVE%\ /Cleanup-Image /RestoreHealth >> "%LOG%" 2>&1
goto :DONE
:SCAN
echo Running offline DISM ScanHealth...
dism /Image:%OSDRIVE%\ /Cleanup-Image /ScanHealth >> "%LOG%" 2>&1
goto :DONE
:BOTH
echo Running offline DISM RestoreHealth...
dism /Image:%OSDRIVE%\ /Cleanup-Image /RestoreHealth >> "%LOG%" 2>&1
echo Running offline SFC...
sfc /scannow /offbootdir=%OSDRIVE%\ /offwindir=%OSROOT% >> "%LOG%" 2>&1
goto :DONE
:CHK
echo Read-only disk scan...
chkdsk %OSDRIVE% /scan >> "%LOG%" 2>&1
goto :DONE
:SHELL
cmd.exe
goto :END
:DONE
echo.
echo Operation completed. Review the log:
echo %LOG%
echo.
pause
goto :END
:END
echo.
echo Log: %LOG%
endlocal
