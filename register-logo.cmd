@echo off
REM Register LOBJECTS.dll as COM component
REM This script must be run as Administrator on the Logo ERP server

echo ================================================
echo LogoAdapter - Logo COM Registration Script
echo ================================================
echo.

set DLL_PATH=%~dp0lib\logo\LOBJECTS.dll

if not exist "%DLL_PATH%" (
    echo ERROR: LOBJECTS.dll not found at: %DLL_PATH%
    echo Please ensure the DLL exists in lib\logo\ directory
    exit /b 1
)

echo Registering LOBJECTS.dll...
echo Path: %DLL_PATH%
echo.

REM Use 32-bit regsvr32 (SysWOW64 on 64-bit Windows)
%SystemRoot%\SysWOW64\regsvr32.exe /s "%DLL_PATH%"

if %errorlevel% neq 0 (
    echo.
    echo ERROR: Failed to register LOBJECTS.dll
    echo Error code: %errorlevel%
    echo.
    echo Troubleshooting:
    echo - Ensure you are running as Administrator
    echo - Check if Logo ERP runtime is installed
    echo - Verify the DLL is not corrupted
    exit /b 1
)

echo.
echo SUCCESS: LOBJECTS.dll registered successfully
echo.
echo Next steps:
echo 1. Configure IIS Application Pool (Enable 32-bit Applications = true)
echo 2. Update appsettings.json with Logo credentials
echo 3. Test the API using /api/auth/health endpoint
echo.

exit /b 0
