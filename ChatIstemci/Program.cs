using ChatIstemci.Formlar;

namespace ChatIstemci;

internal static class Program
{
    /// <summary>
    /// İstemci uygulamasının giriş noktası. Aynı bilgisayarda birden fazla istemci açılabilir.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new IstemciForm());
    }
}
