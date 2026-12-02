using System.Data;

namespace KutuphaneOtomasyon;

public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public string Kategori { get; set; }
    public int Stok { get; set; }

    // Yeni kayıt için constructor
    public Kitap(string ad, string yazar, string kategori, int stok)
    {
        Ad = ad; Yazar = yazar; Kategori = kategori; Stok = stok;
    }

    // Var olan kayıt için constructor
    public Kitap(int id, string ad, string yazar, string kategori, int stok)
        : this(ad, yazar, kategori, stok) { Id = id; }

    public void Ekle() => Veritabani.Calistir(
        "INSERT INTO Kitaplar(Ad,Yazar,Kategori,Stok) VALUES(@a,@y,@k,@s)",
        ("@a", Ad), ("@y", Yazar), ("@k", Kategori), ("@s", Stok));

    public void Guncelle() => Veritabani.Calistir(
        "UPDATE Kitaplar SET Ad=@a,Yazar=@y,Kategori=@k,Stok=@s WHERE Id=@id",
        ("@a", Ad), ("@y", Yazar), ("@k", Kategori), ("@s", Stok), ("@id", Id));

    // Ödünçte olan kitap silinemez
    public bool Sil()
    {
        var aktif = Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM Oduncler WHERE KitapId=@id AND IadeTarihi IS NULL", ("@id", Id)));
        if (aktif > 0) return false;
        Veritabani.Calistir("DELETE FROM Oduncler WHERE KitapId=@id", ("@id", Id));
        Veritabani.Calistir("DELETE FROM Kitaplar WHERE Id=@id", ("@id", Id));
        return true;
    }

    public static DataTable Ara(string metin) => Veritabani.Tablo(
        "SELECT * FROM Kitaplar WHERE Ad LIKE @m OR Yazar LIKE @m OR Kategori LIKE @m ORDER BY Ad",
        ("@m", "%" + metin + "%"));
}

public class Uye
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Telefon { get; set; }
    public string Email { get; set; }
    public DateTime KayitTarihi { get; set; }

    public Uye(string adSoyad, string telefon, string email)
    {
        AdSoyad = adSoyad; Telefon = telefon; Email = email; KayitTarihi = DateTime.Today;
    }

    public Uye(int id, string adSoyad, string telefon, string email) : this(adSoyad, telefon, email)
    { Id = id; }

    public void Ekle() => Veritabani.Calistir(
        "INSERT INTO Uyeler(AdSoyad,Telefon,Email,KayitTarihi) VALUES(@a,@t,@e,@k)",
        ("@a", AdSoyad), ("@t", Telefon), ("@e", Email), ("@k", KayitTarihi.ToString("yyyy-MM-dd")));

    public void Guncelle() => Veritabani.Calistir(
        "UPDATE Uyeler SET AdSoyad=@a,Telefon=@t,Email=@e WHERE Id=@id",
        ("@a", AdSoyad), ("@t", Telefon), ("@e", Email), ("@id", Id));

    // Üzerinde ödünç kitap olan üye silinemez
    public bool Sil()
    {
        var aktif = Convert.ToInt32(Veritabani.Deger(
            "SELECT COUNT(*) FROM Oduncler WHERE UyeId=@id AND IadeTarihi IS NULL", ("@id", Id)));
        if (aktif > 0) return false;
        Veritabani.Calistir("DELETE FROM Oduncler WHERE UyeId=@id", ("@id", Id));
        Veritabani.Calistir("DELETE FROM Uyeler WHERE Id=@id", ("@id", Id));
        return true;
    }

    public static DataTable Ara(string metin) => Veritabani.Tablo(
        "SELECT * FROM Uyeler WHERE AdSoyad LIKE @m OR Telefon LIKE @m OR Email LIKE @m ORDER BY AdSoyad",
        ("@m", "%" + metin + "%"));
}

public class Odunc
{
    public int Id { get; set; }
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public DateTime OduncTarihi { get; set; }
    public DateTime SonTeslimTarihi { get; set; }

    public Odunc(int kitapId, int uyeId, DateTime sonTeslim)
    {
        KitapId = kitapId; UyeId = uyeId;
        OduncTarihi = DateTime.Today; SonTeslimTarihi = sonTeslim;
    }

    public bool Ver()
    {
        var stok = Convert.ToInt32(Veritabani.Deger("SELECT Stok FROM Kitaplar WHERE Id=@id", ("@id", KitapId)));
        if (stok <= 0) return false;
        Veritabani.Calistir(
            "INSERT INTO Oduncler(KitapId,UyeId,OduncTarihi,SonTeslimTarihi) VALUES(@k,@u,@o,@s)",
            ("@k", KitapId), ("@u", UyeId),
            ("@o", OduncTarihi.ToString("yyyy-MM-dd")), ("@s", SonTeslimTarihi.ToString("yyyy-MM-dd")));
        Veritabani.Calistir("UPDATE Kitaplar SET Stok=Stok-1 WHERE Id=@id", ("@id", KitapId));
        return true;
    }

    public static void IadeAl(int oduncId)
    {
        var kitapId = Convert.ToInt32(Veritabani.Deger("SELECT KitapId FROM Oduncler WHERE Id=@id", ("@id", oduncId)));
        Veritabani.Calistir("UPDATE Oduncler SET IadeTarihi=@t WHERE Id=@id",
            ("@t", DateTime.Today.ToString("yyyy-MM-dd")), ("@id", oduncId));
        Veritabani.Calistir("UPDATE Kitaplar SET Stok=Stok+1 WHERE Id=@id", ("@id", kitapId));
    }

    public static DataTable Aktifler() => Veritabani.Tablo(@"
        SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, o.OduncTarihi, o.SonTeslimTarihi
        FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId JOIN Uyeler u ON u.Id=o.UyeId
        WHERE o.IadeTarihi IS NULL ORDER BY o.SonTeslimTarihi");
}
