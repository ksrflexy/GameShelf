<div align="center">

# GameShelf

**CS2 & VALORANT pro settings · Spotify auto-ducking · Ping & RAM monitoring**

[![Download GameShelf for Windows x64](https://img.shields.io/badge/Download_GameShelf_0.7.0-Windows_x64-8055da?style=for-the-badge&logo=github)](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip)

**[Windows ZIP indir](https://github.com/ksrflexy/GameShelf/raw/refs/heads/main/GameShelf-win-x64.zip)** · [SHA-256](SHA256SUMS.txt) · [Releases](https://github.com/ksrflexy/GameShelf/releases) · [English](#english)

Windows 10/11 x64 · .NET Framework 4.8 · Kurulumsuz · İmzasız önizleme

</div>

## Smart Mix • Oyun sesine yer aç

**Shift’e bastığında müzik biraz kısılsın, çatışma sırasında daha da azalsın.** CS2 ve VALORANT için üç ses kuralını ayrı ayrı seç. Kaydırıcıyı oynattığında her kuralın müziği hangi seviyeye getireceğini anında görebilirsin.

[![Smart Mix — seçili Spotify listesi, ses tavanı ve üç ayrı ses kuralı](screens/mix.png)](screens/mix.png)

1. Spotify masaüstünde bir parça başlat. Oyun ve Spotify için Windows’un varsayılan ses çıkışını kullan.
2. Bir listeyi kaydetmek için Spotify’da **Paylaş → Bağlantıyı kopyala** seçeneğine bas. [Yeni liste ekranında](screens/mix-empty.png) bir ad gir, bağlantıyı yapıştır ve kaydet.
3. **Müzik tavanı** için kaydırıcıyı sürükle veya yüzdeye tıklayıp bir sayı yaz. Ardından istediğin kuralları işaretle ve **Otomatik ses** anahtarını aç.

| Müzik tavanı %40 olduğunda | Spotify için üst sınır |
| --- | ---: |
| Oyun öndeyken | %40 |
| Shift basılıyken | %30 |
| Sol tık veya yüksek oyun sesi | %12,8 |

Spotify zaten daha kısık çalıyorsa uygulama sesi yükseltmez. Aynı anda birkaç kural tetiklenirse en güçlü kısma uygulanır. Algılama tuşlara ve oyun sesinin seviyesine dayanır. Menü tıklamaları da sesi kısabilir.

**Kişiselleştirme** · Sağ üstteki dört renkten birini seç. Uygulama rengi, son seçili listeyi ve kurallarını cihazında saklar. Kapaklar ve dalga görseli GameShelf tarafından çizilir. Ekrandaki liste seçimi Spotify’da çalan parçayı göstermez. Hesap eşitlemesi gerekmez.

## Rengini seç, oyununu başlat

Kütüphanenin altındaki renklerden birine tıkla. Lavanta, nane, şeftali, deniz ve gece temaları kütüphane, Pro Arena ve performans ekranında kullanılır. Smart Mix için ayrıca dört vurgu rengi bulunur. GameShelf seçimini bir sonraki açılışta hatırlar.

| Lavanta | Gece |
| --- | --- |
| [![GameShelf lavanta teması](screens/library.png)](screens/library.png) | [![GameShelf gece teması](screens/night.png)](screens/night.png) |

## XANTARES’in ayarlarını kendi farenle dene

400 DPI ve 2.3 hassasiyet kullanan bir oyuncunun ayarlarını 800 DPI fareyle denemek için **1.15** girmen gerekir. GameShelf bu hesabı senin için yapar. **Pro Arena** içinde oyuncuyu ara, kendi DPI değerini yaz ve nişangâh kodunu kopyala.

| CS2 · XANTARES | VALORANT · TenZ |
| --- | --- |
| [![XANTARES hassasiyeti, çözünürlüğü ve CS2 nişangâh kodu](screens/cs2.png)](screens/cs2.png) | [![TenZ DPI, eDPI ve VALORANT nişangâh kodu](screens/valorant.png)](screens/valorant.png) |

**25 CS2 ve 20 VALORANT profili** çevrimdışı kullanılabilir. Mevcut nişangâhını önce kaydet. Kodu oyunun içe aktarma menüsüne yapıştır ve onayla. Çözünürlüğü oyun ayarlarından değiştir. Profiller farklı tarihlerden derlendi, bazı CS2 kodları yaklaşık dönüşümlerdir. [Kaynaklar ve kullanım](OKU.txt)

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
- **Smart Mix** lowers Spotify desktop audio on Shift, left click or loud game sounds. Select each rule separately, click the percentage to type a cap, and enable the switch. Playlist shortcuts are local and the illustrations are decorative.
- **Performance** compares gateway and target latency, shows memory use and reads PresentMon CSV captures.

Build with the .NET Framework 4.8 targeting pack using `dotnet build GameShelf.csproj -c Release`. Run `GameShelf.exe --test` for logic checks and `GameShelf.exe --test-mix` for a UI test with in-memory data. [Windows CI](https://github.com/ksrflexy/GameShelf/actions/workflows/windows.yml) checks both the ZIP and the rebuilt executable.

[Report an issue](https://github.com/ksrflexy/GameShelf/issues) · [Release notes](CHANGELOG.md)
