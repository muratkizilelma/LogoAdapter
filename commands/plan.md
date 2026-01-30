# LogoAdapter – Analiz ve Mimari Plan

## 1. Amaç

Bu dokümanın amacı, Logo ERP (Tiger / Go / vb.) sistemleri ile entegrasyon sağlayan, **LogoObjects (COM)** tabanlı işlemleri izole eden ve dış sistemlere **RESTful API** üzerinden güvenli, kontrollü ve sürdürülebilir bir erişim sunan **LogoAdapter** servisinin analizini ve teknik planını ortaya koymaktır.

Bu servis, Logo ERP'nin kurulu olduğu sunucuda çalışacak ve tüm CRUD / operasyonel işlemleri LogoObjects üzerinden gerçekleştirerek yalnızca sonuçları dış dünyaya dönecektir.

---

## 2. Temel Problemler ve Gerekçe

### 2.1 LogoObjects Zorlukları

* COM tabanlı ve stateful yapı
* Versiyon ve register bağımlılığı
* Lisans / kullanıcı / firma / dönem hassasiyeti
* Paralel çağrılara karşı kırılganlık

### 2.2 Yanlış Yaklaşımlar

* Client makinelerde LogoObjects kullanımı
* Direct DB write + Objects karışımı
* Web farm / scale-out senaryoları

### 2.3 Çözüm Yaklaşımı

> **LogoObjects yalnızca tek bir sunucuda, tek bir servis içinde izole edilmelidir.**

---

## 3. Yüksek Seviyeli Mimari

```
[ Client / B2B / Mobile / Job / AI ]
                |
                |  REST / HTTP
                v
[ LogoAdapter API ]
  - LogoObjects.dll (COM)
  - Firma / Dönem / Kullanıcı Context
  - Transaction & Error Handling
                |
                v
[ Logo ERP + Logo Database ]
```

---

## 4. Teknoloji Stack'i

### 4.1 Backend

* **.NET 9.0 Web API**
* IIS Hosting
* Application Pool:

  * Enable 32-bit Applications = **true**

### 4.2 Proje Tipi

* ASP.NET Core Web API
* Minimal API yerine klasik Controller yapısı (COM + lifecycle kontrolü için daha okunabilir)

### 4.3 Bağımlılıklar

* LogoObjects.dll / LObject.dll (COM Reference)
* Logo ERP ile uyumlu versiyon

### 4.4 Loglama

* Seq / ELK / File + DB fallback
* Her request için CorrelationId

---

### 4.1 Backend

* .NET 6 veya .NET 8 Web API
* IIS Hosting
* Application Pool:

  * Enable 32-bit Applications = **true**

### 4.2 Bağımlılıklar

* LogoObjects.dll / LObject.dll
* Logo ERP ile uyumlu versiyon

### 4.3 Loglama

* Seq / ELK / File + DB fallback
* Her request için CorrelationId

---

## 5. Servis Sorumlulukları

### 5.1 İş Katmanı

* Logo session yönetimi
* Firma / dönem açma
* Transaction (Begin / Commit / Rollback)
* Hata yakalama ve normalize etme

### 5.2 Desteklenen Operasyonlar (ilk faz)

* Cari Kart
* Stok Kartı
* Fatura
* İrsaliye
* Ambar Fişleri

---

## 6. API Tasarım Prensipleri

### 6.1 Genel

* RESTful
* JSON request / response
* Senkron çalışma (async facade, içeride sequential)

### 6.2 Örnek Endpoint

```
POST /api/logo/invoices
```

### 6.3 Standart Response Model

```json
{
  "success": true,
  "logoRef": 123456,
  "ficheno": "FTR-2026-000123",
  "message": null
}
```

Hata Durumu:

```json
{
  "success": false,
  "errorCode": "LG-240",
  "message": "Stok kodu bulunamadı"
}
```

---

## 7. Concurrency ve Lisans Yönetimi

### 7.1 Temel Kural

* Aynı anda **tek aktif Logo session**

### 7.2 Teknik Yaklaşım

* Semaphore / Mutex
* Queue tabanlı request işleme
* Timeout ve fail-fast

---

## 8. Güvenlik

* Internal network erişimi
* JWT veya API Key
* IP whitelist
* Rate limit

---

## 9. Versiyonlama ve Bakım

* Logo upgrade sonrası yalnızca adapter test edilir
* Client sistemler bağımsızdır
* Backward compatible API versiyonlama

---

## 10. Yol Haritası

### Faz 0 – İlk Çalışır Versiyon (MVP)

Bu dokümanda odaklanılan ilk hedef, **.NET 9.0** ile çalışan, Logo ERP sunucusunda host edilen ve aşağıdaki yeteneklere sahip minimum ama sağlam bir altyapıdır:

1. Proje altyapısının kurulması
2. Login / session açma
3. Ürün (stok) bilgilerini LogoObjects üzerinden okuma

Bu faz tamamlandığında sistem "canlı Logo ile güvenli read operasyonu" yapabilir hale gelir.

---

### Faz 1 – Temel Altyapı

* Proje iskeleti
* Health check
* Basit CRUD (Cari / Stok)

### Faz 2 – Operasyonel Belgeler

* Fatura / İrsaliye
* Transaction yönetimi

### Faz 3 – Gelişmiş Özellikler

* Batch işlemler
* Retry mekanizması
* Monitoring & dashboard

---

## 11. İleride Genişleme

* Multi-ERP adapter yapısı
* Message Queue (RabbitMQ / Azure Service Bus)
* AI Agent entegrasyonları

---

## 12. Faz 0 – Detaylı Teknik Plan

### 12.1 Proje Yapısı (Önerilen)

```
LogoAdapter.Api
│
├── Controllers
│   ├── AuthController.cs        // Login / health
│   └── ProductsController.cs    // Ürün okuma
│
├── Application
│   ├── Interfaces
│   │   └── ILogoSession.cs
│   ├── DTOs
│   │   ├── LoginRequest.cs
│   │   └── ProductDto.cs
│   └── Services
│       └── ProductService.cs
│
├── Infrastructure
│   ├── Logo
│   │   ├── LogoSessionManager.cs
│   │   ├── LogoConnectionOptions.cs
│   │   └── LogoErrorMapper.cs
│   └── Concurrency
│       └── LogoSemaphore.cs
│
├── appsettings.json
└── Program.cs
```

---

### 12.2 Login Yaklaşımı (Gerçek Auth Değil)

> Bu login işlemi **kullanıcı doğrulama değil**, Logo session açma ve doğrulama amaçlıdır.

* Firma no
* Dönem
* Logo kullanıcı adı / şifre
* Başarılıysa session test edilir, sonra kapatılır

Endpoint:

```
POST /api/auth/login
```

Response:

```json
{
  "success": true,
  "message": "Logo session başarılı"
}
```

---

### 12.3 Ürün (Stok) Okuma Senaryosu

Amaç: Logo'daki ürünleri **read-only** olarak çekmek.

Endpoint:

```
GET /api/products
```

Dönen Alanlar (ilk faz):

* Code
* Name
* Unit
* Vat
* TrackingType

---

### 12.4 Concurrency Kuralı (MVP)

* Aynı anda **tek request** LogoObjects kullanabilir
* SemaphoreSlim(1,1)
* Timeout = 30 sn

---

### 12.5 Ortam Notları

* IIS Application Pool → x86
* API kesinlikle load balancer arkasında olmayacak
* Tek instance

---

## 13. Sonuç

Bu faz tamamlandığında:

* Logo ERP sunucusunda çalışan
* .NET 9.0 tabanlı
* Login + ürün okuma yapabilen
* Genişlemeye hazır

bir **LogoAdapter çekirdeği** oluşmuş olacaktır.

* Multi-ERP adapter yapısı
* Message Queue (RabbitMQ / Azure Service Bus)
* AI Agent entegrasyonları

---

## 12. Son Not

Bu servis, yalnızca bir entegrasyon katmanı değil; ileride ürünleştirilebilir, ölçeklenebilir ve farklı ERP sistemlerine uyarlanabilir bir **ERP Adapter Pattern** temelidir.

## Öneriler

* Logo hata kodları için normalize eden bir `LogoErrorMapper` tablosu tanımla; hem kullanıcı mesajı hem teknik kod içerir.
* Semaphore/queue timeout ve eşzamanlılık ayarlarını `appsettings.json` üzerinden yapılandırılabilir yap; default: SemaphoreSlim(1,1), Timeout=30 sn.
* Log korelasyonu için middleware ile `X-Correlation-Id` üret/taşı; her request ve LogoObjects çağrısına bu id’yi ekle.
* Health check’te sadece HTTP değil, LogoObjects’e bağlanıp oturum aç/kapat kontrolü yapan iç sağlık kontrolü ekle; başarısızlıkta ayrıntılı kod döndür.
* Test stratejisi: COM erişimi olmayan ortamlar için LogoObjects’i saran arayüzü mock’la; temel smoke testler için gerçek Logo test ortamı/firması kullan.
* Yapılandırılabilir geri dönüş/log seviyesi ile File + Seq/ELK fallback davranışını `appsettings.json`da belirginleştir.
* COM user havuzu: Maksimum COM oturumu için `MaxComUsers` tanımla; her oturum için kullanıcı/şifre/firma/dönem/sunucu bilgilerini listede tut; anlık isteklerde uygun (idle) oturum seç, yoksa süre aşımı ile sıraya al; havuz sağlığı ve idle timeout’u izle.
* Güvenlik: API Key/JWT için key rotation ve IP whitelist zorunlu kıl; rate limit (ör. sliding window) uygula; servis içinde kritik ayarları (Logo user/pass, API key) makine-level secret store veya environment değişkeniyle yönet; tüm trafiği TLS’e zorla.
* İzleme: Structured log + metrik üret (istek sayısı, latency, Logo hata kodu dağılımı, semaphore bekleme süresi, queue derinliği); Seq/ELK dashboard’larında bu metrikler için paneller aç; kritik hatalar için e-posta/webhook uyarıları ekle.
* Kuyruk/ölçekleme: Şimdilik tek instance ve sıraya alma (Semaphore) ile ilerle, fakat orta vadede in-proc queue soyutlaması ekleyerek RabbitMQ/Azure Service Bus’a taşınabilir yap; kuyrukta retry/backoff ve dead-letter tanımla; Logo lisans kısıtına uygun sabit concurrency tavanı koru.
* Config örneği: `appsettings.json` için temel örnek ekle; Logo bağlantı bilgileri, eşzamanlılık, loglama, güvenlik ve rate limit ayarlarını merkezileştir.

```json
{
  "Logo": {
    "MaxComUsers": 3,
    "Users": [
      {
        "Server": "LOGO-SRV",
        "FirmNo": "001",
        "Period": "01",
        "User": "logo_user1",
        "Password": "******"
      },
      {
        "Server": "LOGO-SRV",
        "FirmNo": "001",
        "Period": "01",
        "User": "logo_user2",
        "Password": "******"
      }
    ]
  },
  "Concurrency": {
    "MaxConcurrentLogoOps": 3,
    "SemaphoreTimeoutSeconds": 30
  },
  "Logging": {
    "Level": "Information",
    "SeqUrl": "http://seq.local:5341",
    "FilePath": "logs/logo-adapter-.log",
    "FallbackToFile": true
  },
  "Security": {
    "ApiKey": "replace-me",
    "AllowedIPs": [ "10.0.0.0/24", "192.168.1.10" ],
    "RequireTls": true
  },
  "RateLimit": {
    "PermitLimit": 30,
    "WindowSeconds": 60,
    "QueueLimit": 5
  }
}
```
