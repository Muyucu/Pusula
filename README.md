# PUSULA · Windows

Türkiye’de 81 il için sıradaki namazı ve kalan süreyi, açık pencerelerin üzerinde duran küçük bir kutuda gör. Göstergeyi görev çubuğunun boş bir yerine sürükle veya başka bir monitöre taşı.

**[Windows ZIP paketini indir](https://github.com/Muyucu/Pusula/releases/latest/download/Pusula-Windows.zip)** · [Sürüm notları](https://github.com/Muyucu/Pusula/releases/latest) · [Bizi değerlendir](https://github.com/Muyucu/Pusula/issues/new?template=degerlendirme.yml)

| Günlük özet | Kartlar ve süreler |
| --- | --- |
| ![PUSULA özet paneli](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-panel.png) | ![PUSULA ayarları](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-settings.png) |
| ![Görünüm ve geçiş ayarları](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-appearance.png) | ![Davranış ve ekran konumu](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-options.png) |

Panelin altındaki simgelerle Özet, Kartlar, Görünüm, Genel ve Sürüm arasında geçiş yapabilirsin. Düğmelerdeki ışık imleci izler. Cam efekti Pusula’nın kendi çizdiği arka planı kullanır. [Yansımayı gör](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-reflection.png) · [Açık tema](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-light.png)

*Görseller otomatik testten alınmıştır. Fiyatlar ve hava durumu örnektir.*

## Kurulum

PUSULA v1.6.0 veya daha yenisi yüklüyse **Sürüm → Şimdi kontrol et → Yükle** yolunu kullanın.

1. İlk kurulum için Pusula-Windows.zip dosyasını indirin.
2. ZIP’e sağ tıklayıp Tümünü ayıkla’yı seçin. Yazma izniniz olan kalıcı bir klasör kullanın.
3. Pusula.exe dosyasını çalıştırın. Güncellemeler için dosyanın adını değiştirmeyin.

Konum isteğe bağlıdır. Namaz, hava durumu ve akaryakıt için panelde Konum’a tıklayın.

Uygulama dijital olarak imzalanmamıştır. SHA256.txt dosyası Pusula.exe için doğrulama değerini içerir. Güncellemede klasörü değiştirirsen **Genel → Windows ile başlat** seçeneğini kapatıp yeniden aç.

## Uygulama içinden güncelleme

v1.5 veya daha eski bir sürümden geçiyorsan yukarıdaki kurulum adımlarını bir kez uygula. Pusula.exe adını koru ve uygulamayı yazma iznin olan kalıcı bir klasörde çalıştır.

- **Sürüm** sekmesinde yüklü sürümü görebilir, **Şimdi kontrol et** ile GitHub’a bakabilirsin. Bildirim alanındaki **Güncellemeler** de aynı sayfayı açar.
- **v1.7.2’den itibaren** güncellemeler yalnızca **Şimdi kontrol et** düğmesine bastığında sorgulanır. Açılışta, arka planda veya bekleme süresi dolunca otomatik sorgu yapılmaz. Önce GitHub sürümündeki **update.json** okunur. Bu dosyaya erişilemezse GitHub API’si denenir. Kota dolduğunda panelde yerel saatle ne zaman tekrar deneyebileceğin gösterilir.
- Yeni sürüm varsa **Yükle** düğmesine bas. Uygulama yalnızca bu adımda Pusula.exe dosyasını indirir. Boyut, sürüm kaydındaki SHA-256 değeri ve dosyanın sürümü doğrulanır. Bu denetim bağımsız bir dijital imza sağlamaz.
- PUSULA aynı klasörde yeniden açılır. v1.7.3 ile birlikte **Pusula.exe.previous** yalnızca güncelleme sırasında geçici olarak tutulur. Yeni sürüm açılışını doğrulayınca eski uygulama dosyası silinir. Açılış onayı gelmezse yedek korunur veya eski sürüme dönülür. Kişisel ayarlar, konum ve indirdiğin ZIP dosyaları silinmez.
- Kart tercihleri, ekran konumu ve görünüm ayarları ayar.ini içinde, il ve ilçe bolge.txt içinde kalır. Güncelleyici önbelleği silmez. GitHub sorgusuna konum veya kişisel ayarlar eklenmez.

[Sürüm paneli](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-update.png)

## İl ve ilçe seçimi

[Konum penceresi örneği](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-location.png)

Uygulama açılışta konum sormaz. Saat, pil, sistem, döviz ve altın kartları konum olmadan kullanılabilir. **Konum** düğmesiyle il ve ilçeyi elle belirle veya **Windows ile konumumu bul** seçeneğini kullan. Namaz, hava ve yakıt kartları konum seçilince devreye girer. Üçü de kapalıysa otomatik konum sorgusu durur.

[Konumsuz özet](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-welcome.png) · [Kart durumları](https://github.com/Muyucu/Pusula/releases/download/v1.8.0/test-cards.png)

- **Otomatik mod** Windows izin veriyorsa yaklaşık 15 dakikada bir en yakın ilçe merkezini hesaplar. İdari sınırları kontrol etmez. İlçe sınırında ve kırsalda öneriyi doğrula.
- **Elle seçim** il veya ilçeyi değiştirdiğinde otomatik takibi kapatır. Liste internet olmadan da açılır. Önbellek bölge bazında tutulur. İlçede Petrol Ofisi verisi yoksa başka bir şehrin fiyatı gösterilmez.
- **Konum yoksa** Windows ayarlarında Gizlilik ve güvenlik → Konum bölümünü kontrol et veya elle seç. Son seçim geçerli kalır. Otomatik konum alınamadığında panelde “Son kayıt” görünür.
- 922 ilçe ve 51 merkez dahil 973 konum seçeneği vardır. 839 seçenek doğrudan bir takvimle eşleşir. Ayrı kaydı olmayan 134 seçimde “İl” ibaresi, kullanılan il merkezi takvimini belirtir. Özellikle uzak ilçelerde vakitleri Diyanet üzerinden doğrula.
- “Konum” coğrafi bölgeyi değiştirir. “Kilitle” ve “Belirlenen yere git” masaüstü kutusunun ekran konumunu yönetir.

## Görev çubuğu ve panel

- **Canlı gösterge** için kutuyu görev çubuğunda boş bir alanın hizasına taşı. **Genel → Görev çubuğuna sabitle** seçeneği kutuyu aynı ekranda çubuğa hizalar. **Çubuktan ayır** önceki serbest konumu geri getirir. Sağ tık menüsünde de aynı komut bulunur.
- Gösterge çubuğun üstünde durur. Windows diğer simgeler için yer ayırmadığından kalabalık bir alanda önce kutuyu ayırıp boş bir yere taşı. Çubuk gizliyse veya dar gelirse kutu çalışma alanının alt kenarında kalır.
- Panel açıldığında Windows görev çubuğunda ayrı bir düğme oluşmaz. Göstergeye veya saatin yanındaki Pusula simgesine tıklayarak panele ulaşabilirsin. Windows’a önceden sabitlediğin kısayollar ayrı kalır.
- Başka bir uygulamaya geçince panel kapanır. Gösterge ve seçtiğin ayarlar kalır. **Esc** de paneli kapatır. Sekmeler arasında yön tuşlarıyla, denetimler arasında **Tab** ve **Shift+Tab** ile gezinebilirsin. Seçim için **Enter** veya **Boşluk** kullan.

## Bildirim alanı

- **−** veya **Ctrl+M** göstergeyi tepsiye gizler. **×** yalnızca paneli kapatır. Gizliyken panel de kapalıysa yeni kart sorguları durur. Sürüm kontrolü kendi ayarına göre devam eder.
- Saatin yanındaki pusulaya sol tıkla. Gizliyse gösterge geri gelir, görünüyorsa panel açılır. Sağ tıkla hızlı işlemlere ulaşabilir veya **Tamamen çık** ile uygulamayı sonlandırabilirsin. Simge gizli simgeler arasındaysa saatin yanına sürükleyebilirsin.
- **Genel → Windows ile başlat** açıkken PUSULA sonraki oturumda tekrar başlar. Gizlediysen simgede bekler. **Tamamen çık** başlangıç tercihini değiştirmez.

## Kullanım

| İşlem | Nasıl yapılır? |
| --- | --- |
| Özet ve ayarlar | Kutuya sol tıklayarak özeti, sağ tıklayarak ayarları aç. Esc ile paneli kapat. |
| İkinci monitöre taşı | Kilidi aç ve kutuyu diğer ekrana sürükle. Bildirim alanındaki simgeden **Ekrana taşı** menüsünü de kullanabilirsin. |
| Kilitle | Kutuyu o an bulunduğu noktada sabitler. |
| Burayı kaydet | Bir dönüş noktası seçer. Yeni bir yere taşıdıktan sonra **Noktayı değiştir** ile güncelle. |
| Belirlenen yere git | Kayıtlı konuma döner ve kilit durumunu korur. |
| Kutuyu geri getir | Tüm kartlar kapalıysa bildirim alanındaki simgeye sağ tıkla ve **Tümünü aç** seç. |
| Kart değiştir | İmleci kutunun üzerine getir. Tekerleği aşağı çevirerek sonraki, yukarı çevirerek önceki karta geç. **Genel → Fare tekerleği** ile kapatabilirsin. |
| Geçişi dene | **Görünüm** sekmesinde Yumuşak, Yatay, Dikey veya Küp seç. **Tekrar oynat** ile önizle. Düz seçeneği anında geçiş yapar. |
| Süre çubuğu | Tek kart gösterilebiliyorsa veya namaz kartı öncelikle sabitlenmişse kendiliğinden gizlenir. **Görünüm** bölümünden tamamen kapatabilirsin. |
| Renk ve opaklık | **Görünüm** bölümünde kutunun opaklığını %40–100 arasında ayarla. Panel okunabilir kalır. Zemin uyumu kutunun çevresinden renk örnekleri alır ve yazı rengini ayarlar. Ekran görüntüsü kaydedilmez. |
| Tam ekranda gizle | **Genel** bölümünden açıp kapat. |

**Kartlar** bölümündeki anahtarlar her kartı ayrı ayrı açıp kapatır. Artı ve eksi ile kart başına 2–60 saniye seçebilirsin. Öncelik açıkken ezana son 10 dakika kala namaz kartı görünür kalır. Güneş doğuşu bu önceliği tetiklemez. Yağış olasılığı yüksekse veya pil azsa ilgili kartın süresi uzar.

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
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /r:System.Web.Extensions.dll /r:System.Device.dll /resource:ilceler.txt,ilceler.txt /out:Pusula.exe Pusula.cs Update.cs
Start-Process .\Pusula.exe -ArgumentList test -Wait
Get-Content results.txt
```

Otomatik testlerde konum izni reddi simüle edilir. Windows üzerinden gerçek sensör doğruluğu ölçülmez. Gerçek iki monitör, farklı DPI değerleri ve canlı servisler ayrıca denenmelidir.
