# Sonora Records

Müzik prodüksiyon ve sanatçı yönetim sistemi. ASP.NET MVC 5 ile yazılmış bir web projesi.

- **Yönetici** sanatçı, albüm, şarkı ve etkinlikleri ekler, düzenler, siler ve bilet siparişlerini onaylar.
- **Üye** etkinliklere bilet siparişi verir ve siparişlerinin durumunu takip eder.

## Kullanılanlar

- ASP.NET MVC 5, C#, .NET Framework 4.8
- Entity Framework 6 ve SQL Server LocalDB
- Razor, Bootstrap 5, CSS, JavaScript

## Çalıştırma

1. Visual Studio'da `SonoraRecords.slnx` dosyasını aç. NuGet paketleri ilk derlemede iner.
2. `SonoraRecords/Database/SonoraDB.sql` dosyasını `(localdb)\MSSQLLocalDB` sunucusunda çalıştır. `SonoraDB` veritabanı, tablolar ve örnek kayıtlar oluşur.
3. `SonoraRecords/Web.config` içindeki bağlantı satırında `AttachDbFilename=|DataDirectory|\SonoraDB.mdf` yerine `Initial Catalog=SonoraDB` yaz.
4. **Ctrl + F5** ile başlat.

Veritabanı dosyası (`.mdf`) repoda yok, bu yüzden 2 ve 3. adımlar gerekli.

## Deneme hesapları

SQL dosyası iki örnek hesap ekler. Sadece yerel deneme içindir.

| Rol | Giriş | Parola |
|---|---|---|
| Yönetici | `admin` | `123` |
| Üye | `uye@sonora.com` | `123` |

## Klasörler

| Klasör | İçerik |
|---|---|
| `Models` | Veri sınıfları ve doğrulama kuralları |
| `Views` | Razor sayfaları |
| `Controllers` | İstekleri karşılayan sınıflar |
| `Filters` | Rol kontrolü |
| `Database` | Tabloları kuran SQL dosyası |
