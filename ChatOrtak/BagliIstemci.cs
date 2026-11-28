using System.Net.Sockets;
using System.Text;

namespace ChatOrtak;

/// <summary>
/// Sunucu tarafında, bağlı olan bir istemciyi temsil eder. Okuma ve yazma
/// StreamReader / StreamWriter ile NetworkStream üzerinden yapılır.
/// </summary>
public sealed class BagliIstemci
{
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private readonly TcpClient _tcp;
    private readonly StreamReader _okuyucu;
    private readonly StreamWriter _yazici;

    // Aynı anda iki görev bu istemciye yazarsa mesajlar karışmasın diye kilit
    private readonly SemaphoreSlim _yazmaKilidi = new(1, 1);

    private int _mesajSayisi;

    public string? KullaniciAdi { get; internal set; }

    /// <summary>İstemcinin IP adresi ve portu (ör. 127.0.0.1:52344).</summary>
    public string Adres { get; }

    public DateTime BaglanmaZamani { get; } = DateTime.Now;

    public int MesajSayisi => _mesajSayisi;

    internal BagliIstemci(TcpClient tcp)
    {
        _tcp = tcp;
        NetworkStream akis = tcp.GetStream();
        _okuyucu = new StreamReader(akis, Utf8);
        _yazici = new StreamWriter(akis, Utf8) { AutoFlush = true, NewLine = "\n" };
        Adres = tcp.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";
    }

    internal void MesajSayisiniArtir() => Interlocked.Increment(ref _mesajSayisi);

    /// <summary>Bir sonraki geçerli mesajı okur. Bağlantı kapandıysa null döner.</summary>
    internal async Task<Mesaj?> OkuAsync(CancellationToken token)
    {
        while (true)
        {
            string? satir = await _okuyucu.ReadLineAsync(token).ConfigureAwait(false);
            if (satir is null)
            {
                return null;
            }

            Mesaj? mesaj = Mesaj.Coz(satir);
            if (mesaj is not null)
            {
                return mesaj; // bozuk satırlar atlanır
            }
        }
    }

    internal async Task GonderAsync(Mesaj mesaj)
    {
        await _yazmaKilidi.WaitAsync().ConfigureAwait(false);
        try
        {
            await _yazici.WriteLineAsync(mesaj.Serilestir()).ConfigureAwait(false);
        }
        finally
        {
            _yazmaKilidi.Release();
        }
    }

    internal void Kapat()
    {
        try
        {
            _tcp.Close();
        }
        catch (Exception)
        {
            // Zaten kapalıysa önemli değil
        }
    }

    public override string ToString() => $"{KullaniciAdi ?? "?"} ({Adres})";
}
