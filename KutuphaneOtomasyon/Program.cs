namespace KutuphaneOtomasyon;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Veritabani.Olustur();
        Application.Run(new AnaForm());
    }
}
