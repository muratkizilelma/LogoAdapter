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

### 2. Logo COM Kaydı

Administrator olarak çalıştırın:

```cmd
register-logo.cmd
```

veya manuel:

```cmd
%SystemRoot%\SysWOW64\regsvr32.exe /s "C:\GitHub\LogoAdapter\lib\logo\LOBJECTS.dll"
```

### 3. Yapılandırma

`appsettings.json` dosyasını düzenleyin:

```json
{
  "Logo": {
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

**Güvenlik:** Production'da şifreleri environment variable veya Azure Key Vault'ta saklayın.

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

- [ ] LOBJECTS.dll kayıtlı
- [ ] IIS App Pool x86 enabled
- [ ] appsettings.json yapılandırıldı
- [ ] Şifreler environment variable'da
- [ ] Health check çalışıyor
- [ ] Firewall kuralları eklendi
- [ ] Log rotasyonu aktif
- [ ] Monitoring kuruldu (Seq/ELK)
- [ ] Backup stratejisi belirlendi

## İletişim

Sorun ve öneriler için: [GitHub Issues](https://github.com/yourorg/LogoAdapter/issues)
