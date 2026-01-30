# LogoAdapter - Kurulum Kılavuzu

## Gereksinimler

- Windows Server (Logo ERP kurulu olmalı)
- IIS 10.0 veya üzeri
- .NET 9.0 Runtime
- Logo ERP aktif lisans
- LOBJECTS.dll (Logo COM bileşeni)

## Adım Adım Kurulum

### 1. COM Interop Oluşturma (İlk Kurulum)

Logo'nun LOBJECTS.dll'sinden .NET interop assembly oluşturun:

```cmd
cd C:\GitHub\LogoAdapter
"%ProgramFiles(x86)%\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\tlbimp.exe" lib\logo\LOBJECTS.dll /out:lib\logo\Interop.LObjects.dll /machine:x86
```

**Not:** tlbimp.exe Windows SDK ile gelir. Eğer yoksa Visual Studio Developer Command Prompt kullanın.

Interop oluşturulduktan sonra, `LogoAdapter.Api.csproj` dosyasına ekleyin:

```xml
<ItemGroup>
  <Reference Include="Interop.LObjects">
    <HintPath>lib\logo\Interop.LObjects.dll</HintPath>
    <Private>true</Private>
  </Reference>
</ItemGroup>
```

### 2. Logo COM Kaydı ve Yapılandırma

**Otomatik Kurulum (Önerilen):**

Administrator olarak çalıştırın:

```cmd
scripts\setup-logo.cmd
```

Bu script:
- Logo'nun kurulu olduğu yeri otomatik bulur
- COM kaydını yapar
- `appsettings.json` dosyasını DLL yolu ile günceller

**Manuel Kurulum:**

Eğer otomatik script çalışmazsa:

```cmd
# 1. Logo DLL yolunu bulun
dir "C:\Program Files (x86)\Logo\LOBJECTS.dll"

# 2. COM kaydı yapın
%SystemRoot%\SysWOW64\regsvr32.exe /s "C:\Program Files (x86)\Logo\LOBJECTS.dll"

# 3. appsettings.json'da DllPath'i güncelleyin
```

### 3. Yapılandırma

`appsettings.json` dosyasını düzenleyin:

```json
{
  "Logo": {
    "DllPath": "C:\\Program Files (x86)\\Logo\\LOBJECTS.dll",
    "MaxComUsers": 3,
    "ConnectionTimeoutSeconds": 30,
    "Users": [
      {
        "Server": "YOUR-LOGO-SERVER",
        "FirmNo": "001",
        "Period": "01",
        "User": "your_logo_user",
        "Password": "your_logo_password"
      }
    ]
  }
}
```

**Önemli Notlar:**
- `DllPath`: LOBJECTS.dll'in sunucudaki tam yolu. Her sunucuda farklı olabilir.
- JSON'da backslash `\\` olarak yazılmalıdır (escape character)
- **Güvenlik:** Production'da şifreleri environment variable veya Azure Key Vault'ta saklayın.

**Logo DLL Yolunu Otomatik Bulma (Opsiyonel):**

Logo kurulum yolunu otomatik bulmak için PowerShell scriptini kullanın:

```powershell
# find-logo-dll.ps1
$logoPaths = @(
    "C:\Program Files (x86)\Logo\LOBJECTS.dll",
    "C:\Program Files\Logo\LOBJECTS.dll",
    "C:\Logo\LOBJECTS.dll",
    "D:\Program Files (x86)\Logo\LOBJECTS.dll"
)

foreach ($path in $logoPaths) {
    if (Test-Path $path) {
        Write-Host "Logo DLL bulundu: $path" -ForegroundColor Green
        
        # appsettings.json'a yaz
        $configPath = "C:\inetpub\LogoAdapter\appsettings.json"
        $config = Get-Content $configPath | ConvertFrom-Json
        $config.Logo.DllPath = $path
        $config | ConvertTo-Json -Depth 10 | Set-Content $configPath
        
        Write-Host "appsettings.json güncellendi" -ForegroundColor Green
        exit 0
    }
}

Write-Host "Logo DLL bulunamadı!" -ForegroundColor Red
exit 1
```

**Environment Variable ile Yapılandırma (Production Önerisi):**

Sunucu bazında farklı yollar için environment variable kullanın:

```powershell
# System environment variable oluşturun
[System.Environment]::SetEnvironmentVariable("LOGO_DLL_PATH", "C:\Program Files (x86)\Logo\LOBJECTS.dll", "Machine")

# IIS'i restart edin
iisreset
```

`appsettings.json` içinde environment variable kullanımı:

```json
{
  "Logo": {
    "DllPath": "%LOGO_DLL_PATH%"
  }
}
```

veya doğrudan Program.cs'te:

```csharp
var logoDllPath = Environment.GetEnvironmentVariable("LOGO_DLL_PATH") 
                  ?? builder.Configuration["Logo:DllPath"];
```

### 4. Publish

```cmd
dotnet publish -c Release -o C:\inetpub\LogoAdapter
```

### 5. IIS Yapılandırması

#### Application Pool Oluştur

1. IIS Manager açın
2. Application Pools → Add Application Pool
3. İsim: `LogoAdapterPool`
4. .NET CLR Version: `.NET CLR Version v4.0.30319`
5. **Enable 32-bit Applications = true** ✅
6. Identity: `ApplicationPoolIdentity` (Logo erişimi varsa)

#### Web Application Oluştur

1. Sites → Default Web Site → Add Application
2. Alias: `LogoAdapter`
3. Application Pool: `LogoAdapterPool`
4. Physical Path: `C:\inetpub\LogoAdapter`

### 6. Firewall ve Güvenlik

```powershell
# Sadece internal network erişimi
New-NetFirewallRule -DisplayName "LogoAdapter API" -Direction Inbound -LocalPort 80,443 -Protocol TCP -Action Allow -RemoteAddress 10.0.0.0/8
```

### 7. Test

```powershell
# Health check
Invoke-WebRequest http://localhost/LogoAdapter/api/auth/health

# Login test
$body = @{
    firmNo = "001"
    period = "01"
    username = "logo_user"
    password = "logo_pass"
} | ConvertTo-Json

Invoke-WebRequest -Uri http://localhost/LogoAdapter/api/auth/login -Method POST -Body $body -ContentType "application/json"
```

## Sorun Giderme

### COM Exception

**Hata:** `System.Runtime.InteropServices.COMException`

**Çözüm:**
- LOBJECTS.dll kayıtlı mı? → `regsvr32 /s LOBJECTS.dll`
- App Pool 32-bit mi? → Enable 32-bit Applications = true
- Logo ERP runtime yüklü mü?

### Timeout

**Hata:** `Logo semaphore bekleme süresi aşıldı`

**Çözüm:**
- `appsettings.json` → `ConnectionTimeoutSeconds` artırın
- `MaxComUsers` sayısını Logo lisansına göre ayarlayın

### 401 Unauthorized

**Hata:** `Logo oturum açma başarısız`

**Çözüm:**
- Logo kullanıcı adı/şifre doğru mu?
- Logo kullanıcısı ilgili firmaya erişimi var mı?
- Logo lisansı aktif mi?

## Log İzleme

```powershell
# File logs
Get-Content -Wait C:\inetpub\LogoAdapter\logs\logo-adapter-*.log

# Event Viewer
eventvwr.msc → Application
```

## Güncelleme

```cmd
# Servisi durdur
net stop w3svc

# Yeni sürümü publish et
dotnet publish -c Release -o C:\inetpub\LogoAdapter

# Servisi başlat
net start w3svc
```

## Production Checklist

### Kurulum Öncesi
- [ ] .NET 9.0 Hosting Bundle yüklü
- [ ] IIS kurulumu tamamlandı
- [ ] Logo ERP sunucuda yüklü

### Logo Yapılandırması
- [ ] `scripts\setup-logo.cmd` çalıştırıldı (veya manuel yapılandırma)
- [ ] LOBJECTS.dll yolu doğru (`appsettings.json -> Logo.DllPath`)
- [ ] COM kaydı yapıldı (`regsvr32`)
- [ ] DLL dosyasına okuma izni verildi

### IIS Yapılandırması
- [ ] IIS App Pool oluşturuldu
- [ ] **Enable 32-bit Applications = true** ✅
- [ ] Application Pool Identity uygun
- [ ] Web Application oluşturuldu
- [ ] Physical path doğru

### Güvenlik ve Yapılandırma
- [ ] `appsettings.json` yapılandırıldı
- [ ] Logo kullanıcı bilgileri güncellendi
- [ ] Şifreler environment variable veya Key Vault'ta
- [ ] Log dizinine yazma izni verildi

### Test ve Doğrulama
- [ ] Health check çalışıyor (`/api/auth/health`)
- [ ] Login test başarılı (`/api/auth/login`)
- [ ] Logo bağlantısı test edildi
- [ ] Loglar yazılıyor

### Güvenlik ve Monitoring
- [ ] Firewall kuralları eklendi (internal network only)
- [ ] HTTPS yapılandırıldı (Production)
- [ ] Log rotasyonu aktif
- [ ] Monitoring kuruldu (Seq/ELK/Application Insights)
- [ ] Health check monitoring aktif
- [ ] Backup stratejisi belirlendi

### Dokümantasyon
- [ ] Sunucu-spesifik notlar alındı
- [ ] Logo DLL yolu dokümante edildi
- [ ] Erişim bilgileri güvenli yerde saklandı

## İletişim

Sorun ve öneriler için: [GitHub Issues](https://github.com/yourorg/LogoAdapter/issues)
