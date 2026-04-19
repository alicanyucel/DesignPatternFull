// =====================================================
// BUILDER TASARIM DESENİ
// Amaç: Karmaşık nesneleri adım adım oluşturmayı sağlar.
//        Aynı inşa süreci farklı temsiller üretebilir.
// Kullanım Yeri: Karmaşık form nesneleri, SQL sorgu oluşturucu,
//                pizza/hamburger siparişi gibi özelleştirilebilir ürünler
// =====================================================

namespace DesignPatterns.Creational.Builder
{
    // ---------- Ürün Sınıfı ----------

    // İnşa edilecek karmaşık nesne: Bilgisayar
    public class Bilgisayar
    {
        public string Marka { get; set; } = "";
        public string Islemci { get; set; } = "";
        public int RAM { get; set; }
        public int Depolama { get; set; }
        public string EkranKarti { get; set; } = "";
        public bool WiFiVar { get; set; }
        public bool BluetootVar { get; set; }
        public string IsletimSistemi { get; set; } = "";

        // Tüm özellikleri listele
        public void BilgiGoster()
        {
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║       BİLGİSAYAR ÖZELLİKLERİ    ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine($"║ Marka          : {Marka,-16} ║");
            Console.WriteLine($"║ İşlemci        : {Islemci,-16} ║");
            Console.WriteLine($"║ RAM            : {RAM + " GB",-16} ║");
            Console.WriteLine($"║ Depolama       : {Depolama + " GB",-16} ║");
            Console.WriteLine($"║ Ekran Kartı    : {EkranKarti,-16} ║");
            Console.WriteLine($"║ WiFi           : {(WiFiVar ? "Var" : "Yok"),-16} ║");
            Console.WriteLine($"║ Bluetooth      : {(BluetootVar ? "Var" : "Yok"),-16} ║");
            Console.WriteLine($"║ İşletim Sistemi: {IsletimSistemi,-16} ║");
            Console.WriteLine("╚══════════════════════════════════╝");
        }
    }

    // ---------- Builder Arayüzü ----------

    // Bilgisayar inşa adımlarını tanımlar
    public interface IBilgisayarBuilder
    {
        IBilgisayarBuilder IslemciEkle(string islemci);
        IBilgisayarBuilder RAMEkle(int gb);
        IBilgisayarBuilder DepolamaEkle(int gb);
        IBilgisayarBuilder EkranKartiEkle(string ekranKarti);
        IBilgisayarBuilder WiFiEkle(bool var = true);
        IBilgisayarBuilder BluetoothEkle(bool var = true);
        IBilgisayarBuilder IsletimSistemiEkle(string os);
        Bilgisayar Olustur(); // Sonuç nesneyi döndür
    }

    // ---------- Somut Builder ----------

    public class BilgisayarBuilder : IBilgisayarBuilder
    {
        private readonly Bilgisayar _bilgisayar;

        public BilgisayarBuilder(string marka)
        {
            _bilgisayar = new Bilgisayar { Marka = marka };
        }

        // Zincirleme (Fluent API) destekler - her metot this döner
        public IBilgisayarBuilder IslemciEkle(string islemci)
        {
            _bilgisayar.Islemci = islemci;
            return this;
        }

        public IBilgisayarBuilder RAMEkle(int gb)
        {
            _bilgisayar.RAM = gb;
            return this;
        }

        public IBilgisayarBuilder DepolamaEkle(int gb)
        {
            _bilgisayar.Depolama = gb;
            return this;
        }

        public IBilgisayarBuilder EkranKartiEkle(string ekranKarti)
        {
            _bilgisayar.EkranKarti = ekranKarti;
            return this;
        }

        public IBilgisayarBuilder WiFiEkle(bool var = true)
        {
            _bilgisayar.WiFiVar = var;
            return this;
        }

        public IBilgisayarBuilder BluetoothEkle(bool var = true)
        {
            _bilgisayar.BluetootVar = var;
            return this;
        }

        public IBilgisayarBuilder IsletimSistemiEkle(string os)
        {
            _bilgisayar.IsletimSistemi = os;
            return this;
        }

        // İnşa tamamlandı, ürünü döndür
        public Bilgisayar Olustur() => _bilgisayar;
    }

    // ---------- Director (Yönetici) ----------

    // Önceden tanımlı yapılandırmalarla bilgisayar üretir
    public class BilgisayarDirektor
    {
        private readonly IBilgisayarBuilder _builder;

        public BilgisayarDirektor(IBilgisayarBuilder builder)
        {
            _builder = builder;
        }

        // Oyun bilgisayarı yapılandırması
        public Bilgisayar OyunBilgisayariUret()
        {
            return _builder
                .IslemciEkle("Intel i9-13900K")
                .RAMEkle(32)
                .DepolamaEkle(2000)
                .EkranKartiEkle("RTX 4090")
                .WiFiEkle()
                .BluetoothEkle()
                .IsletimSistemiEkle("Windows 11")
                .Olustur();
        }

        // Ofis bilgisayarı yapılandırması
        public Bilgisayar OfisBilgisayariUret()
        {
            return _builder
                .IslemciEkle("Intel i5-12400")
                .RAMEkle(16)
                .DepolamaEkle(512)
                .EkranKartiEkle("Dahili Intel UHD")
                .WiFiEkle()
                .BluetoothEkle(false)
                .IsletimSistemiEkle("Windows 10")
                .Olustur();
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Builder Deseni ===\n");

            // 1. Yol: Director ile hazır yapılandırma
            Console.WriteLine("-- Oyun Bilgisayarı (Director ile) --");
            var oyunBuilder = new BilgisayarBuilder("Asus ROG");
            var direktor = new BilgisayarDirektor(oyunBuilder);
            Bilgisayar oyunBilgisayari = direktor.OyunBilgisayariUret();
            oyunBilgisayari.BilgiGoster();

            Console.WriteLine();

            // 2. Yol: Manuel adım adım özelleştirme (Fluent API)
            Console.WriteLine("-- Özel Yapılandırma (Fluent API ile) --");
            Bilgisayar ozelBilgisayar = new BilgisayarBuilder("Apple MacBook")
                .IslemciEkle("Apple M3 Pro")
                .RAMEkle(18)
                .DepolamaEkle(512)
                .EkranKartiEkle("Apple GPU 18-core")
                .WiFiEkle()
                .BluetoothEkle()
                .IsletimSistemiEkle("macOS Sonoma")
                .Olustur();

            ozelBilgisayar.BilgiGoster();
        }
    }
}
