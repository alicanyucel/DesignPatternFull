// =====================================================
// VISITOR TASARIM DESENİ
// Amaç: Bir nesne yapısı üzerinde, sınıfları değiştirmeden
//        yeni işlemler tanımlamayı sağlar.
// Kullanım Yeri: AST (söz dizimi ağacı) işleme, vergi hesaplama,
//                rapor oluşturma, nesne ağacında export işlemleri
// =====================================================

namespace DesignPatterns.Behavioral.Visitor
{
    // ---------- Visitor Arayüzü ----------

    // Her varlık tipi için ayrı visit metodu
    public interface IVergiZiyaretcisi
    {
        void Ziyaret(MaasliCalisan calisan);
        void Ziyaret(SerbastCalisanAraclari calisan);
        void Ziyaret(Sirket sirket);
    }

    // ---------- Element Arayüzü ----------

    // Ziyaret edilebilir nesnelerin sözleşmesi
    public interface IVarlik
    {
        void KabulEt(IVergiZiyaretcisi ziyaretci); // Accept metodu
        string Ad { get; }
    }

    // ---------- Somut Elementler ----------

    // Maaşlı çalışan
    public class MaasliCalisan : IVarlik
    {
        public string Ad { get; }
        public decimal YillikMaas { get; }
        public int CocukSayisi { get; }
        public bool EvliyeMi { get; }

        public MaasliCalisan(string ad, decimal yillikMaas, int cocukSayisi, bool evliyeMi)
        {
            Ad = ad;
            YillikMaas = yillikMaas;
            CocukSayisi = cocukSayisi;
            EvliyeMi = evliyeMi;
        }

        // Visitor'a kendini tanıtır - Double Dispatch
        public void KabulEt(IVergiZiyaretcisi ziyaretci)
        {
            ziyaretci.Ziyaret(this);
        }
    }

    // Serbest çalışan (freelancer)
    public class SerbastCalisanAraclari : IVarlik
    {
        public string Ad { get; }
        public decimal YillikCiro { get; }
        public decimal Giderler { get; }
        public string FaaliyetAlani { get; }

        public SerbastCalisanAraclari(string ad, decimal ciro, decimal giderler, string alan)
        {
            Ad = ad;
            YillikCiro = ciro;
            Giderler = giderler;
            FaaliyetAlani = alan;
        }

        public void KabulEt(IVergiZiyaretcisi ziyaretci)
        {
            ziyaretci.Ziyaret(this);
        }
    }

    // Şirket
    public class Sirket : IVarlik
    {
        public string Ad { get; }
        public decimal YillikKar { get; }
        public int CalısanSayisi { get; }
        public bool KOBImi { get; }

        public Sirket(string ad, decimal kar, int calisanSayisi, bool kobiMi)
        {
            Ad = ad;
            YillikKar = kar;
            CalısanSayisi = calisanSayisi;
            KOBImi = kobiMi;
        }

        public void KabulEt(IVergiZiyaretcisi ziyaretci)
        {
            ziyaretci.Ziyaret(this);
        }
    }

    // ---------- Somut Visitor'lar ----------

    // Vergi hesaplama ziyaretçisi
    public class VergiHesaplamaZiyaretcisi : IVergiZiyaretcisi
    {
        public decimal ToplamVergi { get; private set; } = 0;

        public void Ziyaret(MaasliCalisan calisan)
        {
            // Gelir vergisi dilimlerine göre hesaplama
            decimal vergi = 0;
            decimal maas = calisan.YillikMaas;

            // Basitleştirilmiş vergi dilimi
            if (maas <= 110_000) vergi = maas * 0.15m;
            else if (maas <= 230_000) vergi = 16_500 + (maas - 110_000) * 0.20m;
            else if (maas <= 580_000) vergi = 40_500 + (maas - 230_000) * 0.27m;
            else vergi = 135_000 + (maas - 580_000) * 0.35m;

            // Aile indirimleri
            if (calisan.EvliyeMi) vergi -= 3_000;
            vergi -= calisan.CocukSayisi * 1_500;
            vergi = Math.Max(0, vergi);

            ToplamVergi += vergi;
            Console.WriteLine($"  👤 [Maaşlı] {calisan.Ad,-20} | " +
                              $"Maaş: {calisan.YillikMaas,10:N0} ₺ | " +
                              $"Vergi: {vergi,10:N0} ₺ " +
                              $"({vergi / calisan.YillikMaas * 100:N1}%)");
        }

        public void Ziyaret(SerbastCalisanAraclari calisan)
        {
            // Net gelir üzerinden vergi
            decimal netGelir = calisan.YillikCiro - calisan.Giderler;
            decimal vergi = netGelir * 0.22m; // KDV dahil basit hesap

            ToplamVergi += vergi;
            Console.WriteLine($"  🖥️  [Serbest]  {calisan.Ad,-20} | " +
                              $"Net: {netGelir,10:N0} ₺ | " +
                              $"Vergi: {vergi,10:N0} ₺ ({calisan.FaaliyetAlani})");
        }

        public void Ziyaret(Sirket sirket)
        {
            // Kurumlar vergisi: KOBİ %20, Büyük %25
            decimal oran = sirket.KOBImi ? 0.20m : 0.25m;
            decimal vergi = sirket.YillikKar * oran;

            ToplamVergi += vergi;
            Console.WriteLine($"  🏢 [Şirket]   {sirket.Ad,-20} | " +
                              $"Kâr: {sirket.YillikKar,10:N0} ₺ | " +
                              $"Vergi: {vergi,10:N0} ₺ " +
                              $"(%{oran * 100:N0} - {(sirket.KOBImi ? "KOBİ" : "Büyük")})");
        }
    }

    // Özet rapor oluşturan ziyaretçi
    public class RaporZiyaretcisi : IVergiZiyaretcisi
    {
        private int _maasliSayisi = 0;
        private int _serbestSayisi = 0;
        private int _sirketSayisi = 0;

        public void Ziyaret(MaasliCalisan calisan)
        {
            _maasliSayisi++;
            Console.WriteLine($"  📝 Maaşlı çalışan kaydedildi: {calisan.Ad}");
        }

        public void Ziyaret(SerbastCalisanAraclari calisan)
        {
            _serbestSayisi++;
            Console.WriteLine($"  📝 Serbest çalışan kaydedildi: {calisan.Ad} ({calisan.FaaliyetAlani})");
        }

        public void Ziyaret(Sirket sirket)
        {
            _sirketSayisi++;
            Console.WriteLine($"  📝 Şirket kaydedildi: {sirket.Ad} ({sirket.CalısanSayisi} çalışan)");
        }

        public void RaporGoster()
        {
            Console.WriteLine($"\n  ╔═══════════════════════════╗");
            Console.WriteLine($"  ║     KAYIT RAPORU          ║");
            Console.WriteLine($"  ╠═══════════════════════════╣");
            Console.WriteLine($"  ║ Maaşlı Çalışan : {_maasliSayisi,6}    ║");
            Console.WriteLine($"  ║ Serbest Çalışan: {_serbestSayisi,6}    ║");
            Console.WriteLine($"  ║ Şirket         : {_sirketSayisi,6}    ║");
            Console.WriteLine($"  ╚═══════════════════════════╝");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Visitor Deseni - Vergi Hesaplama Sistemi ===\n");

            // Varlık listesi (farklı tipler, aynı arayüzde)
            var varliklar = new List<IVarlik>
            {
                new MaasliCalisan("Ahmet Yılmaz", 180_000, cocukSayisi: 2, evliyeMi: true),
                new MaasliCalisan("Fatma Kaya", 650_000, cocukSayisi: 0, evliyeMi: false),
                new SerbastCalisanAraclari("Mehmet Doğan", 350_000, 120_000, "Yazılım"),
                new SerbastCalisanAraclari("Zeynep Arslan", 200_000, 50_000, "Grafik Tasarım"),
                new Sirket("TechStart A.Ş.", 1_500_000, 12, kobiMi: true),
                new Sirket("MegaCorp Ltd.", 85_000_000, 450, kobiMi: false)
            };

            // Visitor 1: Vergi hesapla
            Console.WriteLine("--- Vergi Hesaplama ---");
            var vergiZiyaretcisi = new VergiHesaplamaZiyaretcisi();

            foreach (var varlik in varliklar)
            {
                varlik.KabulEt(vergiZiyaretcisi); // Her varlık ziyaretçiyi kabul eder
            }

            Console.WriteLine($"\n  💰 Toplam Tahsil Edilecek Vergi: {vergiZiyaretcisi.ToplamVergi:N0} ₺");

            // Visitor 2: Rapor oluştur (aynı nesneler, farklı visitor)
            Console.WriteLine("\n--- Kayıt Raporu ---");
            var raporZiyaretcisi = new RaporZiyaretcisi();
            foreach (var varlik in varliklar)
            {
                varlik.KabulEt(raporZiyaretcisi);
            }
            raporZiyaretcisi.RaporGoster();
        }
    }
}
