<div align="center">

# GameShelf

**CS2 & VALORANT pro settings · Spotify auto-ducking · Ping & RAM monitoring**

[![Download GameShelf for Windows x64](https://img.shields.io/badge/Download_GameShelf_0.6.0-Windows_x64-8055da?style=for-the-badge&logo=github)](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip)

**[Windows ZIP indir](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip)** · [SHA-256](SHA256SUMS.txt) · [Releases](https://github.com/ksrflexy/GameShelf/releases) · [English](#english)

Windows 10/11 x64 · .NET Framework 4.8 · Kurulumsuz · İmzasız önizleme

</div>

## Rengini seç, oyununu başlat

Kütüphanenin altındaki renklerden birine tıkla. Lavanta, nane, şeftali, deniz ve gece temaları kütüphane, Pro Arena ve performans ekranında kullanılır. Smart Mix kendi gece paletini korur. GameShelf seçimini bir sonraki açılışta hatırlar.

| Lavanta | Gece |
| --- | --- |
| [![GameShelf lavanta teması](screens/library.png)](screens/library.png) | [![GameShelf gece teması](screens/night.png)](screens/night.png) |

## XANTARES’in ayarlarını kendi farenle dene

400 DPI ve 2.3 hassasiyet kullanan bir oyuncunun ayarlarını 800 DPI fareyle denemek için **1.15** girmen gerekir. GameShelf bu hesabı senin için yapar. **Pro Arena** içinde oyuncuyu ara, kendi DPI değerini yaz ve nişangâh kodunu kopyala.

| CS2 · XANTARES | VALORANT · TenZ |
| --- | --- |
| [![XANTARES hassasiyeti, çözünürlüğü ve CS2 nişangâh kodu](screens/cs2.png)](screens/cs2.png) | [![TenZ DPI, eDPI ve VALORANT nişangâh kodu](screens/valorant.png)](screens/valorant.png) |

**25 CS2 ve 20 VALORANT profili** çevrimdışı kullanılabilir. Mevcut nişangâhını önce kaydet. Kodu oyunun içe aktarma menüsüne yapıştır ve onayla. Çözünürlüğü oyun ayarlarından değiştir. Profiller farklı tarihlerden derlendi, bazı CS2 kodları yaklaşık dönüşümlerdir. [Kaynaklar ve kullanım](OKU.txt)

## Shift’e bastığında Spotify kendiliğinden kısılsın

Düzenle menüsünden Shift, sol tık ve yüksek ses için istediğin kuralları ayrı ayrı işaretle. Oyun sırasında uygulanan tavan ve tikler sonraki açılış için kaydedilir. Smart Mix’te ses tavanını %40 seçersen Shift ile %30’a, sol tıkta veya yüksek oyun sesinde %12,8’e iner. Hareket bittiğinde müzik yavaşça geri gelir. Bu örnek, Spotify’ın başlangıç sesi en az %40 olduğunda geçerli.

[![Smart Mix çalma listeleri, Spotify oynatma düğmeleri ve tikli ses kuralları](screens/mix.png)](screens/mix.png)

1. Spotify masaüstünde bir parça başlat. Oyunu ve Spotify’ı aynı varsayılan ses çıkışında kullan.
2. İstersen çalma listesi bağlantısını yapıştırıp **+ Liste ekle** ile kaydet. GameShelf yalnızca yerel kısayol tutar.
3. **Etkinleştir** düğmesine bas ve CS2 veya VALORANT’a dön. GameShelf açık kalsın.

Smart Mix ön plandaki oyuna, Shift’e, sol tıka ve ses seviyesine bakar. Mikrofonu kullanmaz. Menü tıklamaları da sesi kısabilir. Maç durumunu veya clutch anını tanımaz.

## Takılma anında ağı ve RAM’i kontrol et

**Performans ve ağ** ekranında ağ geçidiyle seçtiğin IP’nin gecikmesini karşılaştır. Son 20 ölçümde gecikme değişimini ve yanıtsız istekleri gör. Varsayılan hedef 1.1.1.1’dir. Oyun sunucunun pingini görmek için ICMP yanıtı veren ilgili IP’yi gir.

[![GameShelf RAM kullanan işlemler, CPU, ping, jitter ve yanıt vermeyen istekler](screens/performance.png)](screens/performance.png)

Açık belgelerini kaydet, tanıdığın uygulamaları seç ve kapatma isteği gönder. Kullanılabilir RAM farkı tüm sistemi kapsar. FPS analizi için ayrıca PresentMon CSV gerekir. Araç ağ rotasını değiştirmez ve performans artışı garanti etmez.

*Görüntüler uygulamanın Mono üzerinde çalışan arayüzünden alındı. Oyun listesi, çalma listeleri, süreçler, RAM ve ağ değerleri gösterim amaçlı örneklerdir.*

## İlk çalıştırma

[ZIP dosyasını indir](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip), tamamını bir klasöre çıkar ve **GameShelf.exe** dosyasını normal kullanıcı olarak aç. Steam ve Epic Games kütüphanelerini tara veya **EXE ekle** ile oyununu seç. Favorilerin ve liste kısayolların yerel olarak saklanır.

İmzasız önizleme sürümüdür. [Dosya özetini doğrula](SHA256SUMS.txt) ve güvenlik korumalarını açık tut. Gerçek oyun ve Spotify oturumlarında Windows testi bekleniyor.

## English

GameShelf is a portable Windows game launcher for Steam, Epic Games and local games. [Download the x64 ZIP](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip), extract it and run **GameShelf.exe**. Choose a color below the library to switch between five saved themes. The library supports English and Turkish. The new tools use Turkish controls.

- **Pro Arena** includes 45 offline player profiles with DPI conversion, resolution and crosshair codes. Paste and confirm in-game.
- **Smart Mix** lowers Spotify desktop volume on Shift, left click or loud game audio in CS2 and VALORANT. Playlist links stay local.
- **Performance** compares gateway and target latency, shows memory use and reads PresentMon CSV captures.

Build with the .NET Framework 4.8 targeting pack using `dotnet build GameShelf.csproj -c Release`. Run `GameShelf.exe --test` for logic checks. [Windows CI](https://github.com/ksrflexy/GameShelf/actions/workflows/windows.yml) checks both the ZIP and the rebuilt executable.

[Report an issue](https://github.com/ksrflexy/GameShelf/issues) · [Release notes](CHANGELOG.md)
