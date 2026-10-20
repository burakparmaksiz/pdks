# PDKS — Güncel Proje Hafızası

**Son güncelleme:** 20 Ekim 2026  
**Proje:** Hibrit Personel Devam Kontrol Sistemi  
**Durum:** Temel geliştirme ortamı, Firma Yönetimi sayfası, Tenant–Company Domain modelleri, EF Core DbContext ve 23 başarılı test hazır  
**GitHub:** `burakparmaksiz/pdks` (Private)  
**Dal:** `main`  
**Son doğrulanan commit:** `1f44339`  
**GitHub push:** Başarılı

---

## 1. PROJE AMACI

Türkiye'deki işletmeler için profesyonel, güvenli, çok firmalı ve hibrit bir Personel Devam Kontrol Sistemi (PDKS) geliştirilmektedir.

Geliştirilecek modüller:

- Firma ve tenant yönetimi
- Şube yönetimi
- Departman yönetimi
- Personel yönetimi
- Cihaz yönetimi ve entegrasyonları
- Kart ve PIN eşleştirme
- Giriş-çıkış kayıtları
- Vardiya yönetimi
- İzin ve devamsızlık
- Günlük ve aylık puantaj
- Raporlama ve denetim kayıtları

**Kesinlikle kapsam dışı:** Maaş, ücret, bordro, vergi, SGK ve ödeme hesaplamaları.

Puantaj yalnızca personelin çalışma sürelerini ve devam durumunu hesaplayacaktır.

---

## 2. TEKNOLOJİ VE MİMARİ

### Backend

- ASP.NET Core 10
- C#
- .NET SDK 10.0.112
- Dört katmanlı modüler monolit mimarisi
- Entity Framework Core `10.0.12` ve Npgsql EF Core sağlayıcısı `10.0.0` kuruldu; backend derlemesi başarılı

Backend projeleri:

- `PDKS.Api`
- `PDKS.Application`
- `PDKS.Domain`
- `PDKS.Infrastructure`

Kurulan bağımlılıklar:

- Application → Domain
- Infrastructure → Application
- API → Application
- API → Infrastructure

Domain katmanı bağımsızdır.

### Frontend

- React
- TypeScript
- Vite 8.3.4
- React Router
- Oxlint
- Node.js v24.22.0
- npm 11.19.1

### Veritabanı

- PostgreSQL 17.11
- Docker Compose
- Kalıcı Docker volume
- Özel Docker ağı

### Test ve sürüm kontrolü

- xUnit
- Git
- GitHub Private Repository
- VS Code Remote SSH

---

## 3. VDS SUNUCU BİLGİLERİ

**Sağlayıcı:** SistemDC  
**İşletim sistemi:** Ubuntu 24.04.5 LTS  
**Sunucu adı:** `pdks-server`  
**Linux kullanıcısı:** `pdksdev`

Sunucu kaynakları:

- 4 vCPU
- Yaklaşık 8 GB RAM
- 120 GB NVMe SSD

Son doğrulanan kaynak ölçümleri:

- Kullanılabilir disk: yaklaşık 106 GB
- Kullanılabilir RAM: yaklaşık 6,8 GiB
- Swap: 0 GB

2 GB swap daha sonra değerlendirilebilir; henüz kurulmadı.

### Tamamlanan güvenlik işlemleri

- SSH anahtar tabanlı erişim çalışıyor.
- Root SSH girişi kapatıldı.
- SSH parola ile giriş kapatıldı.
- UFW güvenlik duvarı etkinleştirildi.
- Yalnızca gerekli SSH portuna izin verildi.
- PostgreSQL portu internete açılmadı.
- `pdksdev` Docker grubuna eklenmedi.
- Gizli yapılandırma dosyaları Git dışında tutuluyor.

**Önemli:** Tamamlanan sunucu kurulumları tekrar yapılmayacak.

---

## 4. DOCKER VE POSTGRESQL

Docker Engine: `29.9.1`  
Docker Compose: `5.6.0`  
PostgreSQL: `17.11`

Container adı:

`pdks-postgres`

Veritabanı:

`pdks`

İlk kurulum veritabanı kullanıcısı:

`pdks_app`

Docker Compose dosyası:

`/srv/pdks/infrastructure/compose.yaml`

Gizli yapılandırma:

`/srv/pdks/infrastructure/.env`

`.env` dosyası Git tarafından yok sayılıyor.

PostgreSQL için son doğrulanan durum `healthy` idi. SQL bağlantı testi başarılı oldu.

**Güvenlik notu:** İlk PostgreSQL kullanıcısı yönetici yetkilerine sahip olabilir. Gerçek uygulama bağlantısından önce en az yetkili uygulama rolü tasarlanmalıdır.

Henüz otomatik harici yedekleme ve geri yükleme testi kurulmadı.

---

## 5. PROJE KLASÖR YAPISI

```text
/srv/pdks/
├── backend/
│   ├── PDKS.sln
│   ├── PDKS.Api/
│   ├── PDKS.Application/
│   ├── PDKS.Domain/
│   │   └── Entities/
│   │       ├── Tenant.cs
│   │       └── Company.cs
│   └── PDKS.Infrastructure/
│       └── Persistence/
│           └── PdksDbContext.cs
├── frontend/
│   ├── package.json
│   ├── package-lock.json
│   ├── vite.config.ts
│   └── src/
│       ├── main.tsx
│       ├── App.tsx
│       ├── App.css
│       ├── index.css
│       └── pages/
│           └── CompaniesPage.tsx
├── infrastructure/
│   ├── compose.yaml
│   └── .env
├── tests/
│   └── PDKS.UnitTests/
│       ├── Domain/
│       │   ├── TenantTests.cs
│       │   └── CompanyTests.cs
│       ├── Infrastructure/
│       │   └── PdksDbContextModelTests.cs
│       └── PDKS.UnitTests.csproj
├── docs/
│   └── PDKS_PROJE_HAFIZASI.md
└── .gitignore
```

`infrastructure/.env` gizlidir ve GitHub'a gönderilmez.

---

## 6. BACKEND GELİŞTİRME DURUMU

Tamamlananlar:

- ASP.NET Core 10 Web API oluşturuldu.
- `PDKS.sln` çözümü oluşturuldu.
- Dört backend projesi oluşturuldu.
- Proje referansları yapılandırıldı.
- `dotnet build PDKS.sln` başarılı.
- API, `127.0.0.1:5000` adresinde test edildi.
- SSH port yönlendirmesiyle Windows tarayıcısından API yanıtı alındı.
- Test sonrasında API kontrollü şekilde durduruldu.
- `PDKS.Domain/Entities/Tenant.cs` oluşturuldu.
- `PDKS.Domain/Entities/Company.cs` oluşturuldu.
- Bir tenant altında birden fazla firma bulunması mimari kararı onaylandı.
- `Company.TenantId` ile firma–tenant bağı model seviyesinde kuruldu.
- Tenant ve Company modelleri .NET 10 ile başarıyla derlendi.
- `PDKS.Infrastructure.csproj` dosyasına EF Core 10 ve Npgsql paketleri eklendi.
- `PDKS.Infrastructure/Persistence/PdksDbContext.cs` oluşturuldu; `Tenants` ve `Companies` DbSet'leri tanımlandı.
- `tenants` ve `companies` tablo eşlemeleri, gerekli alanlar, uzunluk sınırları ve benzersiz indeksler model üzerinde yapılandırıldı.
- `Company.TenantId` yabancı anahtarı ve `DeleteBehavior.Restrict` tanımlandı.
- Güncel `dotnet build PDKS.sln` başarılı (5/5 proje); EF Core model testleri de başarılı.

Henüz yapılmayanlar:

- Diğer gerçek PDKS entity modelleri
- PostgreSQL için ilk migration oluşturma ve uygulama
- Güvenli veritabanı bağlantısı ve en az yetkili uygulama rolü
- EF Core model kısıtlarının PostgreSQL üzerinde uygulanıp doğrulanması
- Firma CRUD API
- Tenant izolasyonu
- Kimlik doğrulama ve yetkilendirme
- Denetim izi altyapısı

ASP.NET Core'un örnek WeatherForecast dosyaları henüz temizlenmedi.

---

## 7. UNIT TEST DURUMU

Test projesi:

`/srv/pdks/tests/PDKS.UnitTests`

Kurulan referanslar:

- UnitTests → Domain
- UnitTests → Application
- UnitTests → Infrastructure (EF Core model testleri için)

Doğrulanan test sonucu:

- Toplam: 23
- Başarılı: 23
- Başarısız: 0
- Atlanan: 0
- Son doğrulanan komut: `cd /srv/pdks/backend && dotnet test PDKS.sln`
- Son test süresi: 3,3 saniye; komutun toplam süresi 6,6 saniye

Testler xUnit başlangıç testini, Tenant–Company modellerinin temel iş kurallarını ve EF Core model yapılandırmasını kapsar. `TenantTests.cs` (8 test), `CompanyTests.cs` (10 test) ve `PdksDbContextModelTests.cs` (4 test) mevcuttur. Yeni model testleri PostgreSQL bağlantısı açmadan entity kayıtlarını, benzersiz indeks metadata'sını ve firma–tenant yabancı anahtarının `Restrict` silme davranışını doğrular. Veritabanında kısıtların gerçekten uygulanması, tenant veri erişim izolasyonu ve yetkilendirme henüz test edilmedi.

---

## 8. FRONTEND GELİŞTİRME DURUMU

React + TypeScript + Vite başlangıç projesi oluşturuldu.

Varsayılan Vite ekranı kaldırılarak PDKS yönetim paneli hazırlandı.

Mevcut tasarım:

- Koyu lacivert sol menü
- PDKS logosu
- Üst başlık alanı
- Açık renkli içerik bölgesi
- Aktif menü vurgusu
- Tablet ve mobil uyumlu temel CSS
- Geliştirme ortamı göstergesi

React Router kuruldu.

Mevcut sayfa adresleri:

| Modül | Adres |
|---|---|
| Genel Bakış | `/` |
| Firmalar | `/firmalar` |
| Şubeler | `/subeler` |
| Departmanlar | `/departmanlar` |
| Personeller | `/personeller` |
| Cihazlar | `/cihazlar` |
| Vardiyalar | `/vardiyalar` |
| Puantaj | `/puantaj` |
| Raporlar | `/raporlar` |
| Ayarlar | `/ayarlar` |

Menü adresleri çalışıyor.

Henüz gerçek modüllere dönüştürülmeyen sayfalar ortak geliştirme aşaması bileşenini kullanıyor.

### Tarayıcı erişimi

React geliştirme sunucusu:

`http://localhost:5173`

Windows tarayıcısından VS Code SSH port yönlendirmesiyle erişildi.

Geliştirme portları doğrudan internete açılmadı.

---

## 9. FİRMA YÖNETİMİ — SON TAMAMLANAN GELİŞTİRME

19 Ekim 2026 itibarıyla ilk bağımsız Firma Yönetimi sayfası oluşturuldu.

Yeni dosya:

`/srv/pdks/frontend/src/pages/CompaniesPage.tsx`

Güncellenen dosya:

`/srv/pdks/frontend/src/App.tsx`

Tamamlanan işlemler:

- Firma Yönetimi için bağımsız React bileşeni oluşturuldu.
- `/firmalar` adresi bu bileşene bağlandı.
- Mevcut yönetim paneli tasarımı korundu.
- Sol menüde Firmalar seçimi çalışıyor.
- Firma Yönetimi başlığı ve açıklaması görüntüleniyor.
- Henüz API/veritabanı bağlantısı olmadığı açıkça belirtiliyor.

Doğrulamalar:

- `npm run build` başarılı.
- Vite 8.3.4 ile 94 modül işlendi.
- Derleme süresi 332 ms.
- `/firmalar` sayfası Windows tarayıcısında görüntülendi.
- Ekran görüntüsüyle tasarım doğrulandı.

Git commit:

`4f56560` — `feat: create standalone company management page`

GitHub `main` dalına push başarılı.

**Önemli:** Firma Yönetimi'nin yalnızca bağımsız sayfa iskeleti hazırdır. Firma ekleme, listeleme, düzenleme, pasifleştirme ve gerçek veri işlemleri henüz geliştirilmedi.

---

## 10. TENANT VE COMPANY DOMAIN MİMARİSİ — TAMAMLANAN AŞAMA

**Mimari karar:** Bir tenant (müşteri hesabı) birden fazla firmaya sahip olabilir. Tenant bağımsız müşteri/veri erişimi sınırıdır. Firmalar `TenantId` üzerinden bu tenant'a bağlanır; şubeler ileride firmalara bağlanacaktır.

Oluşturulan Domain dosyaları:

- `/srv/pdks/backend/PDKS.Domain/Entities/Tenant.cs`
- `/srv/pdks/backend/PDKS.Domain/Entities/Company.cs`

Modellerde `Guid Id`, `Name`, `Code`, `IsActive`, `CreatedAtUtc` vardır; Company ayrıca `Guid TenantId` içerir. Yeni kayıt oluşturulurken isim ve kodun boş olması reddedilir, metin alanları kırpılır ve kod büyük harfe dönüştürülür. Boş TenantId reddedilir; yeni kayıtlar aktif başlatılır. Oluşturma zamanı UTC olarak saklanır.

Test dosyaları:

- `/srv/pdks/tests/PDKS.UnitTests/Domain/TenantTests.cs`
- `/srv/pdks/tests/PDKS.UnitTests/Domain/CompanyTests.cs`

**Doğrulama:** Domain aşamasında 19/19 test, güncel durumda EF Core model testleriyle birlikte 23/23 test başarılı (`dotnet test PDKS.sln`). `dotnet build PDKS.sln` beş projenin tamamında başarılı.

**Güvenlik sınırı:** `TenantId` alanı tek başına veri izolasyonu sağlamaz. Tenant'a göre yetkilendirme ve güvenli sorgu kapsamı henüz uygulanmadı. Veritabanı yabancı anahtarı ve tenant başına firma kodu benzersizliği EF Core modelinde tanımlandı ve metadata testleriyle doğrulandı; PostgreSQL tablolarına henüz migration uygulanmadı.

**Git commit:** `5f0bf77` — `feat: add tenant and company domain models with unit tests`. GitHub `main` dalına push doğrulandı.

---

## 11. EF CORE VERİ ERİŞİMİ — TAMAMLANAN AŞAMA

**EF Core sürümü:** `Microsoft.EntityFrameworkCore 10.0.12`  
**PostgreSQL sağlayıcısı:** `Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0`

Oluşturulan dosya:

- `/srv/pdks/backend/PDKS.Infrastructure/Persistence/PdksDbContext.cs`

`PdksDbContext` üzerinde `Tenants` ve `Companies` tanımlandı. EF Core modelinde `tenants` ve `companies` tablo adları, gerekli alanlar, isim/kod uzunluk sınırları, global tenant kodu benzersizliği, `(TenantId, Code)` firma benzersizliği, firma–tenant yabancı anahtarı ve `DeleteBehavior.Restrict` bulunur.

Test değişiklikleri:

- `/srv/pdks/tests/PDKS.UnitTests/PDKS.UnitTests.csproj` dosyasına Infrastructure proje referansı eklendi.
- `/srv/pdks/tests/PDKS.UnitTests/Infrastructure/PdksDbContextModelTests.cs` dosyasında dört metadata testi yazıldı.
- Testler veritabanına bağlanmadan çalıştırıldı ve 23/23 test başarılı oldu.

**Güvenlik ve kapsam:** EF Core modelinin doğrulanmış olması PostgreSQL şemasının oluşturulduğu veya tenant izolasyonunun uygulandığı anlamına gelmez. DbContext henüz API servislerine bağlanmadı, gerçek PostgreSQL bağlantısı veya migration yapılmadı. Gerçek personel verisi kullanılmayacak.

**Commit geçmişi:** `9786ad4` — EF Core/Npgsql paketleri; `1f44339` — DbContext, model eşlemeleri ve testler. Her iki commit'in GitHub `main` dalına push işlemi doğrulandı.

---

## 12. GIT VE GITHUB

GitHub özel deposu:

`https://github.com/burakparmaksiz/pdks`

Remote:

`git@github.com:burakparmaksiz/pdks.git`

Ana dal:

`main`

Son doğrulanan commit:

`1f44339`

Push işlemi başarılı.

Önemli commit geçmişi:

| Commit | Açıklama |
|---|---|
| `cf15fba` | İlk Docker ve Git altyapısı |
| `85337d3` | Dört katmanlı backend |
| `4cf2192` | xUnit test altyapısı |
| `5fcf51a` | React frontend |
| `8180872` | Proje hafızası |
| `bac107d` | PDKS yönetim paneli |
| `a347be5` | Panel hafızası güncellemesi |
| `39a58d0` | React Router |
| `3891e92` | React Router ve tam dosya kuralı hafızası |
| `4f56560` | Bağımsız Firma Yönetimi sayfası |
| `8be6ba1` | Proje hafızasının birleştirilip güncellenmesi |
| `5f0bf77` | Tenant ve Company Domain modelleri, 18 Domain testi |
| `1d0e07c` | Tenant–Company ilerlemesi için proje hafızası güncellemesi |
| `9786ad4` | EF Core 10 ve Npgsql paketleri |
| `1f44339` | DbContext, EF Core model eşlemeleri ve 4 metadata testi |

Sunucuda GitHub erişimi ayrı ve parola korumalı SSH anahtarı üzerinden sağlanıyor.

Özel SSH anahtarı kesinlikle paylaşılmayacak.

---

## 13. HENÜZ TAMAMLANMAYAN ÖNEMLİ İŞLER

- EF Core modelinde tanımlanan kısıtların migration ile PostgreSQL üzerinde uygulanması ve doğrulanması
- Tenant veri erişim izolasyonu, güvenli sorgu kapsamı ve yetkilendirme
- Firma oluşturma, listeleme ve güncelleme API işlemleri
- Güvenli PostgreSQL uygulama rolü, bağlantı stratejisi ve migration yapısı
- React ve ASP.NET Core API bağlantısı
- Kullanıcı oturumları ve rol bazlı yetkilendirme
- Şube ve departman modülleri
- Personel yönetimi
- Cihaz entegrasyonları
- Vardiya ve çalışma süresi hesaplama motoru
- Puantaj işlemleri
- Denetim kayıtları
- İleri Domain iş kuralları, tenant izolasyonu ve entegrasyon testleri
- HTTPS ve canlı yayın altyapısı
- Harici otomatik yedekleme ve geri yükleme testi
- KVKK gereksinimlerinin tamamlanması

**Gerçek personel verisi kullanılmadan önce güvenlik, HTTPS ve yedekleme gereksinimleri karşılanmalıdır.**

---

## 14. SIRADAKİ GELİŞTİRME

İlk hedef: **Firma Yönetimi modülünün gerçek altyapısını geliştirmek.**

Önerilen sıra:

1. Mevcut DbContext ve 23/23 başarılı test sonucunu temel al; kurulumları tekrarlama.
2. PostgreSQL yetki modelini ve migration için ayrı, kontrollü erişim stratejisini belirle.
3. EF Core migration araçlarının sürümünü ve çalışma ortamını doğrula.
4. İlk migration dosyalarını oluşturup SQL içeriğini veritabanına uygulamadan önce incele.
5. Tenant izolasyonu, kimlik doğrulama ve yetkilendirmeyi güvenli biçimde geliştir.
6. Onay ve güvenlik doğrulamasından sonra şemayı test verileriyle uygula; kısıtları test et.
7. Firma Yönetimi API'sini ve React bağlantısını geliştir; GitHub ve hafızayı güncelle.

Bütün aşamalar tek tek ve kullanıcı doğrulamasıyla yürütülecek.

---

## 15. ZORUNLU ÇALIŞMA KURALLARI

### Tam dosya kodu

**En küçük kod değişikliğinde bile değiştirilecek dosyanın tamamı verilmelidir.**

- Yalnızca snippet veya diff verilmez.
- Dosyanın tam yolu belirtilir.
- Eksiksiz, güncel kod paylaşılır.
- Kullanıcı `Ctrl + A`, `Ctrl + V`, `Ctrl + S` ile dosyayı değiştirebilir.
- Birden fazla dosya değişecekse tek tek ilerlenir.
- Mevcut dosya içeriği bilinmiyorsa önce incelenir.
- Mevcut çalışan tasarım ve kod korunur.

### Tek adımda ilerleme

- Her seferinde yalnızca bir küçük işlem verilir.
- Kullanıcıdan terminal çıktısı veya onay beklenir.
- Sonuç doğrulanmadan sonraki aşamaya geçilmez.
- Daha önce tamamlanan kurulumlar tekrar yaptırılmaz.

### Güvenlik

- PostgreSQL internete açılmaz.
- Geliştirme erişiminde SSH port yönlendirmesi kullanılır.
- Gizli bilgiler GitHub'a gönderilmez.
- Veri silen işlemlerden önce açık onay alınır.
- Tenant izolasyonu ve yetkilendirme önceliklidir.
- Maaş ve bordro geliştirilmez.

### Test ve hafıza

- Değişiklikler uygun derleme ve testlerle doğrulanır.
- Git commit ve push sonuçları kontrol edilir.
- Önemli kilometre taşları proje hafızasına işlenir.
- Eski ve yeni bilgiler arasında çelişki bırakılmaz.

---

## 16. YENİ SOHBETTE DEVAM TALİMATI

Bu PDKS projesinin en güncel hafıza belgesini oku.

Ubuntu, Docker, PostgreSQL, .NET, Node.js, GitHub, React, React Router ve xUnit kurulumlarını tekrarlama.

Son doğrulanan GitHub commit'i `1f44339` ve push başarılı. `Tenant.cs`, `Company.cs`, `PdksDbContext.cs`, Domain testleri ve EF Core metadata testleri hazır; 23/23 test geçti.

ASP.NET Core 10 dört katmanlı backend hazır. React yönetim paneli ve bağımsız `/firmalar` sayfası çalışıyor.

EF Core 10 ve Npgsql kurulu, DbContext ile model eşlemeleri hazır. PostgreSQL migration, uygulama bağlantısı, tenant izolasyonu ve gerçek Firma Yönetimi API işlemleri henüz yapılmadı.

Mevcut sistemi koru. Her kod değişikliğinde dosyanın tamamını ver. Tek adım ilerle ve kullanıcı çıktısını bekle.

**Sıradaki hedef: Güvenli PostgreSQL erişim ve migration stratejisi; tenant izolasyonu tamamlanmadan gerçek personel verisi kullanma.**
