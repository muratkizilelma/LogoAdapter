# LogoAdapter - Deployment Rehberi

Bu dokümantasyon, LogoAdapter'ı farklı Windows Server sunucularına deploy etmek için adım adım rehberdir.

## Ön Hazırlık

### Geliştirme Makinesinde

1. **Projeyi Publish Edin:**
```cmd
cd C:\GitHub\LogoAdapter
dotnet publish -c Release -o .\publish
```

2. **Publish klasörünü zip'leyin veya sunucuya kopyalayın**

## Sunucu Kurulumu

### Adım 1: Gereksinimleri Yükleyin

**IIS Kurulumu:**
```powershell
# PowerShell'i Administrator olarak çalıştırın
Install-WindowsFeature -name Web-Server -IncludeManagementTools
Install-WindowsFeature Web-Asp-Net45
```

**.NET 9.0 Hosting Bundle:**
1. https://dotnet.microsoft.com/download/dotnet/9.0 adresinden "Hosting Bundle" indirin
2. Kurulumu yapın
3. IIS'i restart edin: `iisreset`

### Adım 2: Dosyaları Kopyalayın

```cmd
# Publish dosyalarını sunucuya kopyalayın
xcopy \\dev-machine\share\LogoAdapter\publish C:\inetpub\LogoAdapter\ /E /I /Y

# veya
robocopy \\dev-machine\share\LogoAdapter\publish C:\inetpub\LogoAdapter /E /MIR
```

### Adım 3: Logo Yapılandırması

**Otomatik Yapılandırma (Önerilen):**

```cmd
cd C:\inetpub\LogoAdapter\scripts
setup-logo.cmd
```

Bu script:
- ✅ Logo DLL'ini otomatik bulur
- ✅ COM kaydını yapar  
- ✅ `appsettings.json`'ı günceller

**Manuel Yapılandırma:**

1. Logo DLL yolunu bulun:
```powershell
Get-ChildItem -Path "C:\","D:\" -Filter "LOBJECTS.dll" -Recurse -ErrorAction SilentlyContinue
```

2. COM Kaydı:
```cmd
%SystemRoot%\SysWOW64\regsvr32.exe /s "C:\Program Files (x86)\Logo\LOBJECTS.dll"
```

3. `appsettings.json` düzenleyin:
```json
{
  "Logo": {
    "DllPath": "C:\\Program Files (x86)\\Logo\\LOBJECTS.dll",
    "MaxComUsers": 3,
    "Users": [
      {
        "Server": "YOUR-LOGO-SERVER",
        "FirmNo": "001",
        "Period": "01",
        "User": "logo_user",
        "Password": "secure_password"
      }
    ]
  }
}
```

**⚠️ Güvenlik:** Production'da şifreleri environment variable'da saklayın!

```powershell
[System.Environment]::SetEnvironmentVariable("LOGO_PASSWORD_USER1", "secure_pass", "Machine")
iisreset
```

### Adım 4: IIS Application Pool Oluşturun

**PowerShell ile (Önerilen):**
```powershell
Import-Module WebAdministration

# Application Pool oluştur
New-WebAppPool -Name "LogoAdapterPool"

# 32-bit etkinleştir (ÇOK ÖNEMLİ!)
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name enable32BitAppOnWin64 -Value $true

# Runtime ayarla
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name managedRuntimeVersion -Value "v4.0"

# Identity ayarla
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name processModel.identityType -Value ApplicationPoolIdentity

# Otomatik başlat
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name autoStart -Value $true

# Recycling ayarları
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name recycling.periodicRestart.time -Value "00:00:00"
Set-ItemProperty IIS:\AppPools\LogoAdapterPool -Name recycling.periodicRestart.privateMemory -Value 0
```

**IIS Manager ile (GUI):**
1. IIS Manager açın
2. Application Pools → Add Application Pool
3. Ayarlar:
   - Name: `LogoAdapterPool`
   - .NET CLR Version: `.NET CLR Version v4.0.30319`
   - **Enable 32-bit Applications: `True`** ⚠️
   - Managed Pipeline Mode: `Integrated`

### Adım 5: IIS Web Application Oluşturun

**PowerShell ile:**
```powershell
New-WebApplication -Name "LogoAdapter" `
    -Site "Default Web Site" `
    -PhysicalPath "C:\inetpub\LogoAdapter" `
    -ApplicationPool "LogoAdapterPool"
```

**IIS Manager ile:**
1. Sites → Default Web Site → Add Application
2. Alias: `LogoAdapter`
3. Application Pool: `LogoAdapterPool`
4. Physical Path: `C:\inetpub\LogoAdapter`

### Adım 6: İzinleri Ayarlayın

```powershell
# IIS AppPool kullanıcısına Logo dizinine okuma izni
$logoDllPath = "C:\Program Files (x86)\Logo"
if (Test-Path $logoDllPath) {
    icacls $logoDllPath /grant "IIS AppPool\LogoAdapterPool:(OI)(CI)R" /T
}

# Log klasörüne yazma izni
icacls "C:\inetpub\LogoAdapter\logs" /grant "IIS AppPool\LogoAdapterPool:(OI)(CI)M" /T
```

### Adım 7: Test Edin

```powershell
# Health check
Invoke-WebRequest http://localhost/LogoAdapter/api/auth/health

# Login test
$body = @{
    firmNo = "001"
    period = "01"
    username = "logo_user"
    password = "your_password"
} | ConvertTo-Json

$response = Invoke-WebRequest -Uri "http://localhost/LogoAdapter/api/auth/login" `
    -Method POST `
    -Body $body `
    -ContentType "application/json"

$response.StatusCode  # 200 olmalı
```

## Farklı Sunucu Senaryoları

### Senaryo 1: Logo C:\ Dışında Kurulu

Logo `D:\Logo` gibi farklı bir dizinde:

```json
{
  "Logo": {
    "DllPath": "D:\\Logo\\LOBJECTS.dll"
  }
}
```

```cmd
%SystemRoot%\SysWOW64\regsvr32.exe /s "D:\Logo\LOBJECTS.dll"
```

### Senaryo 2: Multiple Logo Instances

Aynı sunucuda birden fazla Logo versiyonu:

```json
{
  "Logo": {
    "DllPath": "C:\\Logo\\v8.00\\LOBJECTS.dll"
  }
}
```

### Senaryo 3: Clustered Environment

Birden fazla sunucu, load balancer arkasında:

1. Her sunucuda aynı adımları takip edin
2. Logo lisanslarının yeterli olduğundan emin olun
3. `MaxComUsers` ayarını lisans sayısına göre yapılandırın
4. Merkezi log toplama sistemi kurun (Seq, ELK, etc.)

```json
{
  "Logo": {
    "MaxComUsers": 10,
    "ConnectionTimeoutSeconds": 60
  }
}
```

## Güncelleme

Mevcut kurulumu güncellemek için:

```powershell
# 1. IIS'i durdur (opsiyonel, app_offline.htm tercih edilir)
# net stop w3svc

# 2. app_offline.htm ekle (tavsiye edilen)
echo "Site güncellemede..." > C:\inetpub\LogoAdapter\app_offline.htm

# 3. Yeni dosyaları kopyala
robocopy \\dev\share\LogoAdapter\publish C:\inetpub\LogoAdapter /E /XF appsettings*.json

# 4. app_offline.htm'i sil
del C:\inetpub\LogoAdapter\app_offline.htm

# 5. IIS'i başlat (eğer durdurduysan)
# net start w3svc

# 6. Application Pool'u recycle et
Restart-WebAppPool -Name "LogoAdapterPool"
```

## Monitoring ve Bakım

### Log İzleme

```powershell
# Real-time log izleme
Get-Content C:\inetpub\LogoAdapter\logs\logo-adapter-*.log -Wait -Tail 50

# Hata logları
Get-Content C:\inetpub\LogoAdapter\logs\logo-adapter-*.log | Select-String "Error|Fatal"

# Event Viewer
eventvwr.msc → Windows Logs → Application
```

### Performance Counters

```powershell
# IIS Performance
Get-Counter "\Web Service(_Total)\Current Connections"
Get-Counter "\ASP.NET Apps v4.0.30319(__Total__)\Requests/Sec"

# Process monitoring
Get-Process w3wp | Select-Object CPU,WorkingSet,VirtualMemorySize
```

### Health Check Script

```powershell
# health-check.ps1
$url = "http://localhost/LogoAdapter/api/auth/health"
try {
    $response = Invoke-WebRequest $url -UseBasicParsing
    if ($response.StatusCode -eq 200) {
        Write-Host "✓ LogoAdapter çalışıyor" -ForegroundColor Green
        exit 0
    }
} catch {
    Write-Host "✗ LogoAdapter yanıt vermiyor: $_" -ForegroundColor Red
    exit 1
}
```

## Sorun Giderme

### COM Exception
```
System.Runtime.InteropServices.COMException: Class not registered
```

**Çözüm:**
1. COM kaydı yapıldı mı? → `regsvr32 LOBJECTS.dll`
2. App Pool 32-bit mi? → `enable32BitAppOnWin64 = true`
3. Logo runtime yüklü mü?

### DLL Not Found
```
Logo DLL dosyası bulunamadı
```

**Çözüm:**
1. `appsettings.json` → `Logo.DllPath` kontrol edin
2. DLL yolu doğru mu?
3. IIS kullanıcısının okuma izni var mı?

### Connection Timeout
```
Logo semaphore bekleme süresi aşıldı
```

**Çözüm:**
1. `MaxComUsers` artırın
2. `ConnectionTimeoutSeconds` artırın
3. Logo lisans sayısını kontrol edin

### 503 Service Unavailable

**Çözüm:**
1. Application Pool çalışıyor mu?
2. .NET 9.0 Hosting Bundle yüklü mü?
3. Event Viewer'da detaylı hata var mı?

## Checklist

Deployment öncesi kontrol listesi:

- [ ] .NET 9.0 Hosting Bundle yüklü
- [ ] IIS kurulumu tamamlandı
- [ ] Logo DLL yolu bulundu ve doğrulandı
- [ ] COM kaydı yapıldı
- [ ] Application Pool oluşturuldu (32-bit enabled)
- [ ] Web Application oluşturuldu
- [ ] appsettings.json yapılandırıldı
- [ ] Şifreler güvenli şekilde saklandı (env vars)
- [ ] İzinler verildi (Logo dizini, log dizini)
- [ ] Health check testi başarılı
- [ ] Login testi başarılı
- [ ] Firewall kuralları eklendi
- [ ] Monitoring kuruldu
- [ ] Backup stratejisi belirlendi

## Destek

Sorunlar için:
- Logları kontrol edin: `logs/logo-adapter-*.log`
- Event Viewer: Application logs
- GitHub Issues: [Proje linki]
