\# Görev Yöneticisi (C# Windows Forms)



C# .NET Framework ve Windows Forms ile geliştirilmiş, `Newtonsoft.Json` kullanarak yerel veri kalıcılığı sağlayan masaüstü görev yöneticisi uygulaması.



\## Özellikler



\- \*\*Görev Oluşturma:\*\* Başlık, öncelik (`Düşük`, `Orta`, `Yüksek`) ve son tarih seçimiyle görev ekleme.

\- \*\*Durum Yönetimi:\*\* Seçili görevi tamamlama / geri alma (buton veya listede çift tıklama ile).

\- \*\*Silme Onayı:\*\* Yanlışlıkla silmeleri önlemek için onay penceresi.

\- \*\*Filtreleme:\*\* `Tümü`, `Bekleyenler` ve `Tamamlananlar` görünümleri arasında geçiş.

\- \*\*Canlı Özet Sayaç:\*\* Toplam, bekleyen ve tamamlanan görev sayılarını anlık gösteren alt durum satırı.

\- \*\*JSON Kalıcılığı:\*\* Görevlerin uygulama dizinindeki `gorevler.json` dosyasında saklanması ve açılışta geri yüklenmesi.



\## Ekran Görüntüsü



!\[Görev Yöneticisi Ekran Görüntüsü](screenshot.png)



\## Kullanılan Teknolojiler



\- C# / .NET Framework (Windows Forms)

\- `Newtonsoft.Json`

\- `Segoe UI` tabanlı arayüz ve esnek pencere yerleşimi (`Anchor`)



\## Kurulum ve Çalıştırma



1\. Repoyu klonla veya indir.

2\. `GorevYoneticisi.sln` dosyasını Visual Studio ile aç.

3\. NuGet üzerinden `Newtonsoft.Json` paketinin yüklü olduğundan emin ol.

4\. \*\*Başlat\*\* (`F5`) ile projeyi derle ve çalıştır.



\## Proje Yapısı



\- `Form1.cs` — Arayüz olayları, filtreleme, özet sayaç ve JSON okuma/yazma mantığı.

\- `Form1.Designer.cs` — Form ve kontrol tanımları.

\- `Gorev.cs` — Görev veri modeli ve liste görüntüleme biçimi.

\- `gorevler.json` — Çalışma zamanında oluşturulan veri dosyası.



