# İstemci-Sunucu Chat Uygulaması (YMH219-ChatApp)

`TcpListener` ve `TcpClient` ile çalışan, Windows Forms arayüzlü bir sohbet sistemi. Çözümde üç proje vardır: sunucu uygulaması, istemci uygulaması ve ikisinin birlikte kullandığı ortak sınıf kütüphanesi. Birden fazla istemci aynı odaya bağlanıp mesajlaşabilir, birbirine özel mesaj gönderebilir. Sunucu bağlı istemcileri ve tüm olayları anlık olarak listeler.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 5: İstemci-Sunucu Chat Uygulaması

## Öğrenci

| Ad Soyad | Öğrenci No |
|---|---|
| Enes Pepe | 250541075 |

## Ekran Görüntüleri

**Sunucu:** bağlı istemciler ve sunucu günlüğü

![Sunucu](docs/ekran-goruntuleri/01-sunucu.png)

**İki istemci:** herkese açık mesajlar, özel mesaj ve çevrimiçi kullanıcı listesi

![İstemciler](docs/ekran-goruntuleri/02-istemciler.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Sunucu ve istemci arayüzleri (`ListView`, `RichTextBox`, `ComboBox`) |
| System.Net.Sockets (`TcpListener`, `TcpClient`, `NetworkStream`) | TCP/IP bağlantısı |
| `StreamReader` / `StreamWriter` | Mesajların satır satır okunup yazılması (UTF-8) |
| async / await | Bağlantı kabul etme, okuma ve gönderme işlemleri arayüzü dondurmadan yapılır |
| System.Text.Json | Mesajların JSON'a çevrilmesi |

Ek bir **NuGet paketi kullanılmamıştır**.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (17.8+) veya Visual Studio 2026 ve ".NET masaüstü geliştirme" iş yükü (.NET 8 SDK).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/pepeenes/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.sln` dosyasını Visual Studio ile açın.
3. Önce sunucuyu, sonra istemcileri başlatın. Visual Studio'da iki yol var:
   - Çözüme sağ tıklayıp **Başlangıç Projelerini Yapılandır > Birden çok başlangıç projesi** seçin, `ChatSunucu` ve `ChatIstemci` için **Başlat** deyin. **F5** ile ikisi birlikte açılır.
   - Ya da `ChatSunucu` projesine sağ tıklayıp **Hata Ayıkla > Yeni Örnek Başlat**, ardından `ChatIstemci` için aynısını yapın (her tıklamada yeni bir istemci açılır).

Komut satırından (ayrı terminallerde):

```bash
dotnet run --project ChatSunucu
dotnet run --project ChatIstemci
dotnet run --project ChatIstemci
```

### Kullanım

1. Sunucu penceresinde portu (varsayılan **5555**) kontrol edip **Sunucuyu Başlat**'a basın.
2. İstemci penceresinde sunucu adresini (aynı bilgisayar için `127.0.0.1`), portu ve kullanıcı adını yazıp **Bağlan**'a basın.
3. Mesajı yazıp **Enter**'a veya **Gönder**'e basın. Özel mesaj için sağdaki listede kullanıcıya çift tıklayın ya da **Alıcı** kutusundan kişiyi seçin.

### Yerel ağda (iki farklı bilgisayar) çalıştırma

1. Sunucuda **"Yerel ağdan bağlantılara izin ver"** kutusunu işaretleyip sunucuyu başlatın. Sunucu penceresi bilgisayarın yerel IP adreslerini gösterir (ör. `192.168.1.25`).
2. Windows Güvenlik Duvarı izin sorarsa **Özel ağlar** için izin verin.
3. Diğer bilgisayardaki istemcide sunucu adresi olarak bu IP'yi yazın.

Kutu işaretli değilse sunucu yalnızca `127.0.0.1` adresini dinler. Bu durumda aynı bilgisayardaki istemciler bağlanabilir ve güvenlik duvarı izni gerekmez.

## Özellikler

### Zorunlu gereksinimler
- **Sunucu ve istemci:** Aynı bilgisayarda (`127.0.0.1`) veya aynı yerel ağda çalışır. Sunucu birden fazla istemciyi aynı anda kabul eder.
- **Kullanıcı adıyla bağlanma:** İstemci bağlanınca kullanıcı adını gönderir. Boş, 20 karakterden uzun, ayrılmış (`Sunucu`) veya o anda başka biri tarafından kullanılan adlar sunucu tarafından reddedilir ve istemciye nedeni bildirilir.
- **Zaman bilgisi:** Gönderilen ve alınan her mesaj `[HH:mm:ss]` zamanıyla gösterilir. Kendi mesajlarınız, başkalarının mesajları, özel mesajlar ve sistem mesajları farklı renklerdedir.
- **Bağlan / Mesaj Gönder / Bağlantıyı Kes** butonları. Butonlar bağlantı durumuna göre etkin/pasif olur.
- **Hata yönetimi:** Sunucu kapalıysa, port yanlışsa, 5 saniyede bağlantı kurulamazsa veya bağlantı koparsa uygulama kapanmaz. Anlaşılır bir Türkçe mesaj gösterilir.
- **Sunucuda istemci listesi:** Her istemcinin kullanıcı adı, IP:port adresi, bağlanma saati ve gönderdiği mesaj sayısı listelenir.

### İsteğe bağlı geliştirmeler
- **Birden fazla istemci, tek oda:** Katılma ve ayrılma bilgileri tüm kullanıcılara sistem mesajı olarak iletilir. Çevrimiçi kullanıcı listesi otomatik güncellenir.
- **Özel mesaj:** Yalnızca gönderen ve alıcı görür. Alıcı çevrimdışıysa gönderene bildirilir. Sunucu günlüğüne özel mesajın **içeriği yazılmaz**, sadece kimden kime gittiği yazılır.
- **Mesaj geçmişini kaydetme:** İstemcide **Geçmişi Kaydet**, sunucuda **Günlüğü Kaydet** ile `.txt` dosyasına yazılır.

### Ek özellikler
- Sunucudan tüm kullanıcılara **duyuru** gönderme.
- Sunucu durdurulduğunda istemcilere "sunucu kapanıyor" mesajı gönderilir. İstemciler bağlantının neden kesildiğini gösterir.
- Renkli sunucu günlüğü (bağlanma, ayrılma, mesaj, hata).
- Mesaj uzunluğu 1000 karakterle sınırlıdır.

## Mesaj Protokolü

Her mesaj JSON'a çevrilip **tek satır** olarak gönderilir (satır sonu = mesaj sonu). Böylece TCP akışında mesajların nerede bittiği kolayca anlaşılır.

```json
{"Tur":"Katil","Gonderen":"Enes","Alici":null,"Icerik":"","Zaman":"2026-11-28T18:40:10+03:00","Kullanicilar":null}
{"Tur":"Sohbet","Gonderen":"Enes","Alici":null,"Icerik":"Merhaba!","Zaman":"2026-11-28T18:40:10+03:00","Kullanicilar":null}
{"Tur":"Ozel","Gonderen":"Enes","Alici":"Ahmet","Icerik":"Yar\u0131n g\u00F6r\u00FC\u015F\u00FCr\u00FCz","Zaman":"2026-11-28T18:40:10+03:00","Kullanicilar":null}
```

`System.Text.Json` Türkçe karakterleri `\uXXXX` biçiminde yazar, karşı taraf okurken asıl hâline çevirir. Sohbet penceresinde son mesaj şöyle görünür: `[18:40:10] (Özel) Enes → Ahmet: Yarın görüşürüz`

Mesaj türleri: `Katil`, `KatilimOnay`, `KatilimRed`, `Sohbet`, `Ozel`, `Sistem`, `KullaniciListesi`, `Ayril`, `SunucuKapaniyor`.

## Proje Yapısı

```
YMH219-ChatApp/
├── YMH219-ChatApp.sln
├── ChatOrtak/                   Sunucu ve istemcinin ortak kullandığı sınıf kütüphanesi
│   ├── Bilgi.cs                 Varsayılan port, sınırlar
│   ├── MesajTuru.cs             Mesaj türleri (enum)
│   ├── Mesaj.cs                 Mesaj modeli, JSON satırına çevirme / çözme
│   ├── BagliIstemci.cs          Sunucudaki tek bağlantı: okuyucu, yazıcı, gönderme kilidi
│   ├── SohbetSunucusu.cs        TcpListener, istemci kabul döngüsü, yayın, özel mesaj
│   ├── SohbetIstemcisi.cs       TcpClient, bağlanma, okuma döngüsü, gönderme
│   └── SohbetBaglantiException.cs
├── ChatSunucu/                  Sunucu arayüzü (Windows Forms)
│   └── Formlar/SunucuForm.cs
└── ChatIstemci/                 İstemci arayüzü (Windows Forms)
    └── Formlar/IstemciForm.cs
```

## Nesne Tabanlı Tasarım

```
             ChatOrtak (sınıf kütüphanesi)
   SohbetSunucusu ──1..*──> BagliIstemci ──> TcpClient / StreamReader / StreamWriter
        │  events: IstemciBaglandi, IstemciAyrildi, MesajIletildi, Gunluk
        ▼
   SunucuForm (ChatSunucu)

   SohbetIstemcisi ──> TcpClient
        │  events: MesajAlindi, KullanicilarGuncellendi, BaglantiKesildi
        ▼
   IstemciForm (ChatIstemci)
```

- **Katmanlı yapı:** Ağ kodu arayüzden ayrıdır. Formlar yalnızca `SohbetSunucusu` / `SohbetIstemcisi` sınıflarının metotlarını çağırır ve olaylarını dinler. Aynı kütüphane başka bir arayüzle (ör. konsol) de kullanılabilir.
- **Kapsülleme:** Bağlantı durumu (`Bagli`, `Calisiyor`) dışarıdan yalnızca okunabilir. Bağlı istemci listesi `IReadOnlyList` olarak verilir.
- **Olaylar (event):** Ağdan gelen veriler arka plan iş parçacığında okunur. Formlar olayları `BeginInvoke` ile arayüz iş parçacığına aktararak günceller (çapraz iş parçacığı hatası oluşmaz).
- **Eş zamanlılık:** Aynı bağlantıya iki mesajın aynı anda yazılmaması için `SemaphoreSlim` kilidi, istemci listesi için `ConcurrentDictionary` kullanılır.
- **Hata yönetimi:** Bağlantı hataları `SohbetBaglantiException` ile anlaşılır mesajlara çevrilir. Bir istemcinin kopması sunucuyu veya diğer istemcileri etkilemez.

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden gönderilir. Yalnızca güvenilir yerel ağda kullanılmalıdır (ileride `SslStream` eklenebilir).
- Kullanıcı doğrulaması (şifre) yoktur. Kullanıcı adı yalnızca o oturum için ayırt edicidir.
- Sunucu yeniden başlatılınca geçmiş mesajlar istemcilere gönderilmez. Geçmiş sadece istemcinin kendi penceresinde tutulur.
- İleride eklenebilecekler: birden fazla oda, dosya gönderme, "yazıyor..." göstergesi.
