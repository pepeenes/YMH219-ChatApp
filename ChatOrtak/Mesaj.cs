using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatOrtak;

/// <summary>
/// Ağ üzerinden gönderilen tek bir mesaj. Her mesaj JSON'a çevrilip tek satır olarak
/// gönderilir; karşı taraf satırı okuyup tekrar <see cref="Mesaj"/> nesnesine çevirir.
/// </summary>
public sealed class Mesaj
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public MesajTuru Tur { get; init; }

    /// <summary>Mesajı gönderen kullanıcının adı (sunucu mesajlarında "Sunucu").</summary>
    public string Gonderen { get; init; } = string.Empty;

    /// <summary>Özel mesajın alıcısı; herkese giden mesajlarda null.</summary>
    public string? Alici { get; init; }

    public string Icerik { get; init; } = string.Empty;

    public DateTime Zaman { get; init; } = DateTime.Now;

    /// <summary>KatilimOnay ve KullaniciListesi mesajlarında çevrimiçi kullanıcılar.</summary>
    public List<string>? Kullanicilar { get; init; }

    /// <summary>Mesajı tek satırlık JSON metnine çevirir (JSON içinde satır sonu kaçış karakteriyle yazılır).</summary>
    public string Serilestir() => JsonSerializer.Serialize(this, Secenekler);

    /// <summary>Gelen satırı mesaja çevirir. Satır geçerli bir mesaj değilse null döner.</summary>
    public static Mesaj? Coz(string? satir)
    {
        if (string.IsNullOrWhiteSpace(satir))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<Mesaj>(satir, Secenekler);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static Mesaj Sistem(string icerik) => new()
    {
        Tur = MesajTuru.Sistem,
        Gonderen = Bilgi.SunucuAdi,
        Icerik = icerik
    };

    /// <summary>Sohbet penceresinde ve geçmiş dosyasında kullanılan okunabilir biçim.</summary>
    public override string ToString() => Tur switch
    {
        MesajTuru.Sohbet => $"[{Zaman:HH:mm:ss}] {Gonderen}: {Icerik}",
        MesajTuru.Ozel => $"[{Zaman:HH:mm:ss}] (Özel) {Gonderen} → {Alici}: {Icerik}",
        _ => $"[{Zaman:HH:mm:ss}] *** {Icerik}"
    };
}
