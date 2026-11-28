namespace ChatOrtak;

/// <summary>
/// Bağlantı kurulamadığında veya koptuğunda fırlatılır. Mesajı doğrudan kullanıcıya
/// gösterilebilecek şekilde Türkçe ve anlaşılırdır.
/// </summary>
public class SohbetBaglantiException : Exception
{
    public SohbetBaglantiException(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }
}
