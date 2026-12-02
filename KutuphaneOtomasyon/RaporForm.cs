using System.Data;
using System.Text;

namespace KutuphaneOtomasyon;

public class RaporForm : Form
{
    DateTimePicker dtpBas, dtpBit;
    ComboBox cmbDurum;
    TextBox txtAra;
    DataGridView grid;

    public RaporForm()
    {
        Text = "Raporlar";
        Size = new Size(900, 560);
        StartPosition = FormStartPosition.CenterParent;

        Yardimci.Etiket(this, "Başlangıç:", 15, 15);
        dtpBas = new DateTimePicker { Left = 85, Top = 15, Width = 110, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
        Yardimci.Etiket(this, "Bitiş:", 215, 15);
        dtpBit = new DateTimePicker { Left = 255, Top = 15, Width = 110, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        Yardimci.Etiket(this, "Durum:", 385, 15);
        cmbDurum = new ComboBox { Left = 435, Top = 15, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbDurum.Items.AddRange(new object[] { "Tümü", "Ödünçte", "Gecikmiş", "İade edildi" });
        cmbDurum.SelectedIndex = 0;
        Yardimci.Etiket(this, "Kitap/Üye:", 565, 15);
        txtAra = Yardimci.Kutu(this, 635, 15, 130);
        Controls.AddRange(new Control[] { dtpBas, dtpBit, cmbDurum });

        Yardimci.Buton(this, "Ödünç Listesi", 15, 55, (s, e) => OduncRaporu(), 130);
        Yardimci.Buton(this, "En Çok Ödünç Alınan Kitaplar", 155, 55, (s, e) => EnCokKitap(), 200);
        Yardimci.Buton(this, "En Aktif Üyeler", 365, 55, (s, e) => EnAktifUye(), 130);
        Yardimci.Buton(this, "Geciken Kitaplar", 505, 55, (s, e) => { cmbDurum.SelectedItem = "Gecikmiş"; OduncRaporu(); }, 130);
        Yardimci.Buton(this, "CSV'ye Aktar", 645, 55, CsvAktar, 120);

        grid = Yardimci.Grid(this, 15, 100, 860, 410);
        OduncRaporu();
    }

    (string, object)[] Tarihler() => new (string, object)[]
    {
        ("@b", dtpBas.Value.ToString("yyyy-MM-dd")),
        ("@s", dtpBit.Value.ToString("yyyy-MM-dd"))
    };

    void OduncRaporu()
    {
        string sql = @"SELECT * FROM (
            SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, o.OduncTarihi, o.SonTeslimTarihi, o.IadeTarihi,
              CASE WHEN o.IadeTarihi IS NOT NULL THEN 'İade edildi'
                   WHEN o.SonTeslimTarihi < date('now') THEN 'Gecikmiş' ELSE 'Ödünçte' END AS Durum
            FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId JOIN Uyeler u ON u.Id=o.UyeId
            WHERE o.OduncTarihi BETWEEN @b AND @s AND (k.Ad LIKE @m OR u.AdSoyad LIKE @m))
            WHERE (@d='Tümü' OR Durum=@d)
            ORDER BY OduncTarihi DESC";
        var p = Tarihler().Concat(new (string, object)[]
        {
            ("@m", "%" + txtAra.Text.Trim() + "%"), ("@d", cmbDurum.SelectedItem.ToString())
        }).ToArray();
        Goster(Veritabani.Tablo(sql, p));
    }

    void EnCokKitap() => Goster(Veritabani.Tablo(@"
        SELECT k.Ad AS Kitap, k.Yazar, k.Kategori, COUNT(*) AS OduncSayisi
        FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId
        WHERE o.OduncTarihi BETWEEN @b AND @s
        GROUP BY k.Id ORDER BY OduncSayisi DESC LIMIT 10", Tarihler()));

    void EnAktifUye() => Goster(Veritabani.Tablo(@"
        SELECT u.AdSoyad AS Uye, u.Telefon, COUNT(*) AS OduncSayisi
        FROM Oduncler o JOIN Uyeler u ON u.Id=o.UyeId
        WHERE o.OduncTarihi BETWEEN @b AND @s
        GROUP BY u.Id ORDER BY OduncSayisi DESC LIMIT 10", Tarihler()));

    void Goster(DataTable dt)
    {
        grid.DataSource = dt;
        if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
        Text = $"Raporlar - {dt.Rows.Count} kayıt";
    }

    void CsvAktar(object s, EventArgs e)
    {
        if (grid.DataSource is not DataTable dt || dt.Rows.Count == 0) { Yardimci.Uyari("Aktarılacak veri yok."); return; }
        using var sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "rapor.csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
        foreach (DataRow r in dt.Rows) sb.AppendLine(string.Join(";", r.ItemArray.Select(x => x?.ToString())));
        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
        Yardimci.Bilgi("Rapor kaydedildi.");
    }
}
