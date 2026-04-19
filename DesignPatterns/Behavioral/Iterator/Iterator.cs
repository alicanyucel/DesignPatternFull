// =====================================================
// ITERATOR TASARIM DESENİ
// Amaç: Bir koleksiyonun iç yapısını açığa çıkarmadan
//        elemanlarına sırayla erişim sağlar.
// Kullanım Yeri: Özel koleksiyon sınıfları, ağaç/graf gezinme,
//                sayfalama (pagination), dosya satır okuma
// =====================================================

namespace DesignPatterns.Behavioral.Iterator
{
    // ---------- Iterator Arayüzü ----------

    public interface IIterator<T>
    {
        bool DevamVarMi();    // Sonraki eleman var mı?
        T Sonraki();          // Sonraki elemanı getir
        void Sifirla();       // Başa dön
        T Mevcut { get; }     // Mevcut eleman
    }

    // ---------- Aggregate (Koleksiyon) Arayüzü ----------

    public interface IKoleksiyon<T>
    {
        IIterator<T> IteratorOlustur();           // İleri iterator
        IIterator<T> TersIteratorOlustur();        // Geri iterator
    }

    // ---------- Kitap Sınıfı ----------

    public class Kitap
    {
        public string Baslik { get; }
        public string Yazar { get; }
        public int YayinYili { get; }
        public string Tur { get; }

        public Kitap(string baslik, string yazar, int yil, string tur)
        {
            Baslik = baslik;
            Yazar = yazar;
            YayinYili = yil;
            Tur = tur;
        }

        public override string ToString() =>
            $"'{Baslik}' - {Yazar} ({YayinYili}) [{Tur}]";
    }

    // ---------- Somut Koleksiyon ----------

    public class KitapRafi : IKoleksiyon<Kitap>
    {
        private readonly List<Kitap> _kitaplar = new();

        public void KitapEkle(Kitap kitap)
        {
            _kitaplar.Add(kitap);
        }

        public int KitapSayisi => _kitaplar.Count;

        // İleri yönlü iterator
        public IIterator<Kitap> IteratorOlustur()
        {
            return new KitapIterator(_kitaplar);
        }

        // Ters yönlü iterator
        public IIterator<Kitap> TersIteratorOlustur()
        {
            return new TersKitapIterator(_kitaplar);
        }

        // Filtrelenmiş iterator (Tur'a göre)
        public IIterator<Kitap> TurIteratoruOlustur(string tur)
        {
            return new TurKitapIterator(_kitaplar, tur);
        }
    }

    // ---------- Somut Iterator'lar ----------

    // İleri yönlü iterator
    public class KitapIterator : IIterator<Kitap>
    {
        private readonly List<Kitap> _kitaplar;
        private int _pozisyon = 0;

        public KitapIterator(List<Kitap> kitaplar)
        {
            _kitaplar = kitaplar;
        }

        public Kitap Mevcut => _kitaplar[_pozisyon];

        public bool DevamVarMi() => _pozisyon < _kitaplar.Count;

        public Kitap Sonraki()
        {
            Kitap kitap = _kitaplar[_pozisyon];
            _pozisyon++;
            return kitap;
        }

        public void Sifirla() => _pozisyon = 0;
    }

    // Ters yönlü iterator (sondan başa)
    public class TersKitapIterator : IIterator<Kitap>
    {
        private readonly List<Kitap> _kitaplar;
        private int _pozisyon;

        public TersKitapIterator(List<Kitap> kitaplar)
        {
            _kitaplar = kitaplar;
            _pozisyon = kitaplar.Count - 1;
        }

        public Kitap Mevcut => _kitaplar[_pozisyon];
        public bool DevamVarMi() => _pozisyon >= 0;

        public Kitap Sonraki()
        {
            Kitap kitap = _kitaplar[_pozisyon];
            _pozisyon--;
            return kitap;
        }

        public void Sifirla() => _pozisyon = _kitaplar.Count - 1;
    }

    // Türe göre filtreleyen iterator
    public class TurKitapIterator : IIterator<Kitap>
    {
        private readonly List<Kitap> _filtreliKitaplar;
        private int _pozisyon = 0;

        public TurKitapIterator(List<Kitap> kitaplar, string tur)
        {
            // Sadece ilgili türdeki kitapları filtrele
            _filtreliKitaplar = kitaplar.Where(k =>
                k.Tur.Equals(tur, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public Kitap Mevcut => _filtreliKitaplar[_pozisyon];
        public bool DevamVarMi() => _pozisyon < _filtreliKitaplar.Count;

        public Kitap Sonraki()
        {
            var kitap = _filtreliKitaplar[_pozisyon++];
            return kitap;
        }

        public void Sifirla() => _pozisyon = 0;
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Iterator Deseni - Kitap Rafı ===\n");

            var raf = new KitapRafi();
            raf.KitapEkle(new Kitap("Tutunamayanlar", "Oğuz Atay", 1972, "Roman"));
            raf.KitapEkle(new Kitap("İnce Memed", "Yaşar Kemal", 1955, "Roman"));
            raf.KitapEkle(new Kitap("Tasarım Desenleri", "Gang of Four", 1994, "Teknik"));
            raf.KitapEkle(new Kitap("Clean Code", "Robert C. Martin", 2008, "Teknik"));
            raf.KitapEkle(new Kitap("Kürk Mantolu Madonna", "Sabahattin Ali", 1943, "Roman"));
            raf.KitapEkle(new Kitap("C# in Depth", "Jon Skeet", 2019, "Teknik"));

            // 1. İleri iterator
            Console.WriteLine("--- İleri Sıralama (Tüm Kitaplar) ---");
            var iterator = raf.IteratorOlustur();
            int no = 1;
            while (iterator.DevamVarMi())
            {
                Console.WriteLine($"  {no++}. {iterator.Sonraki()}");
            }

            // 2. Ters iterator
            Console.WriteLine("\n--- Ters Sıralama ---");
            var tersIterator = raf.TersIteratorOlustur();
            while (tersIterator.DevamVarMi())
            {
                Console.WriteLine($"  • {tersIterator.Sonraki()}");
            }

            // 3. Tür filtreli iterator
            Console.WriteLine("\n--- Sadece Teknik Kitaplar ---");
            var teknikIterator = raf.TurIteratoruOlustur("Teknik");
            while (teknikIterator.DevamVarMi())
            {
                Console.WriteLine($"  📘 {teknikIterator.Sonraki()}");
            }

            Console.WriteLine("\n--- Sadece Romanlar ---");
            var romanIterator = raf.TurIteratoruOlustur("Roman");
            while (romanIterator.DevamVarMi())
            {
                Console.WriteLine($"  📖 {romanIterator.Sonraki()}");
            }
        }
    }
}
