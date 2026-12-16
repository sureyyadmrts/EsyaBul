# EşyaBul

EşyaBul, okulda kaybolan ve bulunan eşyaları kaydetmek ve benzer kayıtları bulmak için tasarlanan bir masaüstü uygulamasıdır.

## İlk sürümün kapsamı

- Kayıp veya bulunan eşya ekleme, listeleme, düzenleme ve silme.
- Listeyi kayıt türüne, kategoriye ve duruma göre filtreleme.
- Bir kayıp kayıt seçildiğinde, benzer bulunan eşyaları en fazla üç öneri olarak gösterme.
- Eşya sahibine ulaştığında ilgili kaydı kapatma.

## Veri tasarımı

| Tablo | Alanlar |
| --- | --- |
| Kategoriler | Kimlik, ad |
| Eşya kayıtları | Kimlik, kategori kimliği, kayıt türü (kayıp veya bulunan), başlık, açıklama, yer, tarih, durum (açık veya kapalı) |

Bir kategoriye birden fazla eşya kaydı bağlanabilir. Eşleştirme, aynı kategorideki açık bulunan eşya kayıtları arasında yapılır. ML.NET, başlık ve açıklamaları sayısal metin özelliklerine dönüştürür. Uygulama bu özelliklerin benzerliğine göre kayıtları sıralar.

## Örnek demo

1. “Kütüphanede kaybolan mavi suluk” kaydını ekle.
2. “Kütüphanede bulunan mavi su matarası” kaydını ekle.
3. Kayıp kaydın önerilerinde bulunan matarayı göster ve teslim edildiğinde kaydı kapat.

## Planlanan teknolojiler

Visual Studio 2026, C#, Windows Forms, DevExpress, SQLite ve ML.NET.

- [ML.NET metin dönüşümleri](https://learn.microsoft.com/dotnet/machine-learning/resources/transforms)
