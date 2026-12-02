namespace KutuphaneOtomasyon;

public class OduncForm : Form
{
    ComboBox cmbUye, cmbKitap;
    DateTimePicker dtpSon;
    DataGridView grid;

    public OduncForm()
    {
        Text = "Ödünç İşlemleri";
        Size = new Size(820, 500);
        StartPosition = FormStartPosition.CenterParent;

        Yardimci.Etiket(this, "Üye:", 15, 15);
        cmbUye = new ComboBox { Left = 90, Top = 15, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        Controls.Add(cmbUye);

        Yardimci.Etiket(this, "Kitap:", 15, 50);
        cmbKitap = new ComboBox { Left = 90, Top = 50, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        Controls.Add(cmbKitap);

        Yardimci.Etiket(this, "Son teslim:", 340, 15);
        dtpSon = new DateTimePicker { Left = 420, Top = 15, Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(15) };
        Controls.Add(dtpSon);

        Yardimci.Buton(this, "Ödünç Ver", 580, 12, OduncVer, 120);
        Yardimci.Buton(this, "İade Al", 580, 47, IadeAl, 120);

        Yardimci.Etiket(this, "Şu an ödünçte olan kitaplar:", 15, 90);
        grid = Yardimci.Grid(this, 15, 120, 780, 330);
        Yenile();
    }

    void Yenile()
    {
        cmbUye.DataSource = Veritabani.Tablo("SELECT Id, AdSoyad FROM Uyeler ORDER BY AdSoyad");
        cmbUye.DisplayMember = "AdSoyad"; cmbUye.ValueMember = "Id";
        cmbKitap.DataSource = Veritabani.Tablo("SELECT Id, Ad || ' (stok: ' || Stok || ')' AS Ad FROM Kitaplar WHERE Stok>0 ORDER BY Ad");
        cmbKitap.DisplayMember = "Ad"; cmbKitap.ValueMember = "Id";
        grid.DataSource = Odunc.Aktifler();
        if (grid.Columns.Count > 0) grid.Columns["Id"].Visible = false;
    }

    void OduncVer(object s, EventArgs e)
    {
        if (cmbUye.SelectedValue == null || cmbKitap.SelectedValue == null) { Yardimci.Uyari("Üye ve kitap seçin."); return; }
        if (dtpSon.Value.Date < DateTime.Today) { Yardimci.Uyari("Son teslim tarihi geçmiş olamaz."); return; }
        var o = new Odunc(Convert.ToInt32(cmbKitap.SelectedValue), Convert.ToInt32(cmbUye.SelectedValue), dtpSon.Value.Date);
        if (!o.Ver()) Yardimci.Uyari("Kitap stokta yok.");
        Yenile();
    }

    void IadeAl(object s, EventArgs e)
    {
        if (grid.CurrentRow == null) { Yardimci.Uyari("Listeden iade edilecek kaydı seçin."); return; }
        Odunc.IadeAl(Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value));
        Yardimci.Bilgi("İade alındı.");
        Yenile();
    }
}
