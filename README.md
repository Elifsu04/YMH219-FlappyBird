# YMH219-FlappyBird

Nesne Tabanlı Programlama (YMH219) dersi için geliştirilmiş, Windows Forms tabanlı Flappy Bird benzeri masaüstü oyunu.

**Öğrenci:** Elif su KANSU

**Öğrenci No:** 250541004

## Proje Amacı

Zamanlayıcı (Timer) ve klavye olaylarıyla çalışan basit bir oyun geliştirmek; oyun durumunu (kuş, borular, skor, hız) nesne tabanlı bir yapıyla yönetmek.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- Visual Studio 2026
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/Elifsu04/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.csproj` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın (veya terminalde `dotnet run`).

Gereksinim: Windows ve .NET 10 SDK.

## Kontroller

| Tuş | İşlev |
|---|---|
| Boşluk / ↑ | Kuşu zıplat (oyunu başlat) |
| R veya "Yeni Oyun" butonu | Oyunu yeniden başlat |

## Temel Özellikler

- Yer çekimi ve zıplama fiziği
- Sağdan sola hareket eden 3 boru çifti; ekran dışına çıkan boru yeniden konumlandırılır
- Boru veya zemine çarpınca **Game Over**
- Boru geçildikçe skor artışı
- Yeni Oyun / Yeniden Başlat
- Her 5 skorda seviye artışı ve hız artışı
- En yüksek skorun dosyada saklanması

## Sınıf Yapısı

| Sınıf | Görev |
|---|---|
| `Bird` | Kuşun konumu, hızı, zıplaması, çizimi |
| `Pipe` | Boru çifti, rastgele boşluk, çarpışma dikdörtgenleri |
| `Game` | Oyun kuralları: skor, hız, durum, çarpışma, boru yenileme |
| `GameState` | `Ready`, `Running`, `GameOver` durumları |
| `MainForm` | Timer döngüsü, klavye olayları, çizim |

## Ekran Görüntüleri

![Oyun ekranı](screenshots/oyun.png)
![Game Over ekranı](screenshots/gameover.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Ses efekti yoktur.
- Zorluk seviyeleri yalnızca hız artışıyla sınırlıdır.
- Grafikler kod ile çizilmiştir, görsel dosya kullanılmamıştır.
