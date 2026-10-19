# PDKS — Güncel Proje Hafızası

**Son güncelleme:** 19 Ekim 2026  
**Proje:** Hibrit Personel Devam Kontrol Sistemi  
**Durum:** Temel geliştirme ortamı, Firma Yönetimi sayfası, Tenant–Company Domain modelleri ve 19 başarılı test hazır  
**GitHub:** `burakparmaksiz/pdks` (Private)  
**Dal:** `main`  
**Son doğrulanan commit:** `5f0bf77`  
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
- Entity Framework Core 10 ve Npgsql planlandı; henüz kurulmadı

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
│       └── Domain/
│           ├── TenantTests.cs
│           └── CompanyTests.cs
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

Henüz yapılmayanlar:

- Diğer gerçek PDKS entity modelleri
- EF Core ve Npgsql kurulumu
- DbContext
- İlk migration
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

Doğrulanan test sonucu:

- Toplam: 19
- Başarılı: 19
- Başarısız: 0
- Atlanan: 0
- Son doğrulanan komut: `cd /srv/pdks/backend && dotnet test PDKS.sln`
- Son test süresi: 2,0 saniye; derleme başarılı

Testler xUnit başlangıç testini ve Tenant–Company modellerinin temel iş kurallarını kapsar. `TenantTests.cs` (8 test) ve `CompanyTests.cs` (10 test) eklendi. Firma/tenant kodlarının veritabanında benzersizliği, veri erişim izolasyonu ve yetkilendirme henüz test edilmedi.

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

**Doğrulama:** 19/19 test başarılı (`dotnet test PDKS.sln`). `dotnet build PDKS.sln` beş projenin tamamında başarılı.

**Güvenlik sınırı:** `TenantId` alanı tek başına veri izolasyonu sağlamaz. Tenant'a göre yetkilendirme, güvenli sorgu kapsamı, veritabanı yabancı anahtarları ve firma kodu için tenant başına benzersizlik kısıtı henüz uygulanmadı. Modeller henüz PostgreSQL tablolarına eşlenmedi.

**Git commit:** `5f0bf77` — `feat: add tenant and company domain models with unit tests`. GitHub `main` dalına push doğrulandı.

---

## 11. GIT VE GITHUB

GitHub özel deposu:

`https://github.com/burakparmaksiz/pdks`

Remote:

`git@github.com:burakparmaksiz/pdks.git`

Ana dal:

`main`

Son doğrulanan commit:

`5f0bf77`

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

Sunucuda GitHub erişimi ayrı ve parola korumalı SSH anahtarı üzerinden sağlanıyor.

Özel SSH anahtarı kesinlikle paylaşılmayacak.

---

## 12. HENÜZ TAMAMLANMAYAN ÖNEMLİ İŞLER

- Firma/Tenant modellerinin EF Core eşlemeleri, tenant bazlı benzersizlik kısıtları ve güvenli veri izolasyonunun uygulanması
- Firma oluşturma, listeleme ve güncelleme API işlemleri
- EF Core 10 ve Npgsql
- Veritabanı migration yapısı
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

## 13. SIRADAKİ GELİŞTİRME

İlk hedef: **Firma Yönetimi modülünün gerçek altyapısını geliştirmek.**

Önerilen sıra:

1. Mevcut Tenant/Company modellerini ve 19/19 test sonucunu temel al.
2. EF Core 10 ve Npgsql için paket ve DbContext tasarımını güvenlik odaklı hazırla.
3. Tenant ve Company eşlemelerini, tenant başına benzersizlik kısıtlarını ve ilişkileri oluştur.
4. En az yetkili PostgreSQL uygulama rolünü, güvenli bağlantıyı ve migration stratejisini hazırla.
5. Tenant kapsamlı yetkilendirme ve Firma Yönetimi API işlemlerini geliştir.
6. React Firma Yönetimi ekranını gerçek API'ye bağla.
7. İş kuralları ve izolasyon testlerini çalıştır; GitHub ve proje hafızasını güncelle.

Bütün aşamalar tek tek ve kullanıcı doğrulamasıyla yürütülecek.

---

## 14. ZORUNLU ÇALIŞMA KURALLARI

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

## 15. YENİ SOHBETTE DEVAM TALİMATI

Bu PDKS projesinin en güncel hafıza belgesini oku.

Ubuntu, Docker, PostgreSQL, .NET, Node.js, GitHub, React, React Router ve xUnit kurulumlarını tekrarlama.

Son doğrulanan GitHub commit'i `5f0bf77` ve push başarılı. `Tenant.cs`, `Company.cs`, `TenantTests.cs`, `CompanyTests.cs` oluşturuldu; 19/19 test geçti.

ASP.NET Core 10 dört katmanlı backend hazır. React yönetim paneli ve bağımsız `/firmalar` sayfası çalışıyor.

EF Core, PostgreSQL uygulama bağlantısı ve gerçek Firma Yönetimi API işlemleri henüz yapılmadı.

Mevcut sistemi koru. Her kod değişikliğinde dosyanın tamamını ver. Tek adım ilerle ve kullanıcı çıktısını bekle.

**Sıradaki hedef: EF Core 10/Npgsql ve güvenli, tenant izolasyonlu veritabanı altyapısı.**