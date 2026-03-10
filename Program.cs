
//1. class kendaraan
using System;
using System.Net.Http.Headers;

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
        public string agensi;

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
            tesMobil.TampilkanInfo();
            tesMobil.Merk = "Innova";
            tesMobil.jumlahPintu = 4;
            Console.WriteLine("Merk = " + tesMobil.Merk);
            Console.WriteLine("Jumlah Pintu = " + tesMobil.jumlahPintu);
            Console.WriteLine("\n");

            Motor tesMotor = new Motor();
            tesMotor.PasangKnalpot();
            tesMotor.TampilkanInfo();
            tesMotor.NoPlat = "B 34 UTY";
            tesMotor.jenisRoda = "Ban cacing";
            Console.WriteLine("No Plat = " + tesMotor.NoPlat);
            Console.WriteLine("Jenis roda = " + tesMotor.jenisRoda);
            Console.WriteLine("\n");

            KaryawanTetap tesKartap = new KaryawanTetap();
            tesKartap.nama = "budi";
            tesKartap.tunjangan = 7000000;
            Console.WriteLine("Nama = "+tesKartap.nama);
            Console.WriteLine("Tunjangan = " + tesKartap.tunjangan);
            tesKartap.hitungTunjangan();
            tesKartap.presensi();
            Console.WriteLine("\n");

            KaryawanKontrak tesKarkon = new KaryawanKontrak();
            tesKarkon.nama = "jamal";
            tesKarkon.agensi = "PT cinta sejati";
            Console.WriteLine("Nama = "+tesKarkon.nama);
            Console.WriteLine("Agensi = "+tesKarkon.agensi);
            tesKarkon.presensi();
            tesKarkon.cekMasaKontrak();
            Console.WriteLine("\n");

            BuahSayur tesBuahSayur = new BuahSayur();
            tesBuahSayur.namaBarang = "apel malang";
            Console.WriteLine("Nama Barang = "+tesBuahSayur.namaBarang);
            tesBuahSayur.cekKadaluarsa();
            tesBuahSayur.suhuPenyimpanan = 25;
            Console.WriteLine("Suhu penyimpanan yang dianjurkan = "+tesBuahSayur.suhuPenyimpanan+" celcius");
            tesBuahSayur.cekNutrisi();
            Console.WriteLine("\n");

            Elektronik tesElektronik = new Elektronik();
            tesElektronik.kodeBarang = "BLNDR123";
            Console.WriteLine("Kode Barang = "+tesElektronik.kodeBarang);
            tesElektronik.TampilkanHarga();
            tesElektronik.daya = 1000;
            Console.WriteLine("Produk ini membutuhkan daya = "+tesElektronik.daya+" watt");
            tesElektronik.cetakGaransi();




        }
    }
}
