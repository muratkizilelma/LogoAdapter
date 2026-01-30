@echo off
REM Logo Adapter - Sunucu Kurulum Scripti
REM Bu script Logo DLL'i bulur, COM kaydı yapar ve yapılandırmayı günceller

echo ========================================
echo Logo Adapter - Sunucu Kurulum
echo ========================================
echo.

REM Admin kontrolü
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [HATA] Bu script Administrator olarak calistirilmalidir!
    echo Sag tiklayin ve "Run as Administrator" secin.
    pause
    exit /b 1
)

REM PowerShell scriptini çalıştır
echo Logo DLL otomatik olarak bulunuyor ve yapilandiriliyor...
echo.

powershell.exe -ExecutionPolicy Bypass -File "%~dp0find-logo-dll.ps1" -RegisterCom

if %errorLevel% neq 0 (
    echo.
    echo [HATA] Kurulum basarisiz!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Kurulum tamamlandi!
echo ========================================
pause
