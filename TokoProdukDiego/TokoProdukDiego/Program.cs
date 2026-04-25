using System;
using System.Collections.Generic;

// CLASS PRODUK (PARENT)
class Produk
{
    public string? nama;
    public double harga;

    public void InfoProduk()
    {
        Console.WriteLine("Nama Produk : " + nama);
        Console.WriteLine("Harga       : " + harga);
    }

    public virtual void Kategori()
    {
        Console.WriteLine("Kategori: Produk Umum");
    }
}

// ELEKTRONIK (TURUNAN PRODUK)
class Elektronik : Produk
{
    public int garansi;

    public void CekGaransi()
    {
        Console.WriteLine("Garansi: " + garansi + " bulan");
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: Elektronik");
    }
}

// MAKANAN (TURUNAN PRODUK)
class Makanan : Produk
{
    public DateTime tanggalKadaluarsa;

    public void CekKadaluarsa()
    {
        Console.WriteLine("Kadaluarsa: " + tanggalKadaluarsa.ToShortDateString());
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: Makanan");
    }
}

// LAPTOP (TURUNAN ELEKTRONIK)
class Laptop : Elektronik
{
    public void InstallSoftware()
    {
        Console.WriteLine("Laptop menginstall software...");
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: Laptop (Elektronik)");
    }
}

// HP (TURUNAN ELEKTRONIK)
class HP : Elektronik
{
    public void Telepon()
    {
        Console.WriteLine("HP digunakan untuk telepon...");
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: HP (Elektronik)");
    }
}

// SNACK (TURUNAN MAKANAN)
class Snack : Makanan
{
    public void Makan()
    {
        Console.WriteLine("Snack sedang dimakan...");
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: Snack (Makanan)");
    }
}

// MINUMAN (TURUNAN MAKANAN)
class Minuman : Makanan
{
    public void Dinginkan()
    {
        Console.WriteLine("Minuman sedang didinginkan...");
    }

    public override void Kategori()
    {
        Console.WriteLine("Kategori: Minuman (Makanan)");
    }
}

// TOKO (MENYIMPAN PRODUK)
class Toko
{
    public List<Produk> daftarProduk = new List<Produk>();

    public void TambahProduk(Produk produk)
    {
        daftarProduk.Add(produk);
    }

    public void DaftarProduk()
    {
        foreach (Produk p in daftarProduk)
        {
            p.InfoProduk();
            p.Kategori();
            Console.WriteLine("-------------------");
        }
    }
}

// MAIN PROGRAM
class Program
{
    static void Main(string[] args)
    {
        Toko toko = new Toko();

        // BUAT OBJEK
        Laptop laptop = new Laptop();
        laptop.nama = "Predator Helios";
        laptop.harga = 30000000;
        laptop.garansi = 24;

        Snack snack = new Snack();
        snack.nama = "Magnum";
        snack.harga = 20000;
        snack.tanggalKadaluarsa = new DateTime(2026, 12, 31);

        HP hp = new HP();
        hp.nama = "Poco";
        hp.harga = 5000000;
        hp.garansi = 12;

        Minuman minuman = new Minuman();
        minuman.nama = "Teh Rio";
        minuman.harga = 5000;
        minuman.tanggalKadaluarsa = new DateTime(2025, 10, 10);

        // TAMBAH KE TOKO
        toko.TambahProduk(laptop);
        toko.TambahProduk(snack);
        toko.TambahProduk(hp);
        toko.TambahProduk(minuman);

        // TAMPILKAN SEMUA
        Console.WriteLine("=== DAFTAR PRODUK ===");
        toko.DaftarProduk();

        // DEMO POLYMORPHISM
        Console.WriteLine("\n=== POLYMORPHISM ===");
        Produk p1 = laptop;
        Produk p2 = snack;

        p1.Kategori();
        p2.Kategori();

        // METHOD KHUSUS
        Console.WriteLine("\n=== METHOD KHUSUS ===");
        laptop.InstallSoftware();
        hp.Telepon();
        snack.Makan();
        minuman.Dinginkan();

        Console.ReadLine();
    }
}