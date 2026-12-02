namespace KutuphaneOtomasyon;

public class AnaForm : Form
{
    Label lblOzet;

    public AnaForm()
    {
        Text = "Kütüphane Otomasyonu";
        Size = new Size(420, 400);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        lblOzet = new Label { Left = 20, Top = 15, Width = 360, Height = 60, Font = new Font("Segoe UI", 10) };
        Controls.Add(lblOzet);

        Yardimci.Buton(this, "Kitap İşlemleri", 60, 90, (s, e) => Ac(new KitapForm()), 280);
        Yardimci.Buton(this, "Üye İşlemleri", 60, 140, (s, e) => Ac(new UyeForm()), 280);
        Yardimci.Buton(this, "Ödünç İşlemleri", 60, 190, (s, e) => Ac(new OduncForm()), 280);
        Yardimci.Buton(this, "Raporlar", 60, 240, (s, e) => Ac(new RaporForm()), 280);
        Yardimci.Buton(this, "Çıkış", 60, 300, (s, e) => Close(), 280);
        foreach (Control c in Controls) if (c is Button b) b.Height = 38;

        OzetYenile();
    }

    void Ac(Form f) { f.ShowDialog(); OzetYenile(); }

    void OzetYenile()
    {
        var kitap = Veritabani.Deger("SELECT COUNT(*) FROM Kitaplar");
        var uye = Veritabani.Deger("SELECT COUNT(*) FROM Uyeler");
        var odunc = Veritabani.Deger("SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL");
        lblOzet.Text = $"Toplam kitap türü: {kitap}\nToplam üye: {uye}\nŞu an ödünçte olan: {odunc}";
    }
}
