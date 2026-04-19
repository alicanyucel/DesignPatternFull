// =====================================================
// FLYWEIGHT TASARIM DESENİ
// Amaç: Çok sayıda benzer nesneyi, ortak durumu paylaştırarak
//        bellek kullanımını minimize eder.
// Kullanım Yeri: Oyunlarda binlerce ağaç/asker nesnesi,
//                metin editöründe karakter nesneleri, harita pin'leri
// =====================================================

namespace DesignPatterns.Structural.Flyweight
{
    // ---------- Flyweight - İçsel Durum (Intrinsic State) ----------
    // Bu veriler tüm benzer nesneler arasında PAYLAŞILIR

    public class AracTipi
    {
        // İçsel durum: Değişmeyen, paylaşılan veriler
        public string Marka { get; }
        public string Model { get; }
        public string Renk { get; }
        public string YakitTipi { get; }
        public int MotorHacmi { get; }

        public AracTipi(string marka, string model, string renk,
                        string yakitTipi, int motorHacmi)
        {
            Marka = marka;
            Model = model;
            Renk = renk;
            YakitTipi = yakitTipi;
            MotorHacmi = motorHacmi;

            Console.WriteLine($"[Flyweight] Yeni araç tipi oluşturuldu: {marka} {model} ({renk})");
        }

        // Dışsal durum (extrinsic) parametre olarak alınır
        public void Goster(string plaka, string konum, string durum)
        {
            Console.WriteLine($"  🚗 {Marka} {Model} | {Renk} | {YakitTipi} {MotorHacmi}cc" +
                              $" | Plaka: {plaka} | Konum: {konum} | Durum: {durum}");
        }
    }

    // ---------- Flyweight Factory ----------

    // Flyweight nesnelerini önbellekte saklar ve yönetir
    public class AracTipiFabrika
    {
        // Paylaşılan flyweight nesnelerinin havuzu
        private readonly Dictionary<string, AracTipi> _havuz = new();

        // Aynı tip varsa mevcut nesneyi döndür, yoksa yeni oluştur
        public AracTipi TipGetir(string marka, string model, string renk,
                                  string yakitTipi, int motorHacmi)
        {
            // Benzersiz anahtar: marka+model+renk+yakıt kombinasyonu
            string anahtar = $"{marka}_{model}_{renk}_{yakitTipi}_{motorHacmi}";

            if (!_havuz.ContainsKey(anahtar))
            {
                // İlk kez - yeni flyweight oluştur ve havuza ekle
                _havuz[anahtar] = new AracTipi(marka, model, renk, yakitTipi, motorHacmi);
            }
            else
            {
                Console.WriteLine($"[Fabrika] Mevcut flyweight döndürülüyor: {marka} {model}");
            }

            return _havuz[anahtar];
        }

        public int HavuzBoyutu => _havuz.Count;
        public void IstatistikGoster()
        {
            Console.WriteLine($"\n[Fabrika] Toplam benzersiz araç tipi (paylaşılan): {_havuz.Count}");
        }
    }

    // ---------- Context - Dışsal Durum (Extrinsic State) ----------
    // Bu veriler her nesneye özgüdür ve paylaşılmaz

    public class Arac
    {
        // Dışsal durum: Her araca özgü benzersiz veriler
        public string Plaka { get; }
        public string Konum { get; private set; }
        public string Durum { get; private set; }

        // İçsel durum Flyweight nesnesiyle paylaşılır
        private readonly AracTipi _tip;

        public Arac(string plaka, string konum, AracTipi tip)
        {
            Plaka = plaka;
            Konum = konum;
            Durum = "Müsait";
            _tip = tip;
        }

        public void KonumGuncelle(string yeniKonum) => Konum = yeniKonum;
        public void DurumGuncelle(string yeniDurum) => Durum = yeniDurum;

        public void Goster() => _tip.Goster(Plaka, Konum, Durum);
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Flyweight Deseni - Araç Kiralama Filosu ===\n");

            var fabrika = new AracTipiFabrika();

            Console.WriteLine("--- Araç Tipleri Oluşturuluyor ---");
            var araclar = new List<Arac>();

            // 100 araç oluştur - ama sadece birkaç benzersiz TIP paylaşılır
            for (int i = 1; i <= 10; i++)
            {
                // BMW 3 Serisi - her oluşturmada aynı flyweight döner!
                var tip1 = fabrika.TipGetir("BMW", "3 Serisi", "Siyah", "Benzin", 1600);
                araclar.Add(new Arac($"34 ABC {i:D3}", $"Kadıköy-{i}", tip1));
            }

            for (int i = 1; i <= 5; i++)
            {
                // Toyota Corolla - aynı tip paylaşılır
                var tip2 = fabrika.TipGetir("Toyota", "Corolla", "Beyaz", "Hibrit", 1800);
                araclar.Add(new Arac($"06 XYZ {i:D3}", $"Çankaya-{i}", tip2));
            }

            for (int i = 1; i <= 5; i++)
            {
                // Toyota Corolla Kırmızı - farklı renk → yeni flyweight
                var tip3 = fabrika.TipGetir("Toyota", "Corolla", "Kırmızı", "Hibrit", 1800);
                araclar.Add(new Arac($"35 KRM {i:D3}", $"Karşıyaka-{i}", tip3));
            }

            Console.WriteLine("\n--- Araç Listesi (Dışsal Durum) ---");
            foreach (var arac in araclar.Take(5))
                arac.Goster();

            fabrika.IstatistikGoster();
            Console.WriteLine($"Toplam araç sayısı: {araclar.Count}");

            // Bellek tasarrufu hesaplama
            Console.WriteLine($"\n[Tasarruf] {araclar.Count} araç için yalnızca {fabrika.HavuzBoyutu} " +
                              $"tip nesnesi oluşturuldu.");
            Console.WriteLine($"[Tasarruf] {araclar.Count - fabrika.HavuzBoyutu} nesne oluşturma maliyeti tasarruf edildi!");
        }
    }
}
