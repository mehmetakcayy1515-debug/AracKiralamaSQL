# 🚗 Araç Kiralama Yönetim Sistemi

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-WinForms-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-AracKiralama14DB-CC2927?logo=microsoftsqlserver&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)

SQL Server üzerinde çalışan `AracKiralama14DB` veritabanını kullanan, C# Windows Forms ile geliştirilmiş araç kiralama yönetim uygulaması ve ödev kapsamındaki SQL sorgusu.

Arayüz; araçları marka, model, yakıt, vites ve günlük ücret bilgileriyle listeler; segment filtreleri, özet görünümler (view), durum logları ve saklı yordam (stored procedure) üzerinden yeni kiralama oluşturma işlemlerini tek ekranda sunar.

---

## 🖼️ Arayüz Tasarımı

<p align="center">
  <img src="docs/arayuz-tasarimi.png" alt="Araç Kiralama Yönetim Sistemi arayüz tasarımı" width="100%">
</p>

> Tasarım görselinin kaynak kodu: [`docs/arayuz-tasarimi.html`](docs/arayuz-tasarimi.html) (HTML/CSS). Tarayıcıda açıldığında aynı tasarımı gösterir; 4K PNG çıktısı almak için Chrome headless ile de oluşturulabilir.

---

## 📑 İçindekiler

- [Özellikler](#-özellikler)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Proje Yapısı](#-proje-yapısı)
- [Veritabanı Yapısı](#-veritabanı-yapısı)
- [Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
- [Kullanım](#-kullanım)

---

## ✨ Özellikler

### Araç Listeleme ve Filtreleme

| Buton | Açıklama |
| --- | --- |
| **Tüm Araçlar** | Tüm araçları marka ve model bilgileriyle, günlük ücrete göre azalan sırada listeler |
| **Ekonomik** | Günlük ücreti 3.000 TL'nin altında olan araçları listeler |
| **Orta Segment** | Günlük ücreti 3.000 – 5.000 TL arasında olan araçları listeler |
| **Lüks Segment** | Günlük ücreti 5.000 TL ve üzeri olan araçları listeler |

### Özet Görünümler (View)

| Buton | Görünüm | Açıklama |
| --- | --- | --- |
| **Fiyat Özeti** | `dbo.vw_AracFiyatOzeti` | Araçların fiyat segmentlerine göre özeti |
| **Aktif Kiralamalar** | `dbo.vw_AktifKiralamalar` | Devam eden kiralamalar, müşteri ve şube bilgileriyle |
| **Şube Özeti** | `dbo.vw_SubeAracOzeti` | Şube bazında toplam, müsait, kirada ve bakımdaki araç sayıları |
| **Performans** | `dbo.vw_AracPerformansOzeti` | Araç başına kiralanma sayısı, bakım sayısı ve toplam bakım maliyeti |

### Diğer İşlevler

- **Durum Logları**: `dbo.AracDurumLoglari` tablosundan son 30 araç durum değişikliği kaydını gösterir.
- **Kiralama Oluştur**: `dbo.sp_KiralamaOlustur` saklı yordamını çağırarak seçilen araç için yeni kiralama kaydı oluşturur.
  - Tarih kontrolü: Bitiş tarihi başlangıçtan önce olamaz.
  - Uygunluk kontrolü: Kiralanacak araç `Musait` durumunda olmalıdır.
  - Tutar hesabı: Günlük ücret × gün sayısı (opsiyonel sigorta ücreti dahil) saklı yordam tarafından hesaplanır.
- **Tablodan Araç Seçme**: Grid'de bir satıra tıklanınca o aracın `AracID` değeri otomatik olarak "Araç" alanına yazılır.
- **Biçimlendirme**: Para birimi kolonları `N2` biçiminde (örn. `9.500,00`) ve sağa hizalı gösterilir.
- **Durum Çubuğu**: Aktif veritabanı, görüntülenen görünüm ve kayıt sayısı alt çubukta gösterilir; SQL hataları kullanıcı dostu mesajlarla bildirilir.

---

## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Arayüz | C# Windows Forms (`net10.0-windows`) |
| Veritabanı | Microsoft SQL Server |
| Veri Erişimi | `Microsoft.Data.SqlClient` 8.0.0 |
| IDE | Visual Studio 2026 / .NET 10 SDK |

---

## 📂 Proje Yapısı

```text
Sql ödevi/
├── .gitignore
├── README.md
├── docs/
│   ├── arayuz-tasarimi.html             # Tasarım görselinin HTML/CSS kaynak kodu
│   └── arayuz-tasarimi.png              # Arayüz tasarım görseli
└── AraçKiralamaSQL/
    ├── SQLQuery1 ödev.sql               # Araç listeleme SQL sorgusu
    └── AracKiralamaUI/
        ├── AracKiralamaUI.csproj        # Proje tanımı
        ├── AracKiralamaUI.slnx          # Çözüm dosyası
        ├── Form1.cs                     # Arayüz ve iş mantığı
        ├── Form1.Designer.cs            # Tasarımcı kodu
        ├── Form1.resx                   # Form kaynakları
        └── Program.cs                   # Uygulama giriş noktası
```

### Örnek SQL Sorgusu

`AraçKiralamaSQL/SQLQuery1 ödev.sql` dosyasındaki sorgu, araçları marka ve model tablolarıyla birleştirerek günlük ücrete göre sıralar:

```sql
USE AracKiralama14DB;
GO

SELECT
    a.AracID,
    a.Plaka,
    mk.MarkaAdi,
    md.ModelAdi,
    md.VitesTipi,
    md.YakitTipi,
    a.ModelYili,
    a.GunlukUcret,
    a.Durum
FROM dbo.Araclar AS a
LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
ORDER BY a.GunlukUcret DESC, a.AracID;
```

---

## 🗄️ Veritabanı Yapısı

Veritabanı: **`AracKiralama14DB`**

### Tablolar

| Tablo | Açıklama |
| --- | --- |
| `Araclar` | Araç kayıtları (plaka, model, şube, model yılı, günlük ücret, kilometre, durum) |
| `AracMarkalari` | Araç markaları |
| `AracModelleri` | Marka ve kategoriye bağlı araç modelleri (yakıt, vites) |
| `AracKategorileri` | Araç kategorileri |
| `Subeler` | Kiralama şubeleri |
| `Personel` | Şubelere bağlı personel kayıtları |
| `Musteriler` | Bireysel müşteriler |
| `KurumsalMusteriler` | Kurumsal müşteriler |
| `Kiralamalar` | Kiralama kayıtları (tarih, şube, tutar, durum) |
| `Odemeler` | Kiralama ödemeleri |
| `EkHizmetler` | Kiralama sırasında sunulan ek hizmetler |
| `KiralamaEkHizmetleri` | Kiralamalara eklenen hizmetler |
| `SigortaPaketleri` | Sigorta paketleri ve günlük ücretleri |
| `BakimKayitlari` | Araç bakım kayıtları ve maliyetleri |
| `AracDurumLoglari` | Araç durum değişiklik geçmişi |

### Görünümler (Views)

| Görünüm | Açıklama |
| --- | --- |
| `vw_AktifKiralamalar` | Aktif kiralamalar |
| `vw_AracFiyatOzeti` | Araç fiyat özeti |
| `vw_AracPerformansOzeti` | Araç performans ve bakım özeti |
| `vw_SubeAracOzeti` | Şube bazlı araç durum özeti |
| `vw_CiroOzeti` | Ödeme tipine göre ciro özeti |
| `vw_GecikmisKiralamalar` | Gecikmiş kiralamalar |

### Saklı Yordamlar (Stored Procedures)

| Yordam | Açıklama |
| --- | --- |
| `sp_AraclariListele` | Araçları listeler |
| `sp_KiralamaOlustur` | Kiralama oluşturur (tutar hesabı ve uygunluk kontrolleri dahil) |
| `sp_KiralamaTamamla` | Kiralamayı tamamlar |
| `sp_BakimTamamla` | Bakım kaydını tamamlar |
| `sp_MusteriEkle` / `sp_MusteriGuncelle` / `sp_MusteriSil` / `sp_MusteriListele` | Müşteri CRUD işlemleri |
| `sp_OdemeAl` | Ödeme kaydı oluşturur |

### Tetikleyiciler (Triggers)

| Tetikleyici | Tablo | Görev |
| --- | --- | --- |
| `trg_Araclar_DurumLog` | `Araclar` | Araç durum değişikliklerini `AracDurumLoglari` tablosuna loglar |
| `trg_Kiralamalar_AfterInsert` | `Kiralamalar` | Yeni kiralama sonrası ilgili araç durumunu günceller |
| `trg_Bakim_AfterInsert` | `BakimKayitlari` | Bakım kaydı sonrası araç durumunu günceller |
| `trg_Bakim_AfterUpdate` | `BakimKayitlari` | Bakım tamamlandığında araç durumunu günceller |

---

## ⚙️ Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir)
- Microsoft SQL Server (yerel örnek) ve `AracKiralama14DB` veritabanı

### Adımlar

1. **Veritabanını hazırlayın.** SQL Server'da `AracKiralama14DB` veritabanının ve yukarıda listelenen tablo, görünüm, saklı yordam ve tetikleyicilerin kurulu olduğundan emin olun.

2. **Bağlantı dizesini kontrol edin.** Bağlantı adresi `AracKiralamaUI/Form1.cs` içindeki `connStr` alanındadır. SQL Server örneğiniz farklıysa (ör. `localhost\SQLEXPRESS`) güncelleyin:

   ```csharp
   private readonly string connStr =
       "Server=localhost;Database=AracKiralama14DB;Trusted_Connection=True;TrustServerCertificate=True;";
   ```

3. **Projeyi çalıştırın.** Visual Studio'da `AracKiralamaUI.slnx` dosyasını açıp **F5** ile başlatabilir veya terminalden çalıştırabilirsiniz:

   ```powershell
   cd AraçKiralamaSQL/AracKiralamaUI
   dotnet run
   ```

---

## 🖱️ Kullanım

1. Uygulama açıldığında tüm araçlar günlük ücrete göre sıralı olarak listelenir.
2. Üstteki renkli butonlarla segment filtrelerine veya özet görünümlere geçebilirsiniz.
3. Yeni kiralama oluşturmak için:
   - Tablodan kiralamak istediğiniz aracın satırına tıklayın (Araç ID otomatik dolar) veya ID'yi elle girin.
   - Alt çubuktaki **Müşteri**, **Personel** ve **Şube** ID alanlarını doldurun.
   - **Başlangıç** ve **Bitiş** tarihlerini seçin.
   - **Kiralama Oluştur** butonuna basın; işlem sonucu (kiralama ID ve toplam tutar) mesaj olarak gösterilir.

---

> **Not:** Bu proje bir SQL Server ödevi kapsamında hazırlanmıştır. Arayüzde kullanılan görünümler, saklı yordamlar ve tetikleyiciler `AracKiralama14DB` veritabanında tanımlıdır; proje klasöründe yalnızca örnek listeleme sorgusu (`SQLQuery1 ödev.sql`) ve WinForms uygulaması bulunmaktadır.
