namespace ChatOrtak;

/// <summary>Sunucu ile istemci arasında gidip gelen mesajların türleri.</summary>
public enum MesajTuru
{
    /// <summary>İstemci → Sunucu: bu kullanıcı adıyla katılmak istiyorum.</summary>
    Katil,

    /// <summary>Sunucu → İstemci: katılım kabul edildi (çevrimiçi kullanıcı listesiyle).</summary>
    KatilimOnay,

    /// <summary>Sunucu → İstemci: katılım reddedildi (ör. kullanıcı adı alınmış).</summary>
    KatilimRed,

    /// <summary>Herkese giden sohbet mesajı.</summary>
    Sohbet,

    /// <summary>Tek bir kullanıcıya giden özel mesaj.</summary>
    Ozel,

    /// <summary>Sunucunun bilgilendirme mesajı (katıldı, ayrıldı, duyuru, hata).</summary>
    Sistem,

    /// <summary>Sunucu → İstemci: güncel çevrimiçi kullanıcı listesi.</summary>
    KullaniciListesi,

    /// <summary>İstemci → Sunucu: sohbetten ayrılıyorum.</summary>
    Ayril,

    /// <summary>Sunucu → İstemci: sunucu kapanıyor.</summary>
    SunucuKapaniyor
}
