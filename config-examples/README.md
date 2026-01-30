# Yapılandırma Örnekleri

Bu klasör farklı sunucu senaryoları için örnek yapılandırma dosyaları içerir.

## Kullanım

1. Sunucunuza uygun örnek dosyayı seçin
2. Değerleri sunucunuza göre düzenleyin
3. `C:\inetpub\LogoAdapter\appsettings.json` dosyasına kopyalayın

## Örnekler

### appsettings.Server1.json
- Standart Logo kurulumu (C:\Program Files dizini)
- 3 eşzamanlı bağlantı
- Tek kullanıcı

### appsettings.Server2.json
- Özel Logo kurulum yolu (D:\Logo)
- 5 eşzamanlı bağlantı
- Çoklu kullanıcı (load balancing)

## Önemli Notlar

### Logo DLL Yolu
Her sunucuda farklı olabilir:
- `C:\Program Files (x86)\Logo\LOBJECTS.dll` (32-bit Windows, standart)
- `C:\Program Files\Logo\LOBJECTS.dll` (64-bit Windows, nadiren)
- `D:\Logo\LOBJECTS.dll` (özel kurulum)
- `E:\Applications\Logo\LOBJECTS.dll` (enterprise kurulum)

**DLL yolunu bulmak için:**
```powershell
# PowerShell ile otomatik bul
.\scripts\find-logo-dll.ps1

# veya manuel ara
Get-ChildItem -Path "C:\","D:\","E:\" -Filter "LOBJECTS.dll" -Recurse -ErrorAction SilentlyContinue
```

### JSON Escape Karakterleri
Windows yollarında backslash `\` karakteri iki kez yazılmalıdır:
- ✅ Doğru: `"C:\\Program Files\\Logo\\LOBJECTS.dll"`
- ❌ Yanlış: `"C:\Program Files\Logo\LOBJECTS.dll"`

### Environment Variables (Önerilen)
Production'da hassas bilgiler için:

```powershell
# System environment variables
[System.Environment]::SetEnvironmentVariable("LOGO_DLL_PATH", "C:\Program Files (x86)\Logo\LOBJECTS.dll", "Machine")
[System.Environment]::SetEnvironmentVariable("LOGO_PASSWORD_USER1", "secure_password", "Machine")

# IIS restart
iisreset
```

appsettings.json'da:
```json
{
  "Logo": {
    "DllPath": "%LOGO_DLL_PATH%",
    "Users": [
      {
        "Password": "%LOGO_PASSWORD_USER1%"
      }
    ]
  }
}
```

## Güvenlik

⚠️ **ÖNEMLİ:** Bu dosyalarda asla gerçek şifreleri commit etmeyin!

Production deployment için:
1. Şifreleri environment variable olarak saklayın
2. Azure Key Vault / AWS Secrets Manager kullanın
3. Git'e commit etmeden önce `.gitignore` kontrol edin

```gitignore
appsettings.Production.json
appsettings.*.json
!appsettings.Development.json
```
