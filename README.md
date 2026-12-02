# Süt Defteri

C# (.NET 9 / ASP.NET Core MVC) ve PostgreSQL 16 ile hazırlanmış BMT-311 projesi. Hayvan, süt, aşı ve gelir-gider kayıtları ile dört rapor ekranı içerir.

## Kurulum

1. pgAdmin'de boş bir `sutdefteridb` veritabanı oluşturun. Query Tool'da önce `Veritabani/sema.sql`, ardından `Veritabani/sp_trigger_ornek_veri.sql` çalıştırın. Sekiz tablonun zaten bulunduğu mevcut Süt Defteri veritabanı için ikinci dosya yeterlidir.
2. PostgreSQL bilgilerini PowerShell oturumunda aşağıdaki örneğe göre girin. Projedeki yerel geliştirme ayarı bu bilgisayarın mevcut bağlantısını kullanır. Kendi PostgreSQL kurulumunuzda portu kontrol edin.

```powershell
$env:ConnectionStrings__SutDefteri = 'Host=localhost;Port=5433;Database=sutdefteridb;Username=postgres;Password=KENDI_PAROLANIZ'
dotnet run --project SutDefteri
```

3. Tarayıcıda `http://localhost:5115` adresini açın. İlk çalıştırmada kullanıcı tablosu boşsa `admin` ve `personel` hesapları `123456` örnek parolasıyla oluşturulur.

Yönetici kayıtları silebilir ve kullanıcıları yönetebilir. Personel kayıt ekleyebilir, listeleyebilir, düzenleyebilir, arayabilir ve raporları açabilir.
