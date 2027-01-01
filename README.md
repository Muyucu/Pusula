# PUSULA · Windows

Türkiye’de 81 il için sıradaki namazı ve kalan süreyi, açık pencerelerin üzerinde duran küçük bir kutuda gör. Göstergeyi görev çubuğunun boş bir yerine sürükle veya başka bir monitöre taşı.

**[Windows ZIP paketini indir](https://github.com/Muyucu/Pusula/releases/latest/download/Pusula-Windows.zip)** · [Sürüm notları](https://github.com/Muyucu/Pusula/releases/latest) · [Bizi değerlendir](https://github.com/Muyucu/Pusula/issues/new?template=degerlendirme.yml)

| Günlük özet | Kart süreleri ve konum |
| --- | --- |
| ![PUSULA özet paneli](https://github.com/Muyucu/Pusula/releases/download/v1.4.0/test-panel.png) | ![PUSULA ayarları](https://github.com/Muyucu/Pusula/releases/download/v1.4.0/test-settings.png) |

*Görseller otomatik testten alınmıştır. Fiyatlar ve hava durumu örnektir.*

## Kurulum ve güncelleme

1. Windows 11'de ZIP dosyasını indir. Eski sürüm açıksa bildirim alanındaki PUSULA simgesine sağ tıklayıp **Çıkış** seç.
2. Arşivi kalıcı bir klasöre ayıkla ve **Pusula.exe** dosyasını aç. Uygulama dijital olarak imzalanmamıştır. Sürümdeki SHA256.txt, ayıklanan EXE dosyasının özetini içerir.
3. Ayarları korumak için önceki sürümün kullandığı klasörü tercih et. EXE yolu değiştiyse **Windows açıldığında çalıştır** seçeneğini kapatıp yeniden aç.

## İl ve ilçe seçimi

[Konum penceresi örneği](https://github.com/Muyucu/Pusula/releases/download/v1.4.0/test-location.png)

İlk açılışta **Windows ile konumumu bul** düğmesini kullan veya listeden il ve ilçeyi seçip **Uygula** düğmesine bas. Seçimi daha sonra panelde **Konum** düğmesinden ya da bildirim alanında **Konum seç** menüsünden değiştirebilirsin.

- **Otomatik mod** Windows izin veriyorsa yaklaşık 15 dakikada bir en yakın ilçe merkezini hesaplar. İdari sınırları kontrol etmez. İlçe sınırında ve kırsalda öneriyi doğrula.
- **Elle seçim** il veya ilçeyi değiştirdiğinde otomatik takibi kapatır. Liste internet olmadan da açılır. Önbellek bölge bazında tutulur. İlçede Petrol Ofisi verisi yoksa başka bir şehrin fiyatı gösterilmez.
- **Konum yoksa** Windows ayarlarında Gizlilik ve güvenlik → Konum bölümünü kontrol et veya elle seç. Son seçim geçerli kalır. Otomatik konum alınamadığında panelde “Son kayıt” görünür.
- 922 ilçe ve 51 merkez dahil 973 konum seçeneği vardır. 839 seçenek doğrudan bir takvimle eşleşir. Ayrı kaydı olmayan 134 seçimde “İl” ibaresi, kullanılan il merkezi takvimini belirtir. Özellikle uzak ilçelerde vakitleri Diyanet üzerinden doğrula.
- “Konum” coğrafi bölgeyi değiştirir. “Kilitle” ve “Belirlenen yere git” masaüstü kutusunun ekran konumunu yönetir.

## Kullanım

| İşlem | Nasıl yapılır? |
| --- | --- |
| Özet ve ayarlar | Kutuya sol tıklayarak özeti, sağ tıklayarak ayarları aç. Esc ile paneli kapat. |
| İkinci monitöre taşı | Kilidi aç ve kutuyu diğer ekrana sürükle. Bildirim alanındaki simgeden **Ekrana taşı** menüsünü de kullanabilirsin. |
| Kilitle | Kutuyu o an bulunduğu noktada sabitler. |
| Burayı kaydet | Bir dönüş noktası seçer. Yeni bir yere taşıdıktan sonra **Noktayı değiştir** ile güncelle. |
| Belirlenen yere git | Kayıtlı konuma döner ve kilit durumunu korur. |
| Kutuyu geri getir | Tüm kartlar kapalıysa bildirim alanındaki simgeye sağ tıkla ve **Tümünü aç** seç. |
| Animasyon ve tam ekran | Bildirim alanındaki menüden geçiş animasyonunu veya tam ekranda gizlemeyi değiştir. |

Kart adları açma ve kapatma düğmesidir. Artı ve eksi ile kart başına 2–60 saniye seçebilirsin. Öncelik açıkken ezana son 10 dakika kala namaz kartı görünür kalır. Güneş doğuşu bu önceliği tetiklemez. Yağış olasılığı yüksekse veya pil azsa ilgili kartın süresi uzar.

## Veri kaynakları

| Kart | Kaynak | Başarılı sorgudan sonra |
| --- | --- | --- |
| Namaz | [Diyanet](https://namazvakitleri.diyanet.gov.tr/) | Ertesi gün |
| Hava durumu | [Open-Meteo](https://open-meteo.com/) · seçilen ilçe merkezi | 30 dakika |
| USD, EUR, gram altın | [Trunçgil Finans](https://finans.truncgil.com/) · satış, TL | 15 dakika |
| Benzin ve motorin | [Döviz.com](https://www.doviz.com/akaryakit-fiyatlari) · ilçedeki Petrol Ofisi fiyatı, TL/litre | 3 saat |
| CPU, RAM, pil ve saat | Yerel Windows ölçümleri ve Türkiye saati | 1 saniye |

Turuncu nokta, kayıtlı veya güncelliği doğrulanmamış veri anlamına gelir. Zamanı özetten kontrol et. İnternet yokken kayıtlı veriler kullanılır. Önbellek ilçe bazındadır. İlçedeki Petrol Ofisi fiyatına ulaşılamazsa başka bir şehirden fiyat alınmaz. Kaynak sayfalarının yapısı değişirse ilgili kart veri alamayabilir.

## Konum verilerinin kaynağı

İlçe merkezleri [AEKHer](https://github.com/AEKHer/il-ilce-koordinat) ve [© OpenStreetMap katkıcıları](https://www.openstreetmap.org/copyright) verilerinden derlendi. Düzeltilmiş koordinatlar ve Diyanet kimlikleri için [Asli-s / prayertimes-data](https://github.com/Asli-s/prayertimes-data) kullanıldı. [İlçe veri tabanını indir](ilceler.txt) · [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/). Bu veri lisansı uygulama kodundan ayrıdır.

## Gizlilik ve geri bildirim

PUSULA cihaz koordinatlarını diske yazmaz. İlçe eşleştirmesi cihazda yapılır. Open-Meteo seçilen ilçe merkezinin koordinatlarını, Diyanet takvim kimliğini, Döviz.com il ve ilçe yolunu alır. Windows konum hizmetleri kendi izin ve gizlilik ayarlarına tabidir. İlçe tercihi ve otomatik mod yerel bolge.txt dosyasında tutulur.

Ayarlar ve önbellek yerel olarak `%LOCALAPPDATA%\Pusula` klasörüne, yazılamazsa uygulama dizinine kaydedilir. Veri kartları yukarıdaki hizmetlere internet isteği gönderir. Otomatik geri bildirim gönderilmez. **Bizi değerlendir** GitHub formunu açar. Yayımlamak için GitHub hesabı gerekir. Yorumlar herkese açıktır. Kişisel bilgi paylaşma.

## Derleme

Windows PowerShell ve .NET Framework 4.x ile proje klasöründe çalıştır.

```powershell
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /r:System.Web.Extensions.dll /r:System.Device.dll /resource:ilceler.txt,ilceler.txt /out:Pusula.exe Pusula.cs
Start-Process .\Pusula.exe -ArgumentList test -Wait
Get-Content results.txt
```

Otomatik testlerde konum izni reddi simüle edilir. Windows üzerinden gerçek sensör doğruluğu ölçülmez. Gerçek iki monitör, farklı DPI değerleri ve canlı servisler ayrıca denenmelidir.
