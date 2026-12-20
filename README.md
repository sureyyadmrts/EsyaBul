# EşyaBul

EşyaBul, okulda kaybolan ve bulunan eşyaları takip etmek için geliştirilmiş bir Windows masaüstü uygulamasıdır. Kayıtları ekleyebilir, listeleyebilir, düzenleyebilir ve silebilirsin. Arama alanı ve filtreler, kayıtları eşya adına, açıklamaya, yere, türe, kategoriye ve duruma göre bulmayı kolaylaştırır.

## Çalıştırma

1. Windows’ta Visual Studio 2026 ve **.NET masaüstü geliştirme** iş yükünü kur. Uygulama .NET 10’u hedefler ve çalıştırmak için .NET 10 Desktop Runtime gerekir.
2. DevExpress WinForms deneme veya lisans anahtarını bilgisayarına kaydet. Bu proje `DevExpress.Win.Grid` 26.2.3 kullanır. [DevExpress lisans kaydı](https://docs.devexpress.com/GeneralInformation/405494/trial-register/set-up-your-dev-express-license-key?v=26.2)
3. `EsyaBul.sln` dosyasını aç. `EsyaBul.Desktop` projesini başlangıç projesi olarak seç ve **F5** tuşuna bas. Visual Studio, NuGet paketlerini geri yükler.

Komut satırından derleyip açmak için aşağıdaki komutları çalıştır.

```powershell
dotnet build EsyaBul.sln
dotnet run --project EsyaBul.Desktop
```

İlk açılışta SQLite dosyası `%LOCALAPPDATA%\EsyaBul\esyabul.sqlite` konumunda oluşturulur. Başlangıçta kategoriler hazır gelir. Kayıtları uygulamadan ekleyebilirsin.

## Veri ve sınıf yapısı

| Tablo | Alanlar |
| --- | --- |
| `Categories` | `Id` (birincil anahtar), `Name` |
| `Items` | `Id`, `CategoryId` (yabancı anahtar), `Kind`, `Status`, `Title`, `Description`, `Location`, `EventDate` |

Bir kategoriye birden fazla eşya kaydı bağlanabilir. `MainForm` DevExpress kontrollerini yönetir. `ItemService` kayıt kurallarını uygular. `SqliteItemRepository`, `IItemRepository` arayüzü üzerinden okuma ve yazma işlemlerini gerçekleştirir.

`MatchService`, seçilen açık kayıp kaydı aynı kategorideki açık bulunan kayıtlarla karşılaştırır. ML.NET başlıkları ve açıklamaları sayısal vektörlere dönüştürür. Kosinüs benzerliği en yüksek olan, eşik üstündeki en fazla üç kayıt önerilir. Gösterilen yüzde metin benzerliğini ifade eder. [ML.NET metin dönüşümleri](https://learn.microsoft.com/dotnet/machine-learning/resources/transforms)

## Canlı demo

1. **Kayıp** türünde, **Matara ve yemek kapları** kategorisinde **Mavi suluk** kaydını oluştur. Açıklamaya “Kapakta yıldız çıkartması olan mavi metal suluk”, yere “Kütüphane” yaz. Durumu **Açık** bırak.
2. Aynı kategoride açık bir **Bulunan mavi suluk** kaydı ekle. Açıklamaya “Yıldız çıkartmalı mavi metal su şişesi, kapağı siyah”, yere “Kütüphane” yaz. Aynı kategoride karşılaştırma için farklı bir açıklamayla yeşil yemek çantası da ekle.
3. Kayıp kaydı seç ve **Eşleşme öner** düğmesine bas. Açıklamadaki ortak sözcüklerin neden mavi suluğu öne çıkardığını anlat.
4. Kayıt üzerinde yer bilgisini değiştirip kaydet. Ardından durumu **Kapalı** yap. Silme işlemini örnek yemek çantası kaydıyla göster.
5. `Categories` ve `Items` ilişkisini, `IItemRepository` arayüzünü ve `ItemService` içindeki girdi doğrulamayı kısaca açıkla.

Proje taslağı, kaynak kodu ve test hazırlığında OpenAI Codex kullanıldı. Uygulamadaki eşleştirme ML.NET ile yerel olarak çalışır.
