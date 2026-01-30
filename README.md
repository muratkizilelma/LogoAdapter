# LogoAdapter

Logo ERP ile entegrasyon sağlayan .NET 9.0 Web API servisi.

## Özellikler

- LogoObjects (COM) tabanlı işlemleri izole eden güvenli mimari
- RESTful API ile Logo ERP'ye erişim
- Concurrency kontrolü ve queue yönetimi
- Structured logging (Serilog)
- x86/32-bit COM desteği

## Teknoloji Stack

- .NET 9.0 Web API
- IIS Hosting (x86 Application Pool)
- LogoObjects.dll (COM)
- Serilog

## Proje Yapısı

```
LogoAdapter.Api
├── Controllers/          # API endpoints
├── Application/
│   ├── DTOs/            # Data transfer objects
│   ├── Interfaces/      # Service interfaces
│   └── Services/        # Business logic
├── Infrastructure/
│   ├── Logo/            # LogoObjects integration
│   └── Concurrency/     # Semaphore & queue management
└── lib/logo/            # LOBJECTS.dll
```

## Kurulum

### 1. Logo COM Kaydı (Sunucuda)

**Otomatik Kurulum:**
```cmd
# Administrator olarak çalıştırın
scripts\setup-logo.cmd
```

Bu script Logo'nun kurulum yolunu otomatik bulur ve yapılandırmayı günceller.

**Manuel Kurulum:**
```cmd
register-logo.cmd
```

### 2. IIS Yapılandırması

- Application Pool oluşturun
- **Enable 32-bit Applications** = `true`
- .NET CLR Version = `.NET CLR Version v4.0.30319`

### 3. Yapılandırma

`appsettings.json` dosyasını düzenleyin:

```json
{
  "Logo": {
    "DllPath": "C:\\Program Files (x86)\\Logo\\LOBJECTS.dll",
    "MaxComUsers": 3,
    "Users": [
      {
        "Server": "LOGO-SRV",
        "FirmNo": "001",
        "Period": "01",
        "User": "logo_user1",
        "Password": "your_password"
      }
    ]
  }
}
```

**Not:** `DllPath` her sunucuda farklı olabilir. Otomatik bulmak için `scripts\setup-logo.cmd` scriptini kullanın.

## API Endpoints

### Health Check
```http
GET /api/auth/health
```

### Login Test
```http
POST /api/auth/login
Content-Type: application/json

{
  "firmNo": "001",
  "period": "01",
  "username": "logo_user",
  "password": "password"
}
```

### Products
```http
GET /api/products
```

## Geliştirme

### Build

```cmd
dotnet build
```

### Run (Development)

```cmd
dotnet run
```

**Not:** Lokalinizde Logo kurulu değilse, COM işlemleri çalışmayacaktır. Test için Logo kurulu sunucuda çalıştırın.

## Loglama

Loglar şu lokasyona yazılır:
- Console output
- `logs/logo-adapter-{date}.log`

## Güvenlik

- Internal network erişimi önerilir
- API Key/JWT implementasyonu eklenebilir
- IP whitelist yapılandırması mevcut (plan.md'ye bakınız)

## Roadmap

Detaylı plan için `commands/plan.md` dosyasına bakınız.

### Faz 0 (Mevcut)
- ✅ Proje altyapısı
- ✅ Login/session test
- ✅ Ürün okuma (iskelet)

### Faz 1
- Cari/Stok CRUD işlemleri
- Health check iyileştirmeleri

### Faz 2
- Fatura/İrsaliye işlemleri
- Transaction yönetimi

### Faz 3
- Batch işlemler
- Retry mekanizması
- Monitoring dashboard

## Lisans

Internal use only.
