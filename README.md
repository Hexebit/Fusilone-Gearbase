<p align="center"><img src="assets/logo.png" alt="Gearbase" width="96"></p>
<h1 align="center">Fusilone Gearbase</h1>
<p align="center"><b>Cihaz gider, kaydı kalır.</b></p>
<p align="center">
  <a href="https://github.com/Hexebit/Fusilone-Gearbase/releases/latest"><b>Windows için indirin</b></a> ·
  <a href="https://fusilone.com/gearbase">Web sitesi</a> ·
  <a href="https://fusilone.com/gearbase/kullanim">Nasıl kullanılır?</a> ·
  <a href="#english">English</a>
</p>

Gearbase ile teknik servisinize gelen her cihaza bir dosya açabilir, değişen parçaları ve bakımları kaydedip dilediğiniz zaman geçmişine dönebilirsiniz. Tamamen ücretsizdir ve internet olmadan da çalışır.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/pano-tr.webp">
  <img src="docs/pano-tr-acik.webp" alt="Gearbase’in ana ekranı: toplam cihaz, bakımı gelenler ve cihaz listesi">
</picture>

## Servisinizde ne işe yarar?

- Cihazın sahibini, modelini ve seri numarasını girerek dosyasını açabilir, garantisinin ne zaman biteceğini ve bugüne kadar ne kadar masraf çıkardığını aynı sayfada görebilirsiniz.
- Taktığınız, söktüğünüz ya da değiştirdiğiniz her parçayı tarihi ve maliyetiyle kaydedebilirsiniz.
- Bir bakım kaydı girdiğinizde sonraki bakımın tarihi kendiliğinden hesaplanır. Takvimde sırası gelen cihazlar en üstte durur.
- Karekodlu etiketi yazdırıp cihaza yapıştırabilirsiniz. Karekodu telefonuyla okutan kişi cihazın bilgilerini görür, telefonda Gearbase’in kurulu olması gerekmez. Dilerseniz müşterinizin adını etikette gizleyebilirsiniz.
- Açık ve koyu tema arasında geçebilir, programı Türkçe ya da İngilizce kullanabilirsiniz.

<p>
  <img src="docs/takvim-tr-acik.webp" alt="Bakım takvimi: cihazlar sonraki bakım tarihine göre sıralı" width="58%">
  <img src="docs/etiket-tr.webp" alt="Gearbase’in hazırladığı karekodlu cihaz etiketi" width="38%">
</p>

<sub>Görüntülerdeki kayıtlar örnektir, gerçek kişi ve kurumlarla ilgisi yoktur.</sub>

## İndirme

[Son sürümün sayfasından](https://github.com/Hexebit/Fusilone-Gearbase/releases/latest) `.exe` dosyasını indirip açmanız yeterli. Kurulum gerekmez, yalnızca 64 bit Windows’ta çalışır ve yaklaşık 173 MB’tır.

Programın dijital imzası henüz bulunmadığı için Windows ilk açılışta mavi bir uyarı penceresi gösterebilir. “Ek bilgi” yazısına, ardından “Yine de çalıştır” düğmesine basarak devam edebilirsiniz. Gearbase’i yalnızca [fusilone.com/gearbase](https://fusilone.com/gearbase) adresinden ya da bu sayfadan indirmenizi öneririz.

## Kayıtlarınız nerede?

Tüm kayıtlarınız kendi bilgisayarınızda, Belgeler’in içindeki `Fusilone` klasöründe tutulur. Ayarlardan dilediğiniz zaman yedek alabilir, cihaz listenizi Excel dosyası olarak kaydedebilirsiniz. Yeni sürüme geçtiğinizde kayıtlarınız yerinde kalır.

## Henüz yapamadıkları

- Yedek parça stoğunu takip etmez. Hangi cihaza hangi parçanın takıldığını görürsünüz, rafınızda kaç parça kaldığını göremezsiniz.
- Teslim fişi yazdırmaz, müşteriden aldığınız ücreti kaydetmez.
- Tek bir bilgisayarda çalışır, kayıtlar bilgisayarlar arasında paylaşılmaz.

## Geliştiriciler için

C#, .NET 10, WPF ve SQLite ile yazıldı. .NET 10 SDK kurulu bir Windows’ta şöyle çalıştırabilirsiniz:

```powershell
git clone https://github.com/Hexebit/Fusilone-Gearbase.git
cd Fusilone-Gearbase
dotnet run
```

Kendi derlemeniz de kayıtlarını aynı `Belgeler\Fusilone` klasöründe tutar. Gearbase’i zaten kullanıyorsanız önce yedek alın.

Hata bildirmek ya da öneride bulunmak için [Issues](https://github.com/Hexebit/Fusilone-Gearbase/issues) bölümüne yazabilirsiniz. Geliştirirken Gemini, GitHub Copilot ve Claude Code’dan yararlandık. Lisansı [MIT](LICENSE).

---

<h2 id="english">English</h2>

**Devices come and go, their records stay.** With Gearbase you can open a file for every device that comes into your repair shop, save the parts you change and the services you do, and look back at its history whenever you like. It is completely free and works without internet too.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/pano-en.webp">
  <img src="docs/pano-en-acik.webp" alt="The main screen of Gearbase: total devices, services due and the device list">
</picture>

### What it does for your shop

- Open a device’s file with its owner, model and serial number, and see on the same page when its warranty ends and how much has been spent on it.
- Save every part you fit, remove or replace with its date and cost.
- When you enter a service, the date of the next one is worked out for you. The devices whose turn has come are at the top of the calendar.
- Print a QR code label and stick it on the device. Anyone who scans it with a phone sees the device’s details, without having Gearbase on the phone. You can hide your customer’s name on the label if you like.
- Switch between the light and dark theme, and use the app in Turkish or English.

### Download

Download the `.exe` file from [the latest release](https://github.com/Hexebit/Fusilone-Gearbase/releases/latest) and open it. There is nothing to install. It runs on 64-bit Windows only and is about 173 MB.

Windows may show a blue warning window the first time, because the app does not have a digital signature yet. You can carry on by choosing “More info” and then “Run anyway”. We recommend downloading Gearbase only from [fusilone.com/en/gearbase](https://fusilone.com/en/gearbase) or from this page.

### Where are your records?

All of your records are kept on your own computer, in the `Fusilone` folder inside Documents. You can make a backup from the settings whenever you like, and save your device list as an Excel file. Your records stay in place when you move to a new version.

### What it can’t do yet

- It does not keep spare part stock. You can see which part went into which device, but not how many are left on your shelf.
- It does not print delivery slips or record what your customer paid.
- It runs on a single computer, so records are not shared between computers.

### For developers

Written in C# with .NET 10, WPF and SQLite. With the .NET 10 SDK on Windows, clone the repository and run `dotnet run`. Your own build uses the same `Documents\Fusilone` folder, so make a backup first if you already use Gearbase. You can report problems and share ideas in [Issues](https://github.com/Hexebit/Fusilone-Gearbase/issues). Licensed under [MIT](LICENSE).
