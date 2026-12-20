# Araç Kiralama SQL Ödevi

SQL Server üzerinde `AracKiralama14DB` veritabanı ile çalışan araç kiralama projesi: SQL sorguları ve bu veritabanını görüntüleyen C# Windows Forms arayüzü.

## İçerik

| Yol | Açıklama |
| --- | --- |
| `AraçKiralamaSQL/SQLQuery1 ödev.sql` | Araç, marka ve model bilgilerini listeleyen SQL sorgusu |
| `AraçKiralamaSQL/AracKiralamaUI/` | WinForms arayüzü (`.NET 10`, `net10.0-windows`) |

## Arayüz Özellikleri

- **Tüm Araçlar**: Araçları marka/model bilgileriyle listeler
- **Segment filtreleri**: Ekonomik (< 3000), Orta Segment (3000–5000), Lüks Segment (≥ 5000)
- **Fiyat Özeti**: `dbo.vw_AracFiyatOzeti` görünümü
- **Aktif Kiralamalar**: `dbo.vw_AktifKiralamalar` görünümü
- **Şube Özeti**: `dbo.vw_SubeAracOzeti` görünümü
- **Performans**: `dbo.vw_AracPerformansOzeti` görünümü
- **Durum Logları**: Araç durum değişiklik kayıtları
- Yeni kiralama kaydı ekleme ve kiralama işlemleri

## Arayüz Tasarımı

![Araç Kiralama Yönetim Sistemi arayüz tasarımı](docs/arayuz-tasarimi.png)

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/) (Windows)
- SQL Server (yerel örnek) ve `AracKiralama14DB` veritabanı

## Çalıştırma

1. SQL Server'da `AracKiralama14DB` veritabanını ve ilgili tablo/görünümleri oluşturun.
2. Bağlantı adresi `AracKiralamaUI/Form1.cs` içindeki `connStr` alanındadır; kendi SQL Server örneğinize göre düzenleyin:
   ```csharp
   "Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. Projeyi Visual Studio ile açın veya çalıştırın:
   ```powershell
   cd AraçKiralamaSQL/AracKiralamaUI
   dotnet run
   ```
