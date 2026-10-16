## Son gelişmeler — 16 Ekim 2026

- ASP.NET Core 10 backend dört katmanlı mimarisi oluşturuldu ve başarıyla derlendi.
- `PDKS.Api`, `PDKS.Application`, `PDKS.Domain`, `PDKS.Infrastructure` projeleri hazır.
- xUnit test projesi oluşturuldu, Domain ve Application referansları eklendi.
- İlk otomatik test başarılı: 1 başarılı, 0 başarısız.
- React + TypeScript frontend, Vite 8.3.4 ile oluşturuldu.
- Oxlint yapılandırması mevcut.
- React geliştirme sunucusu VS Code SSH port yönlendirmesi üzerinden Windows tarayıcısında açıldı.
- `npm run build` başarılı.
- Frontend Git commit'i: `5fcf51a`.
- `5fcf51a` commit'i GitHub özel deposundaki `main` dalına başarıyla gönderildi.
- Henüz gerçek PDKS ekranları, EF Core bağlantısı ve veritabanı tabloları geliştirilmedi.
- Swap ve otomatik harici veritabanı yedeklemesi henüz kurulmadı.

**Sıradaki aşama:** React başlangıç ekranını gerçek PDKS yönetim paneline dönüştürmek; ardından frontend/backend entegrasyonu ve PostgreSQL veri modellerine geçmek.

10. Güncel ilerleme — 16 Ekim 2026

Tamamlanan geliştirmeler

ASP.NET Core 10 dört katmanlı backend mimarisi oluşturuldu.

PDKS.Api, PDKS.Application, PDKS.Domain, PDKS.Infrastructure projeleri PDKS.sln çözümünde mevcut.

Katmanlar arası proje referansları kuruldu ve derleme başarılı.

xUnit test projesi tests/PDKS.UnitTests altında oluşturuldu.

Test projesi Domain ve Application katmanlarına bağlandı.

dotnet test PDKS.sln başarılı: 1 test geçti, 0 test başarısız.

React + TypeScript frontend, Vite 8.3.4 ve Oxlint ile /srv/pdks/frontend altında oluşturuldu.

Node.js v24.22.0 ve npm 11.19.1 kullanılıyor.

React arayüzü VS Code SSH port yönlendirmesiyle Windows tarayıcısından açıldı.

npm run build başarılı.

GitHub özel deposu: burakparmaksiz/pdks.

Son Git commit'i: 5fcf51a — feat: initialize React TypeScript frontend.

5fcf51a commit'i GitHub main dalına başarıyla gönderildi.

Henüz tamamlanmayanlar

React başlangıç sayfası henüz gerçek PDKS yönetim paneline dönüştürülmedi.

EF Core 10, Npgsql, migration ve PostgreSQL uygulama bağlantısı kurulmadı.

Firma, şube, departman, personel ve vardiya modelleri henüz oluşturulmadı.

Kimlik doğrulama ve yetkilendirme sistemi henüz kurulmadı.

Otomatik harici PostgreSQL yedeklemesi ve kurtarma testi yapılmadı.

HTTPS ve canlı yayın yapılandırması tamamlanmadı.

Swap henüz oluşturulmadı.

Sıradaki geliştirme

Güncel proje hafızasını GitHub'a kaydet.

React başlangıç ekranını temizle ve PDKS arayüzünün temel yapısını oluştur.

Frontend ile ASP.NET Core API arasındaki geliştirme bağlantısını yapılandır.

PostgreSQL için güvenli uygulama rolü ve EF Core altyapısını kur.

Firma, şube, departman ve personel modüllerini geliştirmeye başla.

Çalışma kuralı: Tamamlanan kurulumları tekrarlama. Komutları tek tek ver, kullanıcıdan sonuç almadan sonraki adıma geçme. Maaş ve bordro geliştirme.

11. PDKS Yönetim Paneli — 16 Ekim 2026

Tamamlanan işlemler

React + TypeScript + Vite üzerinde ilk PDKS yönetim paneli oluşturuldu.

frontend/src/App.tsx dosyası Vite başlangıç ekranından PDKS yönetim paneline dönüştürüldü.

frontend/src/App.css ile koyu lacivert sol menü, üst başlık, içerik alanı ve mobil uyumlu temel görünüm oluşturuldu.

frontend/src/index.css genel uygulama stilleri için düzenlendi.

Genel Bakış, Firmalar, Şubeler, Departmanlar, Personeller, Cihazlar, Vardiyalar, Puantaj, Raporlar ve Ayarlar menüleri eklendi.

Menü seçimi React state üzerinden çalışıyor; henüz gerçek sayfa yönlendirmesi bulunmuyor.

Arayüz Windows tarayıcısında VS Code SSH port yönlendirmesi üzerinden başarıyla görüntülendi.

npm run build başarılı.

Git commit: bac107d — feat: create PDKS admin dashboard layout.

bac107d commit'i GitHub özel deposundaki main dalına başarıyla gönderildi.

Henüz yapılmayanlar

Gerçek PDKS sayfaları ve formları oluşturulmadı.

React Router kurulmadı.

Frontend ile ASP.NET Core API bağlantısı kurulmadı.

EF Core 10 ve PostgreSQL veri modelleri henüz hazırlanmadı.

Kimlik doğrulama, kullanıcı yetkileri ve tenant izolasyonu uygulanmadı.

Gerçek personel verileri kullanılmıyor.

HTTPS, harici yedekleme ve canlı yayın yapılandırması tamamlanmadı.

Sıradaki geliştirme

Menüleri gerçek sayfa yönlendirmelerine dönüştürmek, ortak arayüz bileşenlerini ayırmak ve ilk firma yönetimi modülünün altyapısını hazırlamak.

Güvenlik: Geliştirme portları yalnızca SSH tüneli üzerinden erişilebilir kalmalı. PostgreSQL internete açılmamalı. Maaş ve bordro geliştirilmemeli.

## 12. React Router ve Zorunlu Kod Paylaşım Kuralı — 16 Ekim 2026

### Tamamlanan geliştirmeler

- React Router `react-router` paketi kuruldu.
- `frontend/src/main.tsx` içerisine `BrowserRouter` eklendi.
- `frontend/src/App.tsx` içerisinde `NavLink`, `Routes`, `Route` ve `Navigate` kullanılarak gerçek URL tabanlı sayfa yönlendirmeleri oluşturuldu.
- Genel Bakış, Firmalar, Şubeler, Departmanlar, Personeller, Cihazlar, Vardiyalar, Puantaj, Raporlar ve Ayarlar sayfa adresleri tanımlandı.
- `frontend/src/App.css` bağlantı stilleri React Router ile uyumlu hâle getirildi.
- `/personeller` gibi sayfa adresleri Windows tarayıcısında test edildi.
- `npm run build` başarıyla tamamlandı.
- Git commit: `39a58d0` — `feat: implement PDKS dashboard routing`.
- `39a58d0` commit'i GitHub özel deposundaki `main` dalına başarıyla gönderildi.

### ZORUNLU — Kod paylaşım ve geliştirme kuralı

**Kullanıcının açık talimatı: En küçük kod değişikliğinde bile ilgili dosyanın eksiksiz ve güncel kodu verilmelidir.**

- Yalnızca değişen satırları, kod parçalarını veya diff gösterme.
- Değiştirilecek dosyanın tam yolunu belirt.
- Dosyanın bütün içeriğini, çalışmaya hazır son sürümüyle paylaş.
- Kullanıcı `Ctrl + A` ve `Ctrl + V` yaparak dosyanın tamamını değiştirebilmeli.
- Birden fazla dosya değişecekse dosyaları ayrı ayrı ve sırayla ver.
- Her adımın sonucunu kullanıcıdan almadan sonraki adıma geçme.
- Mevcut çalışan kodları ve tasarımı gereksiz yere bozma.
- Kod değişikliklerinden sonra derleme veya uygun testleri yaptır.
- Önemli geliştirmeler tamamlandığında proje hafızasını güncelle.
- Maaş ve bordro geliştirme.

### Sıradaki geliştirme

React sayfalarını ayrı bileşenlere ayırmak ve ilk gerçek Firma Yönetimi modülünü geliştirmeye başlamak. Backend tarafında EF Core 10, PostgreSQL bağlantısı, yetki ayrımı ve veritabanı modelleri henüz oluşturulmadı.