//1. Encapsulation Buatlah kelas PesananKopi yang memiliki atribut yang harus bersifat private:
//○ namaPelanggan
//○ nomorAntrian
//○ menuKopi
//Sediakan getter dan setter agar data dapat diakses dengan aman. Tambahkan metode tampilInfo() untuk menampilkan informasi pelanggan.

//2. Inheritance Buatlah dua kelas turunan dari PesananKopi, yaitu:
//○ PesananDineIn yaitu pesanan untuk minum di tempat.
//○ PesananTakeAway yaitu pesanan untuk dibawa pulang.
//Masing-masing kelas memiliki atribut tambahan:
//○ PesananDineIn: hargaPerCup
//○ PesananTakeAway: hargaPerCup, biayaKemasan
//Gunakan konsep pewarisan untuk mengambil atribut dasar dari PesananKopi.
}

//3. Polymorphism Tambahkan metode hitungTotalBayar() yang didefinisikan di kelas induk PesananKopi (sebagai metode abstrak). Override metode tersebut pada kelas turunan dengan rumus berbeda:
//○ PesananDineIn: total = jumlahCup × hargaPerCup
//○ PesananTakeAway: total = (jumlahCup × hargaPerCup) + biayaKemasan 

//4.Abstraction Jadikan kelas PesananKopi sebagai kelas abstrak agar tidak bisa diinstansiasi langsung. Kelas ini harus memiliki:
//○ Metode abstrak hitungTotalBayar()
//○ Metode umum tampilInfo()

//5.Tambahan(optional) Buat kelas RiwayatTransaksi yang 
//    menyimpan: jenisPesanan(Dine In / Take Away), 
//    jumlahCup, dan tanggalBeli. 
//    Hubungkan kelas ini dengan PesananKopi menggunakan composition. 
//    Tambahkan metode tambahTransaksi() dan cetakRiwayat().

namespace OOPCoffe
{
    abstract class PesananKopi
    {
        private string PesananKopi.namaPelanggan {  get; set; }
        private string PesananKopi.nomorAntrian { get; set; }
        private string PesananKopi.menuKopi { get; set; }

    }

    class PesanKopi
    {
        class PesananKopi : PesananDineIn
        {
            public void PesananKopi() : base;
           
        }

        class PesananKopi : PesananTakeAway
        {
            public void PesananKopi() : base; 
        }
    }
}