namespace KutuphaneOtomasyon;

public class KitapForm : Form
{
    TextBox txtAd, txtYazar, txtKategori, txtStok, txtAra;
    DataGridView grid;
    int seciliId = 0;

    public KitapForm()
    {
        Text = "Kitap İşlemleri";
        Size = new Size(820, 520);
        StartPosition = FormStartPosition.CenterParent;

        Yardimci.Etiket(this, "Kitap Adı:", 15, 15);  txtAd = Yardimci.Kutu(this, 90, 15, 200);
        Yardimci.Etiket(this, "Yazar:", 15, 45);      txtYazar = Yardimci.Kutu(this, 90, 45, 200);
        Yardimci.Etiket(this, "Kategori:", 310, 15);  txtKategori = Yardimci.Kutu(this, 380, 15, 150);
        Yardimci.Etiket(this, "Stok:", 310, 45);      txtStok = Yardimci.Kutu(this, 380, 45, 60);

        Yardimci.Buton(this, "Ekle", 560, 12, Ekle, 100);
        Yardimci.Buton(this, "Güncelle", 670, 12, Guncelle, 100);
        Yardimci.Buton(this, "Sil", 560, 45, Sil, 100);
        Yardimci.Buton(this, "Temizle", 670, 45, (s, e) => Temizle(), 100);

        Yardimci.Etiket(this, "Ara:", 15, 85);
        txtAra = Yardimci.Kutu(this, 90, 85, 200);
        txtAra.TextChanged += (s, e) => Listele();

        grid = Yardimci.Grid(this, 15, 120, 780, 340);
        grid.SelectionChanged += GridSecim;
        Listele();
    }

    void Listele() { grid.DataSource = Kitap.Ara(txtAra.Text.Trim()); if (grid.Columns.Count > 0) grid.Columns["Id"].Visible = false; }

    void GridSecim(object s, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        var r = grid.CurrentRow;
        seciliId = Convert.ToInt32(r.Cells["Id"].Value);
        txtAd.Text = r.Cells["Ad"].Value?.ToString();
        txtYazar.Text = r.Cells["Yazar"].Value?.ToString();
        txtKategori.Text = r.Cells["Kategori"].Value?.ToString();
        txtStok.Text = r.Cells["Stok"].Value?.ToString();
    }

    void Temizle() { seciliId = 0; txtAd.Clear(); txtYazar.Clear(); txtKategori.Clear(); txtStok.Clear(); }

    bool Gecerli(out int stok)
    {
        stok = 0;
        if (string.IsNullOrWhiteSpace(txtAd.Text)) { Yardimci.Uyari("Kitap adı boş olamaz."); return false; }
        if (!int.TryParse(txtStok.Text, out stok) || stok < 0) { Yardimci.Uyari("Stok geçerli bir sayı olmalı."); return false; }
        return true;
    }

    void Ekle(object s, EventArgs e)
    {
        if (!Gecerli(out int stok)) return;
        new Kitap(txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(), stok).Ekle();
        Temizle(); Listele();
    }

    void Guncelle(object s, EventArgs e)
    {
        if (seciliId == 0) { Yardimci.Uyari("Önce listeden bir kitap seçin."); return; }
        if (!Gecerli(out int stok)) return;
        new Kitap(seciliId, txtAd.Text.Trim(), txtYazar.Text.Trim(), txtKategori.Text.Trim(), stok).Guncelle();
        Listele();
    }

    void Sil(object s, EventArgs e)
    {
        if (seciliId == 0) { Yardimci.Uyari("Önce listeden bir kitap seçin."); return; }
        if (!Yardimci.Onay("Kitap ve geçmiş ödünç kayıtları silinsin mi?")) return;
        var k = new Kitap(seciliId, txtAd.Text, txtYazar.Text, txtKategori.Text, 0);
        if (!k.Sil()) Yardimci.Uyari("Bu kitap şu an ödünçte, silinemez.");
        Temizle(); Listele();
    }
}
