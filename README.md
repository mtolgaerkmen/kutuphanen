# KütüpHanen

Kütüphanedeki kitap stoklarını ve kullanıcı taleplerini yöneten bir ASP.NET Core MVC uygulaması. Kullanıcılar giriş yaptıktan sonra kitapları görebilir ve stokta olan bir kitap için talep açabilir. Yönetici hesabı kitap ekleyip stok güncelleyebilir, kitap silebilir; gelen talepleri kabul veya reddeder ve kullanıcıya not yazar. Kabul edilen talepte kitabın stoğu bir azalır. Veriler SQL Server LocalDB üzerinde Entity Framework Core ile saklanır.

## Gereksinimler

- .NET 10 SDK
- Windows üzerinde SQL Server Express LocalDB
- Komut satırından migration uygulanacaksa `dotnet-ef` 9.0.9

## Kurulum

Depoyu klonlayıp proje klasörüne girin.

```bash
git clone https://github.com/mtolgaerkmen/kutuphanen.git
cd kutuphanen
```

Bağlantı dizesi `WebApplication1/appsettings.Development.json` dosyasında tanımlı:

```text
Server=(localdb)\mssqllocaldb;Database=KutuphaneMvcDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

Veritabanı tablolarını oluşturmak için Visual Studio'da Package Manager Console üzerinden `Update-Database` komutunu çalıştırın. Komut satırını tercih ederseniz:

```bash
dotnet tool install --global dotnet-ef --version 9.0.9
dotnet ef database update --project WebApplication1/WebApplication1.csproj
```

Uygulamayı başlatın:

```bash
dotnet run --project WebApplication1/WebApplication1.csproj --launch-profile https
```

Uygulama varsayılan olarak `https://localhost:7135` adresinde açılır. Kök adres giriş sayfasına gider.

## İlk kayıtlar

Migration'lar tabloları oluşturur, içlerine kayıt eklemez. İlk çalıştırmadan önce `Roller` tablosuna `Yönetici` rolünü ekleyin. Yönetici kontrolü bu adla yapıldığı için büyük/küçük harf ve `İ` karakteri değişmemeli. Bu rolün dışındaki roller üye olarak çalışır.

`Kullanicilar` tablosuna en az bir yönetici ve bir üye hesabı ekleyin. Hesabın `RolId` alanı `Roller` tablosundaki ilgili satırı göstermeli. `Sifre` alanına girişte kullanılacak şifreyi düz metin yazın. Uygulamada kayıt olma ekranı yok.

Kitap eklemeden önce `Kategoriler` ve `Yazarlar` tablolarında en az birer kayıt bulunmalı. Kitapları yönetici hesabıyla `Kitaplar` sayfasından ekleyebilirsiniz.

## Talep akışı

Üye, `Kitaplar` sayfasında stokta olan bir kitabın yanındaki `Talep Et` düğmesine basar. İstek `TalepController.Olustur` metoduna gelir. Sunucu kitabın stoğunu ve aynı kullanıcının bu kitap için bekleyen talebi olup olmadığını kontrol eder. Uygun durumda `KitapTalepleri` tablosuna `Beklemede` durumunda yeni bir satır eklenir.

Bekleyen talep, kitap satırında `Talebiniz beklemede` etiketiyle görünür. Üye buradaki `Vazgeç` düğmesiyle talebi `Vazgecildi` durumuna getirebilir. `Taleplerim` sayfası kullanıcının yalnızca kendi taleplerini listeler. Talep durumu, yönetici notu ve sonuç tarihi bu sayfada görünür.

Yönetici, `Talepler` sayfasında bekleyen talepleri üstte görür. `Kabul Et` veya `Reddet` düğmesiyle birlikte isteğe bağlı bir not yazabilir. Kabul işlemi talebin durumunu `Onaylandi` yapar ve `Kitaplar.StokAdedi` değerini bir azaltır. Bu iki değişiklik aynı veritabanı transaction'ı içinde kaydedilir. Reddetme işlemi stoğu değiştirmez. Not boş bırakılırsa `Talebiniz onaylandı.` ya da `Talebiniz reddedildi.` metni kaydedilir.

Sonuçlanan talep `KullaniciGorduMu = false` değeriyle işaretlenir. Kullanıcı `Taleplerim` sayfasını açtığında yeni sonuç bildirimi gösterilir ve talep okundu olarak güncellenir.

## Veritabanı

`AppDbContext` altı tabloyu yönetir: `Roller`, `Kullanicilar`, `Kategoriler`, `Yazarlar`, `Kitaplar` ve `KitapTalepleri`. `Kitaplar` bir kategoriye ve bir yazara bağlıdır. `KitapTalepleri` bir kitap ve bir kullanıcıyı gösterir; talep durumu, yönetici notu, talep tarihi, sonuç tarihi ve kullanıcının sonucu görüp görmediği bilgisini tutar.

## Proje yapısı

```text
WebApplication1/
├─ Controllers/       HesapController, HomeController, TalepController
├─ Models/            Veri modelleri, AppDbContext, KitapController
├─ Views/             Razor sayfaları
├─ Migrations/        Entity Framework Core migration dosyaları
├─ wwwroot/           CSS, JavaScript ve Bootstrap/jQuery dosyaları
├─ Program.cs         Uygulama başlangıç ayarları
├─ appsettings.json
└─ appsettings.Development.json
```

Kitap işlemlerini yapan `KitapController.cs` `Models` klasöründe bulunur. Giriş işlemleri `Controllers/HesapController.cs`, talep işlemleri `Controllers/TalepController.cs` içinde.

## Sınırlar

Uygulamada kayıt olma ekranı ve dosya yükleme yoktur. Hesaplar veritabanına elle eklenir; şifreler düz metin olarak saklanır ve girişte düz metin karşılaştırılır. Migration'lar uygulama açılırken otomatik çalışmadığı için veritabanı kurulum sırasında bir kez güncellenmelidir.
