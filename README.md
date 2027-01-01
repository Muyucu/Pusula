# PUSULA · Windows

Konya için sıradaki namazı ve kalan süreyi, açık pencerelerin üzerinde duran küçük bir kutuda gör. Göstergeyi görev çubuğunun boş bir yerine sürükle veya başka bir monitöre taşı.

**[Windows ZIP paketini indir](https://github.com/Muyucu/Pusula/releases/latest/download/Pusula-Windows.zip)** · [Sürüm notları](https://github.com/Muyucu/Pusula/releases/latest) · [Bizi değerlendir](https://github.com/Muyucu/Pusula/issues/new?template=degerlendirme.yml)

| Günlük özet | Kart süreleri ve konum |
| --- | --- |
| ![PUSULA özet paneli](https://github.com/Muyucu/Pusula/releases/download/v1.3.0/test-panel.png) | ![PUSULA ayarları](https://github.com/Muyucu/Pusula/releases/download/v1.3.0/test-settings.png) |

*Görseller otomatik testten alınmıştır. Fiyatlar ve hava durumu örnektir.*

## Kurulum ve güncelleme

1. Windows 11'de ZIP dosyasını indir. Eski sürüm açıksa bildirim alanındaki PUSULA simgesine sağ tıklayıp **Çıkış** seç.
2. Arşivi kalıcı bir klasöre ayıkla ve **Pusula.exe** dosyasını aç. Uygulama dijital olarak imzalanmamıştır. Sürümdeki SHA256.txt, ayıklanan EXE dosyasının özetini içerir.
3. Ayarları korumak için önceki sürümün kullandığı klasörü tercih et. EXE yolu değiştiyse **Windows açıldığında çalıştır** seçeneğini kapatıp yeniden aç.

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
| Namaz | [Diyanet · Konya](https://namazvakitleri.diyanet.gov.tr/tr-TR/9676/konya-icin-namaz-vakti) | Ertesi gün |
| Hava durumu | [Open-Meteo](https://open-meteo.com/) · Konya merkez | 30 dakika |
| USD, EUR, gram altın | [Trunçgil Finans](https://finans.truncgil.com/) · satış, TL | 15 dakika |
| Benzin ve motorin | [Döviz.com](https://www.doviz.com/akaryakit-fiyatlari/konya/karatay) · Karatay Petrol Ofisi, TL/litre | 3 saat |
| CPU, RAM, pil ve saat | Yerel Windows ölçümleri ve Türkiye saati | 1 saniye |

Turuncu nokta, kayıtlı veya güncelliği doğrulanmamış veri anlamına gelir. Zamanı özetten kontrol et. İnternet yokken kayıtlı veriler kullanılır. İlk takvim [Diyanet Haber](https://www.diyanethaber.com.tr/konya-konya-namaz-vakitleri) üzerinden 1–25 Ocak 2027 tarihlerini içerir. Son gün yatsıdan sonra yeni veri gerekir. Kaynak sayfalarının yapısı değişirse ilgili kart veri alamayabilir.

## Gizlilik ve geri bildirim

Ayarlar ve önbellek yerel olarak `%LOCALAPPDATA%\Pusula` klasörüne, yazılamazsa uygulama dizinine kaydedilir. Veri kartları yukarıdaki hizmetlere internet isteği gönderir. Otomatik geri bildirim gönderilmez. **Bizi değerlendir** GitHub formunu açar. Yayımlamak için GitHub hesabı gerekir. Yorumlar herkese açıktır. Kişisel bilgi paylaşma.

## Derleme

Windows PowerShell ve .NET Framework 4.x ile proje klasöründe çalıştır.

```powershell
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /r:System.Web.Extensions.dll /out:Pusula.exe Pusula.cs
Start-Process .\Pusula.exe -ArgumentList test -Wait
Get-Content results.txt
```

Testler kayıtlı örneklerle çalışır. Gerçek iki monitör, farklı DPI değerleri ve canlı servisler ayrıca denenmelidir.
