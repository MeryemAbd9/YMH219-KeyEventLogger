# Key Event Logger

**Ders:** YMH219
**Öğrenci:** Meryem Abdurrahman
**Numara:** 250541605

## Proje Hakkında
Windows Forms ile geliştirilmiş, klavye olaylarını kaydeden bir masaüstü uygulamasıdır. Uygulama penceresi açıkken basılan tuşları saatiyle birlikte listeler.

## Özellikler
- Başlat / Durdur ile kaydı açıp kapatma
- Basılan tuşları saatle birlikte listeleme (KeyDown ve KeyPress olayları)
- Türkçe karakter ve sembol desteği (ş, ğ, ü, @ ...)
- Listeyi temizleme
- Kayıtları .txt dosyasına kaydetme
- Hata yönetimi (try-catch)
- Pencere boyutuna göre yerleşen arayüz

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms

## Çalıştırma
1. Projeyi Visual Studio ile açın.
2. F5 tuşuna basarak çalıştırın.

## Ekran Görüntüleri
![Kayıt ekranı](screenshots/ekran1.png)
![Kaydetme](screenshots/ekran2.png)

## Bilinen Sınırlamalar
- Tuşlar sadece uygulama penceresi aktifken kaydedilir.
- Shift, Ctrl ve Alt tuşları tek başına kaydedilmez.