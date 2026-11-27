# ⌨️ YMH219 - Key Event Logger (Eğitsel)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

Windows Forms'ta klavye olaylarının (`KeyDown` / `KeyUp`) nasıl yakalandığını gösteren eğitsel bir uygulama.
Uygulama **yalnızca kendi penceresi aktifken** basılan tuşları, zaman bilgisiyle listeler ve istenirse `.txt` dosyasına kaydeder.

> 🔒 **Kapsam ve güvenlik sınırı:** Bu bir sistem keylogger'ı değildir. Global keyboard hook, gizli/arka plan çalışma,
> başlangıçta otomatik açılma, başka uygulamalardan veri toplama veya ağ üzerinden gönderim **yoktur**.
> Olaylar sadece formun `KeyPreview` özelliği ile, form odaktayken alınır.

<p align="center">
  <img src="screenshots/02_kayit_aktif.png" width="700" alt="Kayıt aktif">
</p>

## 📸 Ekran Görüntüleri

| Kayıt durduruldu (başlangıç) | Kayıt aktif | Filtre uygulanmış |
|:---:|:---:|:---:|
| ![Durduruldu](screenshots/01_durduruldu.png) | ![Kayıt aktif](screenshots/02_kayit_aktif.png) | ![Filtre](screenshots/03_filtre_durduruldu.png) |

## ✨ Özellikler

- Basılan tuşun adı ve **milisaniyeli zaman** bilgisi `ListBox` üzerinde gösterilir
- Yardımcı tuşlar (Shift, Ctrl, Alt) kayıtta belirtilir
- **Başlat / Durdur** butonları ile kayıt kontrolü
- Yeşil/kırmızı **kayıt durumu göstergesi** ve "KAYIT AKTİF / DURDURULDU" yazısı
- **Temizle** ile ekrandaki kayıtları silme
- **.txt Kaydet** ile kayıtları `StreamWriter` kullanarak dosyaya yazma
- İsteğe bağlı **KeyUp** olaylarını da kaydetme
- **İstatistik:** toplam tuş sayısı ve en sık kullanılan 5 tuş
- **Tarih/saat aralığına göre filtreleme**

## 🧱 Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `KeyLogEntry` | Tek bir olay kaydı: zaman, olay türü, tuş, yardımcı tuşlar; okunabilir tuş adı ve satır formatı |
| `KeyEventRecorder` | Kayıt durumu (`Start/Stop/Clear`), kayıt listesi, istatistik (`TopKeys`), filtre ve dosyaya yazma |
| `MainForm` | `KeyDown/KeyUp` olayları, butonlar, gösterge ve listeler |

Kayıt formatı:
```
2026-11-27 22:07:36.557  KeyDown  A  [Shift]
```

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms (`KeyPreview`, `KeyDown`, `KeyUp`, `ListBox`, `DateTimePicker`, `SaveFileDialog`)
- `System.IO.StreamWriter` ile dosya işlemleri
- LINQ ile istatistik ve filtreleme
- Harici NuGet paketi yok

## ▶️ Kurulum ve Çalıştırma

1. `git clone https://github.com/AkinAgacbacak/YMH219-KeyEventLogger.git`
2. `KeyEventLogger.slnx` dosyasını Visual Studio ile açıp `F5`'e basın.

veya:
```bash
dotnet run --project KeyEventLogger
```

**Kullanım:** `▶ Başlat`'a basın, pencere açıkken klavyeyi kullanın. `.txt Kaydet` ile o an listede görünen kayıtlar dosyaya yazılır.

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- `Tab` gibi Windows'un form içinde gezinme için kullandığı bazı tuşlar `KeyDown` olayına düşmeyebilir.
- Kayıtlar sadece bellekte tutulur; uygulama kapanınca kaydedilmemiş kayıtlar silinir.
- Bilinçli olarak sadece uygulamanın kendi penceresi dinlenir (ödevin güvenlik sınırı).

## 👤 Öğrenci

- **Ad Soyad:** Akın Ağaçbacak
- **Öğrenci No:** 250542018
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
