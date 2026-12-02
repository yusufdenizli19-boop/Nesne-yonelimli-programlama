namespace KutuphaneOtomasyon;

public class UyeForm : Form
{
    TextBox txtAd, txtTel, txtMail, txtAra;
    DataGridView grid;
    int seciliId = 0;

    public UyeForm()
    {
        Text = "Üye İşlemleri";
        Size = new Size(820, 520);
        StartPosition = FormStartPosition.CenterParent;

        Yardimci.Etiket(this, "Ad Soyad:", 15, 15); txtAd = Yardimci.Kutu(this, 90, 15, 200);
        Yardimci.Etiket(this, "Telefon:", 15, 45);  txtTel = Yardimci.Kutu(this, 90, 45, 200);
        Yardimci.Etiket(this, "E-posta:", 310, 15); txtMail = Yardimci.Kutu(this, 380, 15, 170);

        Yardimci.Buton(this, "Kaydet", 570, 12, Ekle, 100);
        Yardimci.Buton(this, "Güncelle", 680, 12, Guncelle, 100);
        Yardimci.Buton(this, "Sil", 570, 45, Sil, 100);
        Yardimci.Buton(this, "Temizle", 680, 45, (s, e) => Temizle(), 100);

        Yardimci.Etiket(this, "Ara:", 15, 85);
        txtAra = Yardimci.Kutu(this, 90, 85, 200);
        txtAra.TextChanged += (s, e) => Listele();

        grid = Yardimci.Grid(this, 15, 120, 780, 340);
        grid.SelectionChanged += GridSecim;
        Listele();
    }

    void Listele() { grid.DataSource = Uye.Ara(txtAra.Text.Trim()); if (grid.Columns.Count > 0) grid.Columns["Id"].Visible = false; }

    void GridSecim(object s, EventArgs e)
    {
        if (grid.CurrentRow == null) return;
        var r = grid.CurrentRow;
        seciliId = Convert.ToInt32(r.Cells["Id"].Value);
        txtAd.Text = r.Cells["AdSoyad"].Value?.ToString();
        txtTel.Text = r.Cells["Telefon"].Value?.ToString();
        txtMail.Text = r.Cells["Email"].Value?.ToString();
    }

    void Temizle() { seciliId = 0; txtAd.Clear(); txtTel.Clear(); txtMail.Clear(); }

    void Ekle(object s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text)) { Yardimci.Uyari("Ad soyad boş olamaz."); return; }
        new Uye(txtAd.Text.Trim(), txtTel.Text.Trim(), txtMail.Text.Trim()).Ekle();
        Temizle(); Listele();
    }

    void Guncelle(object s, EventArgs e)
    {
        if (seciliId == 0) { Yardimci.Uyari("Önce listeden bir üye seçin."); return; }
        new Uye(seciliId, txtAd.Text.Trim(), txtTel.Text.Trim(), txtMail.Text.Trim()).Guncelle();
        Listele();
    }

    void Sil(object s, EventArgs e)
    {
        if (seciliId == 0) { Yardimci.Uyari("Önce listeden bir üye seçin."); return; }
        if (!Yardimci.Onay("Üye silinsin mi?")) return;
        if (!new Uye(seciliId, txtAd.Text, txtTel.Text, txtMail.Text).Sil())
            Yardimci.Uyari("Üyenin iade etmediği kitap var, silinemez.");
        Temizle(); Listele();
    }
}
