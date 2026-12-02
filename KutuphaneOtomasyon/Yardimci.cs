namespace KutuphaneOtomasyon;

// Formlarda kod ile kontrol oluşturmayı kolaylaştıran yardımcı sınıf
public static class Yardimci
{
    public static Label Etiket(Control p, string metin, int x, int y)
    {
        var l = new Label { Text = metin, Left = x, Top = y + 3, AutoSize = true };
        p.Controls.Add(l); return l;
    }

    public static TextBox Kutu(Control p, int x, int y, int w = 150)
    {
        var t = new TextBox { Left = x, Top = y, Width = w };
        p.Controls.Add(t); return t;
    }

    public static Button Buton(Control p, string metin, int x, int y, EventHandler tikla, int w = 110)
    {
        var b = new Button { Text = metin, Left = x, Top = y, Width = w, Height = 28 };
        b.Click += tikla; p.Controls.Add(b); return b;
    }

    public static DataGridView Grid(Control p, int x, int y, int w, int h)
    {
        var g = new DataGridView
        {
            Left = x, Top = y, Width = w, Height = h,
            ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        p.Controls.Add(g); return g;
    }

    public static void Bilgi(string m) => MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Uyari(string m) => MessageBox.Show(m, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Onay(string m) => MessageBox.Show(m, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
