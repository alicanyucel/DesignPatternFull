// =====================================================
// MEMENTO TASARIM DESENİ
// Amaç: Bir nesnenin iç durumunu dışarıya sızdırmadan yakalar
//        ve ileride bu duruma geri dönülmesini sağlar.
// Kullanım Yeri: Geri alma (Undo), oyun kayıt sistemi,
//                işlem geçmişi, veritabanı transaction
// =====================================================

namespace DesignPatterns.Behavioral.Memento
{
    // ---------- Memento Sınıfı (Anlık Görüntü) ----------

    // Originator'ın durumunu saklar - dışarıya kapalı
    public class OyunKaydi
    {
        // Durum bilgileri - dışarıdan değiştirilemez
        public int Bolum { get; }
        public int CanSayisi { get; }
        public int Puan { get; }
        public string KoordinatX { get; }
        public string KoordinatY { get; }
        public List<string> Envanter { get; }
        public DateTime KayitZamani { get; }

        // Yalnızca Originator (OyunKarakteri) erişebilir - iç sınıf olarak da yapılabilir
        internal OyunKaydi(int bolum, int can, int puan, string x, string y, List<string> envanter)
        {
            Bolum = bolum;
            CanSayisi = can;
            Puan = puan;
            KoordinatX = x;
            KoordinatY = y;
            Envanter = new List<string>(envanter); // Derin kopya
            KayitZamani = DateTime.Now;
        }

        public override string ToString() =>
            $"Bölüm:{Bolum} | Can:{CanSayisi} | Puan:{Puan} | " +
            $"Pos:({KoordinatX},{KoordinatY}) | {KayitZamani:HH:mm:ss}";
    }

    // ---------- Originator (Durum Sahibi) ----------

    // Durumu değişen asıl nesne
    public class OyunKarakteri
    {
        public string Ad { get; }
        public int Bolum { get; private set; }
        public int Can { get; private set; }
        public int Puan { get; private set; }
        public string PozisyonX { get; private set; }
        public string PozisyonY { get; private set; }
        private List<string> _envanter;

        public OyunKarakteri(string ad)
        {
            Ad = ad;
            Bolum = 1;
            Can = 100;
            Puan = 0;
            PozisyonX = "0";
            PozisyonY = "0";
            _envanter = new List<string> { "Başlangıç Kılıcı" };
        }

        // Mevcut durumu kaydet (Memento oluştur)
        public OyunKaydi DurumuKaydet()
        {
            Console.WriteLine($"  💾 Oyun kaydedildi: Bölüm {Bolum}, Puan {Puan}");
            return new OyunKaydi(Bolum, Can, Puan, PozisyonX, PozisyonY, _envanter);
        }

        // Kaydedilen duruma geri dön
        public void DurumuYukle(OyunKaydi kayit)
        {
            Bolum = kayit.Bolum;
            Can = kayit.CanSayisi;
            Puan = kayit.Puan;
            PozisyonX = kayit.KoordinatX;
            PozisyonY = kayit.KoordinatY;
            _envanter = new List<string>(kayit.Envanter);
            Console.WriteLine($"  📂 Kayıt yüklendi: {kayit}");
        }

        // Oyun olayları
        public void BolumuTamamla()
        {
            Bolum++;
            Puan += 1000;
            Can = 100; // Bölüm başında can yenilenir
            Console.WriteLine($"  🎉 Bölüm {Bolum - 1} tamamlandı! → Bölüm {Bolum}");
        }

        public void DusmanYen(string dusman, int puan)
        {
            Puan += puan;
            Console.WriteLine($"  ⚔️  '{dusman}' yenildi! +{puan} puan");
        }

        public void HasarAl(int miktar)
        {
            Can = Math.Max(0, Can - miktar);
            Console.WriteLine($"  💔 {miktar} hasar alındı! Can: {Can}");
        }

        public void EsyaTopla(string esya)
        {
            _envanter.Add(esya);
            Console.WriteLine($"  🎒 '{esya}' envantera eklendi.");
        }

        public void DurumGoster()
        {
            Console.WriteLine($"\n  ╔═══════════════════════════════════╗");
            Console.WriteLine($"  ║  Karakter: {Ad,-24} ║");
            Console.WriteLine($"  ╠═══════════════════════════════════╣");
            Console.WriteLine($"  ║  Bölüm  : {Bolum,-24} ║");
            Console.WriteLine($"  ║  Can    : {Can,-24} ║");
            Console.WriteLine($"  ║  Puan   : {Puan,-24} ║");
            Console.WriteLine($"  ║  Pozisyon: ({PozisyonX},{PozisyonY})           ║");
            Console.WriteLine($"  ║  Envanter: {string.Join(", ", _envanter)[..Math.Min(22, string.Join(", ", _envanter).Length)],-24} ║");
            Console.WriteLine($"  ╚═══════════════════════════════════╝");
        }
    }

    // ---------- Caretaker (Kayıt Yöneticisi) ----------

    // Memento nesnelerini yönetir - içini bilmez
    public class KayitYoneticisi
    {
        private readonly Stack<OyunKaydi> _kayitlar = new();
        private readonly string _karakterAdi;

        public KayitYoneticisi(string karakterAdi)
        {
            _karakterAdi = karakterAdi;
        }

        // Yeni kayıt ekle
        public void KayitYap(OyunKaydi kayit)
        {
            _kayitlar.Push(kayit);
        }

        // Son kaydı geri yükle
        public OyunKaydi? SonKaydiYukle()
        {
            if (_kayitlar.Count == 0)
            {
                Console.WriteLine("  ⚠️  Geri dönülecek kayıt bulunamadı!");
                return null;
            }
            return _kayitlar.Pop();
        }

        public void KayitListesiniGoster()
        {
            Console.WriteLine($"\n  📋 {_karakterAdi} kayıt listesi ({_kayitlar.Count} adet):");
            int i = _kayitlar.Count;
            foreach (var kayit in _kayitlar)
            {
                Console.WriteLine($"    [{i--}] {kayit}");
            }
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Memento Deseni - Oyun Kayıt Sistemi ===\n");

            var karakter = new OyunKarakteri("Kahraman Ali");
            var kayitYoneticisi = new KayitYoneticisi(karakter.Ad);

            Console.WriteLine("--- Oyun Başlıyor ---");
            karakter.DurumGoster();

            // Kayıt noktası 1
            kayitYoneticisi.KayitYap(karakter.DurumuKaydet());

            // Oyun ilerliyor
            Console.WriteLine("\n--- Bölüm 1'de oynuyor ---");
            karakter.DusmanYen("Goblin", 200);
            karakter.EsyaTopla("Sihirli Kalkan");
            karakter.HasarAl(30);
            karakter.BolumuTamamla();

            // Kayıt noktası 2
            kayitYoneticisi.KayitYap(karakter.DurumuKaydet());

            // Tehlikeli bölüm
            Console.WriteLine("\n--- Bölüm 2'de boss savaşı ---");
            karakter.DusmanYen("Ejderha", 2000);
            karakter.HasarAl(80);
            karakter.HasarAl(50); // Can çok düştü!
            karakter.DurumGoster();

            // Geri al!
            Console.WriteLine("\n--- Çok hasar aldım, son kayda geri dönüyorum! ---");
            var sonKayit = kayitYoneticisi.SonKaydiYukle();
            if (sonKayit != null)
                karakter.DurumuYukle(sonKayit);

            karakter.DurumGoster();
            kayitYoneticisi.KayitListesiniGoster();
        }
    }
}
