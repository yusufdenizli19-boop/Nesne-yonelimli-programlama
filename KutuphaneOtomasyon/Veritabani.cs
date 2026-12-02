using System.Data;
using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyon;

// Tüm veritabanı işlemleri burada toplanır
public static class Veritabani
{
    const string Cs = "Data Source=kutuphane.db";

    public static void Olustur()
    {
        Calistir(@"CREATE TABLE IF NOT EXISTS Kitaplar(
            Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL, Yazar TEXT,
            Kategori TEXT, Stok INTEGER NOT NULL DEFAULT 0);");
        Calistir(@"CREATE TABLE IF NOT EXISTS Uyeler(
            Id INTEGER PRIMARY KEY AUTOINCREMENT, AdSoyad TEXT NOT NULL, Telefon TEXT,
            Email TEXT, KayitTarihi TEXT);");
        Calistir(@"CREATE TABLE IF NOT EXISTS Oduncler(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            KitapId INTEGER NOT NULL, UyeId INTEGER NOT NULL,
            OduncTarihi TEXT NOT NULL, SonTeslimTarihi TEXT NOT NULL, IadeTarihi TEXT,
            FOREIGN KEY(KitapId) REFERENCES Kitaplar(Id),
            FOREIGN KEY(UyeId) REFERENCES Uyeler(Id));");
    }

    static SqliteCommand Komut(SqliteConnection c, string sql, (string, object)[] p)
    {
        var k = c.CreateCommand();
        k.CommandText = sql;
        foreach (var (ad, deger) in p) k.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
        return k;
    }

    public static int Calistir(string sql, params (string, object)[] p)
    {
        using var c = new SqliteConnection(Cs); c.Open();
        return Komut(c, sql, p).ExecuteNonQuery();
    }

    public static DataTable Tablo(string sql, params (string, object)[] p)
    {
        using var c = new SqliteConnection(Cs); c.Open();
        var dt = new DataTable();
        using var r = Komut(c, sql, p).ExecuteReader();
        dt.Load(r);
        return dt;
    }

    public static object Deger(string sql, params (string, object)[] p)
    {
        using var c = new SqliteConnection(Cs); c.Open();
        return Komut(c, sql, p).ExecuteScalar();
    }
}
