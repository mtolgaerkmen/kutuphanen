# KütüpHanen

KütüpHanen, ASP.NET Core MVC ile geliştirilmiş bir kütüphane ve kitap talep yönetimi uygulamasıdır. Kullanıcılar kitapları listeler ve stoktaki kitaplar için talep oluşturur. Yöneticiler talepleri kabul veya reddeder, kullanıcıya not yazar ve kitap stoklarını yönetir.

## Özellikler

- E-posta ve şifre ile giriş
- Rol bilgisini oturumda saklama
- Kitapları kategori, yazar, sayfa sayısı ve stok adedi ile listeleme
- Stoktaki kitaplar için talep oluşturma
- Bekleyen talepten vazgeçme
- Kullanıcının kendi taleplerini, durumlarını ve yönetici notlarını görme
- Sonuçlanan talepler için bildirim gösterme
- Yönetici için yeni kitap ekleme, stok güncelleme ve kitap silme
- Yönetici için talepleri kabul etme veya reddetme ve not yazma
- Kabul edilen talepte stoktan bir adet düşme

## Kullanılan teknolojiler

- C# ve ASP.NET Core MVC
- .NET 10
- Entity Framework Core 9.0.9
- Microsoft SQL Server LocalDB
- Razor Views, Bootstrap ve jQuery

## Gereksinimler

- .NET 10 SDK
- Windows üzerinde SQL Server Express LocalDB
- İsteğe bağlı: `dotnet-ef` komut satırı aracı (9.0.9)

## Kurulum

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/mtolgaerkmen/WebApplication1.git
   cd WebApplication1
   ```

2. Bağlantı dizesi `WebApplication1/appsettings.Development.json` dosyasında tanımlıdır:

   ```text
   Server=(localdb)\mssqllocaldb;Database=KutuphaneMvcDb;Trusted_Connection=True;MultipleActiveResultSets=true
   ```

3. Veritabanını oluşturmak için migration'ları uygulayın.

   Visual Studio'da çözümü açıp Package Manager Console içinde:

   ```powershell
   Update-Database
   ```

   Komut satırında:

   ```bash
   dotnet tool install --global dotnet-ef --version 9.0.9
   dotnet ef database update --project WebApplication1/WebApplication1.csproj
   ```

4. Uygulamayı başlatın:

   ```bash
   dotnet run --project WebApplication1/WebApplication1.csproj --launch-profile https
   ```

   Terminalde yazan adresi açın. Varsayılan adres `https://localhost:7135` olur.

## Veritabanı ve ilk kayıtlar

Uygulama migration'ları otomatik çalıştırmaz ve başlangıç verisi eklemez. İlk çalıştırmadan önce veritabanına şu kayıtları ekleyin:

- `Roller` tablosuna `Yönetici` rolü ve üye rolü. Yönetici rolünün adı tam olarak `Yönetici` olmalıdır.
- `Kullanicilar` tablosuna hesaplar ve her hesap için rol kaydı. Kayıt olma ekranı yoktur.
- `Kategoriler` ve `Yazarlar` tablolarına en az birer kayıt.
- `Kitaplar` tablosuna kitap kayıtları veya yönetici hesabı ile uygulamadan yeni kitap.

## Kullanım

### Üye

1. Veritabanındaki bir hesapla giriş yapın.
2. **Kitaplar** sayfasında stoktaki bir kitap için **Talep Et** düğmesine basın.
3. Bekleyen talep için **Vazgeç** düğmesi görünür.
4. **Taleplerim** sayfasında talebin durumunu, yönetici notunu ve sonuç tarihini görebilirsiniz.

### Yönetici

1. Rolü `Yönetici` olan bir hesapla giriş yapın.
2. **Kitaplar** sayfasında kitap ekleyebilir, stok güncelleyebilir ve kitap silebilirsiniz.
3. **Talepler** sayfasında bekleyen talebi kabul veya reddedebilir ve not yazabilirsiniz.
4. Talep kabul edilirse kitabın stoğu bir azalır. Talep reddedilirse stok değişmez.

## Proje yapısı

```text
WebApplication1/
├─ Controllers/       Giriş, ana sayfa ve talep işlemleri
├─ Models/            Veri modelleri, AppDbContext ve KitapController
├─ Views/             Razor sayfaları
├─ Migrations/        Entity Framework Core migration dosyaları
├─ wwwroot/           CSS, JavaScript ve üçüncü parti dosyalar
├─ Program.cs         Uygulama başlangıç ayarları
├─ appsettings.json
└─ appsettings.Development.json
```

## Notlar

- Projede dosya yükleme özelliği yoktur.
- Veritabanı ve kullanıcı kayıtları depoya dahil değildir.
- Bu sürümde şifreler veritabanında düz metin olarak tutulur. Gerçek kullanımda şifrelerin hash'lenmesi gerekir.
