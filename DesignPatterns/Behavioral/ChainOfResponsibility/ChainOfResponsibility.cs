// =====================================================
// CHAIN OF RESPONSIBILITY TASARIM DESENİ
// Amaç: İsteği birden fazla nesneye iletme fırsatı verir.
//        Alıcı nesneler zincir oluşturur; uygun olan işler.
// Kullanım Yeri: Onay mekanizmaları (harcama limiti),
//                middleware pipeline, destek seviyesi (1.seviye/2.seviye),
//                log seviyeleri (DEBUG/INFO/ERROR)
// =====================================================

namespace DesignPatterns.Behavioral.ChainOfResponsibility
{
    // ---------- Handler Arayüzü ----------

    public abstract class OnayYoneticisi
    {
        // Zincirdeki bir sonraki halka
        protected OnayYoneticisi? _sonrakiYonetici;

        // Zincirleme bağlantı (Fluent API)
        public OnayYoneticisi SonrakiYoneticiyiAyarla(OnayYoneticisi sonraki)
        {
            _sonrakiYonetici = sonraki;
            return sonraki; // Zincirleme için kendini döndür
        }

        // Template Method - her handler kendi limitini kontrol eder
        public abstract void OnayTalebiIsle(HarcamaTalebi talep);

        // Sonraki halkaya ilet
        protected void SonrakineIlet(HarcamaTalebi talep)
        {
            if (_sonrakiYonetici != null)
            {
                _sonrakiYonetici.OnayTalebiIsle(talep);
            }
            else
            {
                Console.WriteLine($"  ❌ [{talep.Aciklama}] {talep.Tutar:N2} ₺ " +
                                  $"talebi reddedildi! Yetkili onayı bulunamadı.");
            }
        }
    }

    // ---------- Talep Nesnesi ----------

    public class HarcamaTalebi
    {
        public string TalepSahibi { get; }
        public string Aciklama { get; }
        public decimal Tutar { get; }
        public string Departman { get; }

        public HarcamaTalebi(string talepSahibi, string aciklama, decimal tutar, string departman)
        {
            TalepSahibi = talepSahibi;
            Aciklama = aciklama;
            Tutar = tutar;
            Departman = departman;
        }
    }

    // ---------- Somut Handler'lar ----------

    // Takım Lideri: 5.000 ₺'ye kadar onaylayabilir
    public class TakimLideri : OnayYoneticisi
    {
        private readonly string _ad;
        private const decimal LIMIT = 5_000m;

        public TakimLideri(string ad) { _ad = ad; }

        public override void OnayTalebiIsle(HarcamaTalebi talep)
        {
            if (talep.Tutar <= LIMIT)
            {
                Console.WriteLine($"  ✅ [Takım Lideri - {_ad}] Onayladı: " +
                                  $"'{talep.Aciklama}' {talep.Tutar:N2} ₺ (Limit: {LIMIT:N0} ₺)");
            }
            else
            {
                Console.WriteLine($"  ⏫ [Takım Lideri - {_ad}] Yetersiz yetki ({talep.Tutar:N2} ₺ > {LIMIT:N0} ₺). " +
                                  $"Yöneticiye iletiliyor...");
                SonrakineIlet(talep);
            }
        }
    }

    // Departman Müdürü: 25.000 ₺'ye kadar onaylayabilir
    public class DepartmanMuduru : OnayYoneticisi
    {
        private readonly string _ad;
        private const decimal LIMIT = 25_000m;

        public DepartmanMuduru(string ad) { _ad = ad; }

        public override void OnayTalebiIsle(HarcamaTalebi talep)
        {
            if (talep.Tutar <= LIMIT)
            {
                Console.WriteLine($"  ✅ [Departman Müdürü - {_ad}] Onayladı: " +
                                  $"'{talep.Aciklama}' {talep.Tutar:N2} ₺ (Limit: {LIMIT:N0} ₺)");
            }
            else
            {
                Console.WriteLine($"  ⏫ [Departman Müdürü - {_ad}] Yetersiz yetki. " +
                                  $"Genel Müdür'e iletiliyor...");
                SonrakineIlet(talep);
            }
        }
    }

    // Genel Müdür: 100.000 ₺'ye kadar onaylayabilir
    public class GenelMudur : OnayYoneticisi
    {
        private readonly string _ad;
        private const decimal LIMIT = 100_000m;

        public GenelMudur(string ad) { _ad = ad; }

        public override void OnayTalebiIsle(HarcamaTalebi talep)
        {
            if (talep.Tutar <= LIMIT)
            {
                Console.WriteLine($"  ✅ [Genel Müdür - {_ad}] Onayladı: " +
                                  $"'{talep.Aciklama}' {talep.Tutar:N2} ₺");
            }
            else
            {
                Console.WriteLine($"  ⏫ [Genel Müdür - {_ad}] Yönetim Kurulu onayı gerekiyor...");
                SonrakineIlet(talep);
            }
        }
    }

    // Yönetim Kurulu: Sınırsız onay yetkisi
    public class YonetimKurulu : OnayYoneticisi
    {
        public override void OnayTalebiIsle(HarcamaTalebi talep)
        {
            Console.WriteLine($"  ✅ [Yönetim Kurulu] Onayladı: '{talep.Aciklama}' " +
                              $"{talep.Tutar:N2} ₺ (Özel oturum gerektirdi)");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Chain of Responsibility - Harcama Onay Sistemi ===\n");

            // Onay zincirini kur
            var takimLideri   = new TakimLideri("Ahmet Yılmaz");
            var departmanMudu = new DepartmanMuduru("Fatma Kaya");
            var genelMudur    = new GenelMudur("Mehmet Demir");
            var ykurulu       = new YonetimKurulu();

            // Zincir bağlantısı (Fluent)
            takimLideri
                .SonrakiYoneticiyiAyarla(departmanMudu)
                .SonrakiYoneticiyiAyarla(genelMudur)
                .SonrakiYoneticiyiAyarla(ykurulu);

            // Test talepleri - zincirin başından girer
            var talepler = new[]
            {
                new HarcamaTalebi("Ali Veli",    "Ofis malzemeleri",     2_500m,   "IT"),
                new HarcamaTalebi("Zeynep Ar",   "Yazılım lisansı",     18_000m,   "IT"),
                new HarcamaTalebi("Can Yücel",   "Sunucu alımı",        75_000m,   "IT"),
                new HarcamaTalebi("Selin Kara",  "Yeni ofis mobilyası", 250_000m,  "İK"),
                new HarcamaTalebi("Mert Doğan",  "Kalem seti",              150m,  "Satış"),
            };

            foreach (var talep in talepler)
            {
                Console.WriteLine($"\nTalep: '{talep.Aciklama}' → {talep.Tutar:N2} ₺" +
                                  $" ({talep.TalepSahibi} / {talep.Departman})");
                // Her talep zincirin başından başlar
                takimLideri.OnayTalebiIsle(talep);
            }
        }
    }
}
