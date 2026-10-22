# PDKS — Güncel Proje Hafızası

**Son güncelleme:** 22 Ekim 2026  
**Proje:** Hibrit Personel Devam Kontrol Sistemi  
**Durum:** Temel geliştirme ortamı, Firma Yönetimi sayfa iskeleti, Tenant–Company Domain modelleri, EF Core veritabanı şeması ve RLS ilk aşaması hazır; 23/23 birim testi başarılı  
**GitHub:** `burakparmaksiz/pdks` (Private)  
**Dal:** `main`  
**Son doğrulanan ve GitHub'a gönderilen commit:** `86d293a` — `build: add local EF Core migration tool`  
**22 Ekim 2026 çalışmaları:** Henüz commit/push yapılmadı; aşağıdaki yeni migration ve proje dosyaları Git çalışma alanında bekliyor.

---

## 1. PROJE AMACI VE KAPSAM

Türkiye'deki işletmeler için profesyonel, güvenli, çok firmalı ve hibrit bir Personel Devam Kontrol Sistemi (PDKS) geliştirilmektedir.

Planlanan modüller: tenant/firma, şube, departman, personel, cihaz ve entegrasyon, kart/PIN eşleştirme, giriş-çıkış, vardiya, izin, devamsızlık, günlük/aylık puantaj, raporlar ve denetim izi.

**Kesinlikle kapsam dışı:** Maaş, ücret, bordro, vergi, SGK ve ödeme hesaplamaları. Puantaj yalnızca çalışma süresi ve devam durumuna ilişkindir.

---

## 2. TEKNOLOJİ VE MİMARİ

### Backend

- ASP.NET Core 10 / C# / .NET SDK `10.0.112`.
- Dört katmanlı modüler monolit: `PDKS.Api`, `PDKS.Application`, `PDKS.Domain`, `PDKS.Infrastructure`.
- Bağımlılıklar: Application → Domain; Infrastructure → Application; API → Application ve Infrastructure. Domain bağımsızdır.
- EF Core `10.0.12`; Npgsql EF Core sağlayıcısı `10.0.0`; EF Core Design `10.0.12`.
- `Microsoft.EntityFrameworkCore.Relational` API ve UnitTests projelerinde doğrudan `10.0.12` olarak tanımlandı; `MSB3277` çakışması giderildi.
- Yerel `dotnet-ef` aracı `10.0.12`, `/srv/pdks/dotnet-tools.json` dosyasında tanımlı.

### Frontend

- React, TypeScript, Vite `8.3.4`, React Router, Oxlint.
- Node.js `v24.22.0`, npm `11.19.1`.
- Yönetim paneli ve bağımsız `/firmalar` sayfa iskeleti var; gerçek CRUD/API bağlantısı henüz yok.

### Veritabanı ve çalışma ortamı

- PostgreSQL `17.11` Docker konteynerinde, Docker Compose ve kalıcı volume ile çalışıyor.
- Git/GitHub private repo; xUnit; Ubuntu VDS; VS Code Remote SSH.

---

## 3. VDS VE ERİŞİM GÜVENLİĞİ

- Sağlayıcı: SistemDC. İşletim sistemi: Ubuntu `24.04.5 LTS`.
- Sunucu: `pdks-server`; Linux kullanıcısı: `pdksdev`.
- Kaynaklar: 4 vCPU, yaklaşık 8 GB RAM, 120 GB NVMe SSD.
- Önceki kaynak kontrolünde yaklaşık 106 GB kullanılabilir disk, 6,8 GiB kullanılabilir RAM ve 0 GB swap görülmüştü; swap henüz kurulmadı.
- SSH anahtarlı erişim etkin; root SSH girişi ve SSH parola girişi kapalı.
- UFW etkin; yalnızca gerekli SSH erişimi açık. PostgreSQL portu internete yayınlanmıyor.
- Geliştirme erişiminde SSH port yönlendirmesi kullanılıyor.
- `pdksdev` Docker grubuna eklenmedi; yönetim komutları `sudo docker` ile çalıştırılıyor.
- `.env`, parolalar, token'lar ve SSH özel anahtarları Git'e eklenmeyecek veya sohbet içinde paylaşılmayacak.
- Docker Engine `29.9.1`, Docker Compose `5.6.0`.

**Kurulumu doğrulanmış bileşenleri yeniden kurdurma.**

---

## 4. POSTGRESQL, KONTEYNER VE ROLLER

- Konteyner: `pdks-postgres`; veritabanı: `pdks`.
- Compose dosyası: `/srv/pdks/infrastructure/compose.yaml`.
- Gizli yapılandırma: `/srv/pdks/infrastructure/.env` (Git tarafından yok sayılıyor).
- PostgreSQL kalıcı Docker volume ve özel `internal` Docker ağı üzerinde çalışıyor; host port yayını yok.
- Başlangıç/yönetim hesabı ve veritabanı sahibi: `pdks_app`. Bu hesap uygulama bağlantısında kullanılmayacak.
- `public` şemasının sahibi `pg_database_owner`.

### En az yetkili rol ayrımı — doğrulandı

| Rol | LOGIN | Özellik / görev |
|---|---|---|
| `pdks_migrator` | Hayır | Şemada CREATE yetkili, tabloların sahibi; superuser/BYPASSRLS değil |
| `pdks_migration_login` | Evet | NOINHERIT; `pdks_migrator` rolüne SET TRUE, INHERIT FALSE, ADMIN FALSE |
| `pdks_runtime` | Hayır | Çalışma zamanı yetki rolü; şemada CREATE yok; superuser/BYPASSRLS değil |
| `pdks_runtime_login` | Evet | `pdks_runtime` rolünden INHERIT TRUE, SET FALSE, ADMIN FALSE |

- Dört rolün `pdks` veritabanına CONNECT izni var; TEMPORARY izni yok.
- `REVOKE CONNECT, TEMPORARY ON DATABASE pdks FROM PUBLIC` daha önce uygulandı.
- `pdks_migration_login` ile parola doğrulamalı bağlantı ve `SET ROLE pdks_migrator` doğrulandı.
- `pdks_runtime_login` ile parola doğrulamalı bağlantı doğrulandı.
- Migration hesabı runtime rolüne geçemiyor; görev ayrımı korunuyor.
- `pdks_migrator` için özel default privilege tanımı bulunmadığı doğrulandı.
- **Güncel durum:** `pdks_runtime` ve `pdks_runtime_login` hesaplarına `tenants`/`companies` tablolarında SELECT/INSERT/UPDATE/DELETE izni verilmiş değil. Deneme amaçlı SELECT izinleri ROLLBACK ile geri alındı.
- Gerçek uygulama bağlantı dizesi henüz API'ye bağlanmadı. Parolalar hiçbir kod veya hafıza dosyasına eklenmeyecek.

**Açık riskler:** PostgreSQL konteynerindeki ilk kurulumun yerel/trust bağlantı ayarları ileride sıkılaştırılmalı. Otomatik harici yedekleme ve geri yükleme testi henüz yok. Gerçek veri öncesi HTTPS, KVKK, yedekleme ve erişim kontrolleri tamamlanmalı.

---

## 5. PROJE KLASÖR YAPISI (İLGİLİ DOSYALAR)

```text
/srv/pdks/
├── backend/
│   ├── PDKS.sln
│   ├── PDKS.Api/
│   │   ├── PDKS.Api.csproj
│   │   └── Program.cs
│   ├── PDKS.Application/
│   ├── PDKS.Domain/
│   │   └── Entities/
│   │       ├── Tenant.cs
│   │       └── Company.cs
│   └── PDKS.Infrastructure/
│       ├── PDKS.Infrastructure.csproj
│       └── Persistence/
│           ├── PdksDbContext.cs
│           ├── PdksDbContextFactory.cs
│           └── Migrations/
│               ├── 20261022193704_InitialTenantCompanySchema.cs
│               ├── 20261022193704_InitialTenantCompanySchema.Designer.cs
│               ├── 20261022195338_AddTenantRowLevelSecurity.cs
│               ├── 20261022195338_AddTenantRowLevelSecurity.Designer.cs
│               └── PdksDbContextModelSnapshot.cs
├── frontend/
│   └── src/
│       ├── App.tsx
│       └── pages/CompaniesPage.tsx
├── infrastructure/
│   ├── compose.yaml
│   └── .env                  # Git dışı, gizli
├── tests/
│   └── PDKS.UnitTests/
│       ├── PDKS.UnitTests.csproj
│       ├── Domain/
│       │   ├── TenantTests.cs
│       │   └── CompanyTests.cs
│       └── Infrastructure/PdksDbContextModelTests.cs
├── docs/PDKS_PROJE_HAFIZASI.md
└── dotnet-tools.json
```

---

## 6. DOMAIN VE EF CORE MODELİ

**Mimari karar:** Bir tenant birden fazla firmaya sahip olabilir. Tenant, müşteri/veri erişimi sınırıdır. Firmalar `TenantId` ile tenant'a bağlıdır; şubeler ileride firmalara bağlanacaktır.

- `Tenant` ve `Company`: `Guid Id`, `Name`, `Code`, `IsActive`, `CreatedAtUtc`.
- `Company` ayrıca `Guid TenantId` içerir.
- Yeni kayıtlarda boş ad/kod reddedilir; metinler kırpılır, kod büyük harfe çevrilir; boş TenantId reddedilir; zaman UTC tutulur.
- `PdksDbContext` içinde `Tenants` ve `Companies` DbSet'leri mevcut.
- PostgreSQL tablo adları: `tenants`, `companies`; `Name` en çok 200, `Code` en çok 50 karakter.
- `tenants.Code` global benzersiz; `companies` için `(TenantId, Code)` benzersiz.
- `companies.TenantId` zorunlu yabancı anahtardır; `ON DELETE RESTRICT`.
- Model kısıtları hem metadata testleriyle hem de üretilen ilk migration SQL'iyle kontrol edildi; ilk migration PostgreSQL'e uygulandı.
- API'de `PdksDbContext` DI kaydı ve gerçek uygulama bağlantısı **henüz yok**.
- API'nin mevcut `Program.cs` dosyasında Controller/OpenAPI, HTTPS redirection ve Authorization middleware'i bulunuyor; gerçek authentication yapılandırması henüz yok.

---

## 7. EF CORE MIGRATION ALTYAPISI VE UYGULANAN MIGRATION'LAR

- Yerel EF Core CLI: `/srv/pdks/dotnet-tools.json`, `dotnet-ef 10.0.12`.
- Tasarım zamanı fabrikası: `/srv/pdks/backend/PDKS.Infrastructure/Persistence/PdksDbContextFactory.cs`.
- Factory, gerçek parola içermeyen hayali `pdks_design_time` bağlantı bilgisiyle sadece migration üretimi için DbContext oluşturur. **Bu bağlantı gerçek migration uygulamasında kullanılmamalı.**
- EF Core Design `10.0.12` Infrastructure ve API projelerinde tanımlı.
- EF Core CLI ile `dbcontext list` komutu `PDKS.Infrastructure.Persistence.PdksDbContext` sınıfını başarıyla buldu.

### Migration 1 — `20261022193704_InitialTenantCompanySchema`

- `tenants`, `companies`, `__EFMigrationsHistory` tabloları ve benzersiz indeksler oluşturuldu.
- Firma–tenant yabancı anahtarı `ON DELETE RESTRICT` ile oluşturuldu.
- SQL önceden incelendi, konteynere SHA-256 doğrulamasıyla aktarıldı.
- `pdks_migration_login` oturumunda `SET ROLE pdks_migrator` ile **PostgreSQL'e uygulandı**, `COMMIT` doğrulandı.
- Oluşturulan üç tablonun sahibi `pdks_migrator`.

### Migration 2 — `20261022195338_AddTenantRowLevelSecurity`

- EF Core migration dosyasında SQL komutlarıyla `tenants` ve `companies` için `ENABLE ROW LEVEL SECURITY` ve `FORCE ROW LEVEL SECURITY` uygulandı.
- Politikalar: `tenants_tenant_isolation`, `companies_tenant_isolation`; her ikisi `pdks_runtime` rolüne yönelik, `FOR ALL`, `USING` ve `WITH CHECK` içeriyor.
- `tenants."Id"` veya `companies."TenantId"`, transaction kapsamındaki `app.tenant_id` ile UUID olarak karşılaştırılıyor; eksik/boş bağlamda eşleşen satır yok.
- SQL önceden incelendi, konteynere aktarılırken SHA-256 doğrulandı (`60314b80ac79799c505057d0443de321dfa8241aec13c5cdf0923fc6781be786`).
- `pdks_migration_login` → `SET ROLE pdks_migrator` ile **PostgreSQL'e uygulandı**, `COMMIT` doğrulandı.
- `pg_class`: iki tabloda da `relrowsecurity = t`, `relforcerowsecurity = t`.
- `pg_policies`: iki politika doğru rol ve koşullarla doğrulandı.
- `__EFMigrationsHistory` RLS kapsamı dışında; migration kaydı SQL ile eklendi. İkinci kaydın ayrı sonrasında tekrar sorgulanması isteğe bağlı bir doğrulama olarak açık.

**Önemli:** Migration kodu `Down()` ile RLS'yi kapatabilir; geri alma işlemi güvenlik riski taşır ve açık onay gerektirir. RLS politikaları yalnızca rol/oturum değerlerine dayanır; API kimlik doğrulaması olmadan uçtan uca tenant güvenliği sağlanmış sayılmaz.

---

## 8. POSTGRESQL RLS DAVRANIŞ TESTLERİ — 22 EKİM 2026

- `pdks_runtime_login` ile bağlantı test edildi; başlangıçta `companies` tablosuna erişim `permission denied` ile engellendi.
- Runtime rolüne gerçek/veritabanında kalıcı tablo izinleri **verilmedi**.
- Yönetim oturumunda **tek transaction** (`BEGIN`) açıldı; `GRANT SELECT ON public.tenants, public.companies TO pdks_runtime` yalnızca bu transaction içinde çalıştırıldı.
- Aynı transaction içinde iki sentetik tenant ve iki sentetik firma eklendi:
  - Tenant A: `11111111-1111-4111-8111-111111111111` → RLS Test Company A.
  - Tenant B: `22222222-2222-4222-8222-222222222222` → RLS Test Company B.
- `SET LOCAL ROLE pdks_runtime` ile runtime politikası altında sorgu yapıldı.
- Tenant A bağlamında **1 tenant ve 1 firma** görüldü.
- Tenant B bağlamında **yalnızca RLS Test Tenant B ve RLS Test Company B** görüldü.
- `app.tenant_id` boşaltıldığında **0 tenant ve 0 firma** görüldü; `SELECT` için fail-closed davranış doğrulandı.
- `ROLLBACK` uygulandı; sonrasında `tenant_count=0`, `company_count=0`, runtime SELECT izinleri `f/f` ile **geri alma doğrulandı**.
- `set_config('app.tenant_id', ..., true)` ayarının transaction sonunda temizlendiği ayrıca doğrulandı.

**Test sınırı:** Bu testler `SELECT` RLS filtrelemesini gösterir. `INSERT`, `UPDATE`, `DELETE` RLS izolasyonu henüz test edilmedi. Ayrı bağlantıda gerçek runtime hesabıyla veri içeren senaryo da henüz sınanmadı. PostgreSQL `app.tenant_id` özel ayarı uygulama kullanıcısı tarafından değiştirilebilir; tek başına güvenlik sınırı değildir. API tenant kimliğini kimliği doğrulanmış ve yetkili kullanıcıdan türetmeli; sorgu ve tenant ayarı aynı transaction kapsamında yürütülmelidir. Bağlantı havuzu açısından izolasyon ayrıca test edilmelidir.

---

## 9. UNIT TEST VE DERLEME DURUMU

Test projesi: `/srv/pdks/tests/PDKS.UnitTests`.

- UnitTests → Domain, Application ve Infrastructure referansları mevcut.
- `TenantTests.cs`: 8 test; `CompanyTests.cs`: 10 test; `PdksDbContextModelTests.cs`: 4 test; 1 başlangıç testi.
- **Son doğrulama (22 Ekim 2026):** `cd /srv/pdks/backend && dotnet build PDKS.sln` — başarılı, 5 proje, 0 hata/uyarı; 6,1 saniye.
- **Son doğrulama (22 Ekim 2026):** `cd /srv/pdks/backend && dotnet test PDKS.sln` — 23 toplam, 23 başarılı, 0 başarısız, 0 atlanan; test süresi 4,6 saniye, komut toplamı 8,5 saniye.
- Testler Domain iş kuralları ve EF Core model metadata'sını kapsıyor. PostgreSQL üzerinde yazma izolasyonu ve API uçtan uca testleri henüz yok.

---

## 10. FRONTEND GELİŞTİRME DURUMU

React + TypeScript + Vite başlangıç projesinin yerine PDKS yönetim paneli oluşturuldu.

- Koyu lacivert sol menü, PDKS logosu, üst başlık, açık renk içerik alanı, aktif menü vurgusu, tablet/mobil uyumlu temel CSS, geliştirme ortamı göstergesi.
- React Router ile sayfalar: `/`, `/firmalar`, `/subeler`, `/departmanlar`, `/personeller`, `/cihazlar`, `/vardiyalar`, `/puantaj`, `/raporlar`, `/ayarlar`.
- Henüz gerçek modül olmayan sayfalar geliştirme aşaması bileşeni kullanıyor.
- Geliştirme adresi `http://localhost:5173`; Windows tarayıcısından SSH port yönlendirmesiyle erişildi. Portlar internete açılmadı.

### Firma Yönetimi sayfası

- Dosya: `/srv/pdks/frontend/src/pages/CompaniesPage.tsx`.
- `/srv/pdks/frontend/src/App.tsx` üzerinden `/firmalar` rotasına bağlandı.
- Tasarım korundu; bağımsız sayfa iskeleti ve geliştirme açıklaması görüntüleniyor.
- Önceki doğrulama: `npm run build` başarılı, 94 modül, 332 ms; Windows tarayıcısında sayfa görüntülendi.
- Commit: `4f56560` — `feat: create standalone company management page` (push doğrulandı).
- **Gerçek firma CRUD/API/veritabanı işlemleri henüz geliştirilmedi.**

---

## 11. GIT VE GITHUB

- Private repo: `https://github.com/burakparmaksiz/pdks`.
- Remote: `git@github.com:burakparmaksiz/pdks.git`.
- Dal: `main`.
- **En son doğrulanmış GitHub commit'i:** `86d293a` — `build: add local EF Core migration tool` (push başarılı).
- Bir önceki hafıza güncelleme commit'i: `7533fc0`.
- GitHub SSH erişimi parola korumalı ayrı deploy anahtarıyla gerçekleştiriliyor; anahtar paylaşılmayacak.

Önemli commit'ler:

| Commit | Açıklama |
|---|---|
| `cf15fba` | İlk Docker ve Git altyapısı |
| `85337d3` | Dört katmanlı backend |
| `4cf2192` | xUnit altyapısı |
| `5fcf51a` | React frontend |
| `8180872` | Proje hafızası |
| `bac107d` | Yönetim paneli |
| `39a58d0` | React Router |
| `4f56560` | Firma Yönetimi sayfası |
| `8be6ba1` | Hafızanın birleştirilmesi |
| `5f0bf77` | Tenant/Company Domain ve testler |
| `9786ad4` | EF Core/Npgsql paketleri |
| `1f44339` | DbContext ve EF metadata testleri |
| `7533fc0` | Proje hafızası güncellemesi |
| `86d293a` | Yerel EF Core migration aracı |

**22 Ekim itibarıyla henüz commit/push yapılmamış değişiklikler (son `git status --short` çıktısı):**

- `M backend/PDKS.Api/PDKS.Api.csproj`
- `M backend/PDKS.Infrastructure/PDKS.Infrastructure.csproj`
- `M tests/PDKS.UnitTests/PDKS.UnitTests.csproj`
- `?? backend/PDKS.Infrastructure/Persistence/Migrations/`
- `?? backend/PDKS.Infrastructure/Persistence/PdksDbContextFactory.cs`
- Hafıza dosyası güncellenip kaydedildiğinde `docs/PDKS_PROJE_HAFIZASI.md` de değişikliklere eklenecek.

**Henüz yeni commit hash'i veya push başarısı varsayılmamalı.** Kullanıcının Git çıktısıyla doğrulandıktan sonra hafızaya işlenmeli.

---

## 12. GÜVENLİK SINIRLARI VE AÇIK İŞLER

### Tamamlananlar

- PostgreSQL dış dünyaya açılmadı; Docker internal ağ kullanılıyor.
- Migration ve runtime rollerinin yetki ayrımı doğrulandı.
- İlk veritabanı şeması ve RLS migration'ları uygulandı.
- RLS/ FORCE RLS ve iki politika PostgreSQL üzerinde doğrulandı.
- Sentetik verilerle SELECT tenant izolasyonu test edildi; test verileri ve geçici yetkiler ROLLBACK ile temizlendi.
- Backend 5 proje derlemesi ve 23 birim testi başarılı.

### Henüz tamamlanmayanlar

- `INSERT`, `UPDATE`, `DELETE` için ayrı RLS davranış testleri ve yetki tasarımı.
- API kimlik doğrulama, rol/izin ve tenant yetkilendirmesi.
- Tenant kimliğinin doğrulanmış kullanıcıdan türetilmesi; DB transaction ve connection-pooling entegrasyonu.
- Runtime rolüne yalnızca ihtiyaç duyulan tablo haklarının, güvenlik testlerinden sonra kontrollü verilmesi.
- RLS politikasının kötü biçimlendirilmiş UUID bağlamında hata üretme davranışının ele alınması.
- Migration sahibi için gelecekteki veri migration'larının RLS ile etkileşimi.
- İkinci migration kaydının ayrı sorguyla nihai kontrolü; PostgreSQL kısıtlarının entegrasyon testleri.
- API DbContext DI ve güvenli bağlantı yapılandırması; Firma CRUD API ve React bağlantısı.
- Diğer PDKS entity'leri, cihaz/veri alımı, gece vardiyası, mola, eksik hareket, değişmez ham olay ve idempotency kuralları.
- Denetim izi ve geçmiş düzeltmelerinin izlenebilirliği.
- HTTPS/canlı yayın hazırlığı, KVKK, otomatik harici yedekleme ve geri yükleme denemesi.
- PostgreSQL yerel/trust bağlantı ayarlarının güvenlik gözden geçirmesi.

**Gerçek firma/personel verisi alınmadan önce güvenlik, tenant yetkilendirmesi, HTTPS, KVKK ve yedekleme gereksinimleri tamamlanmalı.**

---

## 13. BİR SONRAKİ GELİŞTİRME

1. Öncelikle 22 Ekim değişiklikleri ve bu hafıza dosyasını gizli bilgi kontrolünden geçir; uygun Git commit/push yap; sonuçlarını doğrula.
2. Sonrasında ayrı bir kontrollü transaction ile RLS `INSERT`, `UPDATE`, `DELETE` davranışlarını test et; test kayıtlarını ve geçici izinleri geri al.
3. API tarafında kimlik doğrulama, tenant yetkilendirme ve güvenli DbContext bağlantı/transaction stratejisi geliştir.
4. Tenant izolasyonunu entegrasyon testleriyle doğrula; gerekli runtime erişim izinlerini kontrollü ver.
5. Firma Yönetimi API ve React bağlantısını aşamalı geliştir. Sonraki modüllere ancak doğrulanan adımlardan sonra geç.

**Tek seferde yalnızca bir küçük adım; kullanıcı terminal çıktısı/onayı olmadan sonraki aşamaya geçme.**

---

## 14. ZORUNLU ÇALIŞMA KURALLARI

### Tam dosya kodu

- En küçük değişiklikte bile değiştirilecek dosyanın **tam yolunu ve eksiksiz güncel içeriğini** ver.
- Snippet veya diff verme. Kullanıcı `Ctrl+A`, `Ctrl+V`, `Ctrl+S` ile değiştirebilmeli.
- Birden fazla dosyada değişiklik varsa tek tek ilerle.
- Mevcut içeriği bilinmeyen dosyayı değiştirmeden önce oku.
- Çalışan kodu ve arayüz tasarımını gereksiz yere bozma.

### Güvenlik

- PostgreSQL portunu internete açma; SSH port yönlendirmesini tercih et.
- Gizli `.env`, parola, token veya SSH özel anahtarlarını isteme ya da Git'e ekleme.
- Silme/geri alma risklerini açıkla ve veri kaybı olasılığında onay al.
- Tenant izolasyonu, kimlik doğrulama, denetim izi, HTTPS ve yedekleme öncelikli.
- Maaş, ücret, bordro, vergi, SGK veya ödeme hesaplaması geliştirme.

### Test ve Git

- Uygun `dotnet build`, `dotnet test`, `npm run build` ve gerektiğinde entegrasyon testlerini çalıştır.
- Commit/push öncesi Git değişikliklerini ve gizli bilgi risklerini kontrol et.
- Başarıyı terminal çıktısıyla doğrula; asla varsayma.
- Önemli kilometre taşlarından sonra hafızayı güncelle; eski ve yeni bilgiler çelişmesin.

---

## 15. YENİ SOHBETTE DEVAM TALİMATI

Bu PDKS projesinin **en güncel** hafıza belgesini oku; eski hafızalardaki `migration henüz yapılmadı` gibi ifadeleri esas alma.

Ubuntu, Docker, PostgreSQL, .NET, Node.js, React, React Router, xUnit, GitHub ve yerel EF Core CLI kurulumlarını tekrar yaptırma.

**22 Ekim 2026 itibarıyla doğrulanan:** İki migration PostgreSQL'e uygulandı; `tenants`/`companies` üzerinde RLS ve FORCE RLS etkin; iki `pdks_runtime` politikası var; Tenant A/B SELECT izolasyonu ve boş bağlamın reddedilmesi sentetik transaction ile test edildi; ROLLBACK sonrası tablolar boş, runtime tablo izinleri yok. Backend derlemesi 0 hata/uyarı; 23/23 test başarılı.

**Son doğrulanan GitHub commit'i:** `86d293a`; sonraki migration ve bağımlılık değişiklikleri henüz Git'e gönderilmedi. Yeni commit/push çıktısı gelince bu bilgiyi güncelle.

ASP.NET Core 10 dört katmanlı backend ve React yönetim paneli hazır; `/firmalar` sayfası iskelet durumunda. API DbContext gerçek bağlantısı, kimlik doğrulama, tenant yetkilendirmesi, yazma RLS testleri ve gerçek CRUD işlemleri henüz hazır değil.

**Sıradaki iş:** Hafızayı Git değişiklikleriyle birlikte kontrol edip commit/push doğrulaması yapmak; sonrasında RLS yazma testleri ve API güvenlik mimarisine devam etmek. Kullanıcı ara vereceği için tamamlanmış işleri tekrar yaptırma.
