// =====================================================
// TEMPLATE METHOD TASARIM DESENİ
// Amaç: Bir algoritmanın iskeletini üst sınıfta tanımlar,
//        bazı adımları alt sınıflara bırakır.
//        Alt sınıflar yapıyı bozmadan belirli adımları özelleştirir.
// Kullanım Yeri: Veri işleme pipeline'ı, oyun döngüsü,
//                belge şablonları, test çerçeveleri
// =====================================================

namespace DesignPatterns.Behavioral.TemplateMethod
{
    // ---------- Soyut Şablon Sınıfı ----------

    // Kahve hazırlama algoritmasının şablonu
    public abstract class SicakIcecekSablonu
    {
        // Template Method - algoritmanın iskeleti (sealed - değiştirilemez)
        public sealed void HazirlaVeSun()
        {
            Console.WriteLine($"\n╔══ {IcecekAdi()} Hazırlanıyor ══╗");
            SuIsit();             // Ortak adım
            TemelMalzemeEkle();   // Alt sınıf tanımlar
            KabaKoyDoldur();      // Ortak adım
            if (SutEklenmeli())   // Hook - alt sınıf override edebilir
                SutEkle();
            if (SekerEklenmeli()) // Hook
                SekerEkle();
            EkMalzemeEkle();      // Hook - varsayılan: boş
            Sun();                // Ortak adım
            Console.WriteLine("╚══════════════════════════╝");
        }

        // ---------- Soyut Adımlar (Alt sınıflar ZORUNLU implement eder) ----------
        protected abstract string IcecekAdi();
        protected abstract void TemelMalzemeEkle();

        // ---------- Ortak Adımlar (Tüm içecekler aynı) ----------
        private void SuIsit()
        {
            Console.WriteLine("  🔥 Su 95°C'ye ısıtılıyor...");
        }

        private void KabaKoyDoldur()
        {
            Console.WriteLine("  ☕ Kaba dolduruldu.");
        }

        private void SutEkle()
        {
            Console.WriteLine("  🥛 Süt eklendi.");
        }

        private void SekerEkle()
        {
            Console.WriteLine("  🍬 Şeker eklendi.");
        }

        private void Sun()
        {
            Console.WriteLine($"  🫗 {IcecekAdi()} servis edildi. Afiyet olsun!");
        }

        // ---------- Hook Metodlar (Alt sınıflar OPSİYONEL override eder) ----------

        // Varsayılan davranışı tanımlar, alt sınıflar değiştirebilir
        protected virtual bool SutEklenmeli() => false;
        protected virtual bool SekerEklenmeli() => false;
        protected virtual void EkMalzemeEkle() { } // Varsayılan: hiçbir şey yapma
    }

    // ---------- Somut Şablon Sınıfları ----------

    // Türk Kahvesi
    public class TurkKahvesi : SicakIcecekSablonu
    {
        private readonly string _yogunluk;
        private readonly bool _sekerli;

        public TurkKahvesi(string yogunluk = "Orta", bool sekerli = true)
        {
            _yogunluk = yogunluk;
            _sekerli = sekerli;
        }

        protected override string IcecekAdi() => $"Türk Kahvesi ({_yogunluk})";

        protected override void TemelMalzemeEkle()
        {
            Console.WriteLine($"  ☕ {_yogunluk} çekilmiş Türk kahvesi cezveye eklendi.");
            Console.WriteLine("  🔥 Cezve ateşe koyuldu, köpürtüldü...");
        }

        // Türk kahvesine şeker soruluyor
        protected override bool SekerEklenmeli() => _sekerli;

        // Türk kahvesine lokum ekleniyor
        protected override void EkMalzemeEkle()
        {
            Console.WriteLine("  🍬 Yanına lokum eklendi.");
        }
    }

    // Çay
    public class Cay : SicakIcecekSablonu
    {
        private readonly int _demetSuresi; // dakika
        private readonly bool _sütlü;

        public Cay(int demetSuresi = 3, bool sütlü = false)
        {
            _demetSuresi = demetSuresi;
            _sütlü = sütlü;
        }

        protected override string IcecekAdi() => "Çay";

        protected override void TemelMalzemeEkle()
        {
            Console.WriteLine("  🍃 Çay yaprakları demliğe eklendi.");
            Console.WriteLine($"  ⏱️  {_demetSuresi} dakika demleniyor...");
        }

        protected override bool SutEklenmeli() => _sütlü;

        protected override void EkMalzemeEkle()
        {
            Console.WriteLine("  🍋 Limon dilimi eklendi.");
        }
    }

    // Filtre Kahve
    public class FiltreKahve : SicakIcecekSablonu
    {
        private readonly bool _kremaEkle;

        public FiltreKahve(bool kremaEkle = false)
        {
            _kremaEkle = kremaEkle;
        }

        protected override string IcecekAdi() => "Filtre Kahve";

        protected override void TemelMalzemeEkle()
        {
            Console.WriteLine("  ☕ Öğütülmüş kahve filtre kağıdına eklendi.");
            Console.WriteLine("  💧 Sıcak su filtreden yavaşça geçirildi.");
        }

        protected override bool SutEklenmeli() => true; // Filtre kahveye her zaman süt

        protected override void EkMalzemeEkle()
        {
            if (_kremaEkle)
                Console.WriteLine("  🍦 Üstüne krema eklendi.");
        }
    }

    // Bitki Çayı
    public class BitkiCayi : SicakIcecekSablonu
    {
        private readonly string _bitki;

        public BitkiCayi(string bitki = "Nane-Limon")
        {
            _bitki = bitki;
        }

        protected override string IcecekAdi() => $"{_bitki} Çayı";

        protected override void TemelMalzemeEkle()
        {
            Console.WriteLine($"  🌿 {_bitki} demliğe eklendi.");
            Console.WriteLine("  ⏱️  5 dakika demleniyor...");
        }

        protected override bool SekerEklenmeli() => true; // Bitki çayına bal/şeker
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Template Method Deseni - Sıcak İçecek Hazırlama ===");

            // Her içecek aynı şablonu kullanır ama farklı adımları uygular
            SicakIcecekSablonu[] icecekler =
            {
                new TurkKahvesi("Sade", sekerli: false),
                new TurkKahvesi("Orta", sekerli: true),
                new Cay(demetSuresi: 4, sütlü: false),
                new FiltreKahve(kremaEkle: true),
                new BitkiCayi("Papatya")
            };

            foreach (var icecek in icecekler)
            {
                icecek.HazirlaVeSun();
            }
        }
    }
}
