# Logo LOBJECTS.dll Otomatik Bulma ve Yapılandırma Scripti
# Bu script Logo'nun kurulu olduğu yeri bulur ve appsettings.json'ı günceller

param(
    [string]$ConfigPath = "C:\inetpub\LogoAdapter\appsettings.json",
    [switch]$RegisterCom = $false
)

Write-Host "=== Logo DLL Bulucu ===" -ForegroundColor Cyan
Write-Host ""

# Olası Logo kurulum yolları
$logoPaths = @(
    "C:\Program Files (x86)\Logo\LOBJECTS.dll",
    "C:\Program Files\Logo\LOBJECTS.dll",
    "C:\Logo\LOBJECTS.dll",
    "D:\Program Files (x86)\Logo\LOBJECTS.dll",
    "D:\Program Files\Logo\LOBJECTS.dll",
    "D:\Logo\LOBJECTS.dll",
    "E:\Logo\LOBJECTS.dll"
)

# Registry'den Logo yolunu bulmaya çalış
Write-Host "1. Registry'den Logo yolu aranıyor..." -ForegroundColor Yellow
try {
    $regPath = "HKLM:\SOFTWARE\WOW6432Node\Logo\Tiger3"
    if (Test-Path $regPath) {
        $logoInstallPath = (Get-ItemProperty -Path $regPath -Name "InstallPath" -ErrorAction SilentlyContinue).InstallPath
        if ($logoInstallPath) {
            $dllPath = Join-Path $logoInstallPath "LOBJECTS.dll"
            if (Test-Path $dllPath) {
                $logoPaths = @($dllPath) + $logoPaths
                Write-Host "   Registry'den bulundu: $dllPath" -ForegroundColor Green
            }
        }
    }
} catch {
    Write-Host "   Registry okunamadı" -ForegroundColor DarkGray
}

# DLL'i bul
Write-Host ""
Write-Host "2. Logo DLL aranıyor..." -ForegroundColor Yellow
$foundPath = $null

foreach ($path in $logoPaths) {
    Write-Host "   Kontrol ediliyor: $path" -ForegroundColor DarkGray
    if (Test-Path $path) {
        $foundPath = $path
        Write-Host "   ✓ Bulundu: $path" -ForegroundColor Green
        break
    }
}

if (-not $foundPath) {
    Write-Host ""
    Write-Host "❌ Logo DLL bulunamadı!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Lütfen Logo kurulum yolunu manuel olarak belirtin:" -ForegroundColor Yellow
    Write-Host "   appsettings.json -> Logo.DllPath" -ForegroundColor Yellow
    exit 1
}

# appsettings.json'ı güncelle
Write-Host ""
Write-Host "3. Yapılandırma güncelleniyor..." -ForegroundColor Yellow

if (-not (Test-Path $ConfigPath)) {
    Write-Host "   ⚠ appsettings.json bulunamadı: $ConfigPath" -ForegroundColor Yellow
    Write-Host "   Manuel olarak ekleyin: `"DllPath`": `"$foundPath`"" -ForegroundColor Yellow
} else {
    try {
        $config = Get-Content $ConfigPath -Raw | ConvertFrom-Json
        
        if (-not $config.Logo) {
            $config | Add-Member -MemberType NoteProperty -Name "Logo" -Value @{}
        }
        
        $config.Logo.DllPath = $foundPath
        
        $config | ConvertTo-Json -Depth 10 | Set-Content $ConfigPath -Encoding UTF8
        Write-Host "   ✓ appsettings.json güncellendi" -ForegroundColor Green
    } catch {
        Write-Host "   ❌ Hata: $_" -ForegroundColor Red
        exit 1
    }
}

# COM kaydı (opsiyonel)
if ($RegisterCom) {
    Write-Host ""
    Write-Host "4. COM kaydı yapılıyor..." -ForegroundColor Yellow
    
    $regsvr32 = "$env:SystemRoot\SysWOW64\regsvr32.exe"
    
    try {
        $result = & $regsvr32 /s $foundPath
        Write-Host "   ✓ COM kaydı tamamlandı" -ForegroundColor Green
    } catch {
        Write-Host "   ❌ COM kaydı başarısız: $_" -ForegroundColor Red
        Write-Host "   Manuel olarak çalıştırın:" -ForegroundColor Yellow
        Write-Host "   $regsvr32 /s `"$foundPath`"" -ForegroundColor Yellow
    }
}

# Özet
Write-Host ""
Write-Host "=== Özet ===" -ForegroundColor Cyan
Write-Host "Logo DLL      : $foundPath" -ForegroundColor White
Write-Host "Yapılandırma  : $ConfigPath" -ForegroundColor White
Write-Host ""
Write-Host "✓ İşlem tamamlandı!" -ForegroundColor Green
Write-Host ""

# tlbimp.exe için bilgi
Write-Host "ℹ Sonraki Adım: COM Interop oluşturma" -ForegroundColor Cyan
Write-Host "Çalıştırın:" -ForegroundColor Yellow
Write-Host "  tlbimp `"$foundPath`" /out:lib\logo\Interop.LObjects.dll /machine:x86" -ForegroundColor White
Write-Host ""
