
//1. class kendaraan
using System;

namespace Pbo2
{
    public class Kendaraan
    {
        public string NoPlat;
        public string Merk;
        public string Warna;
        public int Tahun;

        public void NyalakanMesin()
        {
            Console.WriteLine("Mesin dinyalakan");
        }
        public void MatikanMesin()
        {
            Console.WriteLine("Mesin dimatikan");
        }
        public void TampilkanInfo()
        {
            Console.WriteLine("Menampilkan Info Kendaraan: ");
        }
    }

    public class Mobil : Kendaraan
    {
        public int jumlahPintu;
        public double KapasitasBagasi;
        public bool isSedan;

        public void BukaJendela()
        {
            Console.WriteLine("Jendela mobil dibuka");
        }
        public void NyalakanAC()
        {
            Console.WriteLine("AC mobil dinyalakan");
        }
    }

    public class Motor : Kendaraan
    {
        public string jenisRoda;
        public string tipeStang;

        public void lakukanWheeling()
        {
            Console.WriteLine("Motor melakukan wheeling");
        }
        public void PasangKnalpot()
        {
            Console.WriteLine("Knalpot terpasang");
        }
    }

    public class Karyawan
    {
        public int idKaryawan;
        public string nama;
        public string divisi;
        public double gaji;

        public void presensi()
        {
            Console.WriteLine("Berhasil melakukan presensi");
        }
        public void hitungGaji()
        {
            Console.WriteLine("Menghitung gaji karyawan");
        }
        public void updateJabatan()
        {
            Console.WriteLine("Jabatan diperbarui");
        }

    }

    public class KaryawanTetap : Karyawan
    {
        public double tunjangan;
        public double bonusTahunan;

        public void ajukanCuti()
        {
            Console.WriteLine("Pengajuan cuti tahunan berhasil");
        }
        public void hitungTunjangan()
        {
            Console.WriteLine("Menghitung total tunjangan");
        }
    }

    public class KaryawanKontrak : Karyawan
    {
        public int durasiKontrak;
        public int agensi;

        public void perbaruiKontrak()
        {
            Console.WriteLine("Kontrak diperpanjang");
        }
        public void cekMasaKontrak()
        {
            Console.WriteLine("Sisa kontrak tinggal xx bulan");
        }
    }

    public class ProdukSupermarket
    {
        public string kodeBarang;
        public string namaBarang;
        public double harga;
        public int stok;

        public void updateStok()
        {
            Console.WriteLine("Stok barang diperbarui");
        }
        public void cekKadaluarsa()
        {
            Console.WriteLine("Mengecek tanggal kadaluarsa");
        }
        public void TampilkanHarga()
        {
            Console.WriteLine("Harga produk adalah xx");
        }
    }

    public class BuahSayur : ProdukSupermarket
    {
        public DateTime tanggalPanen;
        public float suhuPenyimpanan;

        public void cekNutrisi()
        {
            Console.WriteLine("Kandungan nutrisi baik");
        }
        public void cekKesegaran()
        {
            Console.WriteLine("Produk masih segar");
        }
    }

    public class Elektronik : ProdukSupermarket
    {
        public int masaGaransi;
        public int daya;

        public void cekFungsi()
        {
            Console.WriteLine("Fungsi elektronik baik");
        }
        public void cetakGaransi()
        {
            Console.WriteLine("Kartu garansi berhasil dicetak");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("RUNNING PROGRAM TUGAS 2");
            Console.WriteLine(" ");

            Mobil tesMobil = new Mobil();
            tesMobil.NyalakanMesin();
            tesMobil.Warna = "Merah";
        }
    }
}