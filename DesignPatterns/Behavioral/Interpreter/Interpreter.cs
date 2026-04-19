// =====================================================
// INTERPRETER TASARIM DESENİ
// Amaç: Bir dil için gramer tanımlar ve bu grameri yorumlamak
//        için bir yorumlayıcı sağlar.
// Kullanım Yeri: SQL parser, matematiksel ifade değerlendirici,
//                komut satırı parser, regex motoru, DSL (Domain Specific Language)
// =====================================================

namespace DesignPatterns.Behavioral.Interpreter
{
    // ---------- Bağlam (Context) ----------

    // Yorumlama sırasında paylaşılan değişkenler
    public class Baglam
    {
        private readonly Dictionary<string, double> _degiskenler = new();

        // Değişken ata
        public void DegiskenAta(string ad, double deger)
        {
            _degiskenler[ad] = deger;
        }

        // Değişken değeri getir
        public double DegiskenGetir(string ad)
        {
            if (_degiskenler.TryGetValue(ad, out double deger))
                return deger;
            throw new Exception($"Tanımsız değişken: '{ad}'");
        }
    }

    // ---------- Soyut İfade ----------

    // Tüm ifade türlerinin uyması gereken sözleşme
    public interface IIfade
    {
        double Yorumla(Baglam baglam);
        string IfadeGoster(); // İnsan okunabilir gösterim
    }

    // ---------- Terminal İfadeler (Yaprak Düğümler) ----------

    // Sayı sabiti
    public class SabitIfade : IIfade
    {
        private readonly double _deger;

        public SabitIfade(double deger) { _deger = deger; }

        public double Yorumla(Baglam baglam) => _deger;
        public string IfadeGoster() => _deger.ToString("G");
    }

    // Değişken referansı
    public class DegiskenIfade : IIfade
    {
        private readonly string _ad;

        public DegiskenIfade(string ad) { _ad = ad; }

        public double Yorumla(Baglam baglam) => baglam.DegiskenGetir(_ad);
        public string IfadeGoster() => _ad;
    }

    // ---------- Terminal Olmayan İfadeler (Dal Düğümler) ----------

    // Toplama
    public class ToplamaIfadesi : IIfade
    {
        private readonly IIfade _sol, _sag;

        public ToplamaIfadesi(IIfade sol, IIfade sag) { _sol = sol; _sag = sag; }

        public double Yorumla(Baglam b) => _sol.Yorumla(b) + _sag.Yorumla(b);
        public string IfadeGoster() => $"({_sol.IfadeGoster()} + {_sag.IfadeGoster()})";
    }

    // Çıkarma
    public class CikarmaIfadesi : IIfade
    {
        private readonly IIfade _sol, _sag;

        public CikarmaIfadesi(IIfade sol, IIfade sag) { _sol = sol; _sag = sag; }

        public double Yorumla(Baglam b) => _sol.Yorumla(b) - _sag.Yorumla(b);
        public string IfadeGoster() => $"({_sol.IfadeGoster()} - {_sag.IfadeGoster()})";
    }

    // Çarpma
    public class CarpimaIfadesi : IIfade
    {
        private readonly IIfade _sol, _sag;

        public CarpimaIfadesi(IIfade sol, IIfade sag) { _sol = sol; _sag = sag; }

        public double Yorumla(Baglam b) => _sol.Yorumla(b) * _sag.Yorumla(b);
        public string IfadeGoster() => $"({_sol.IfadeGoster()} * {_sag.IfadeGoster()})";
    }

    // Bölme
    public class BolmeIfadesi : IIfade
    {
        private readonly IIfade _sol, _sag;

        public BolmeIfadesi(IIfade sol, IIfade sag) { _sol = sol; _sag = sag; }

        public double Yorumla(Baglam b)
        {
            double payda = _sag.Yorumla(b);
            if (payda == 0) throw new DivideByZeroException("Sıfıra bölme hatası!");
            return _sol.Yorumla(b) / payda;
        }

        public string IfadeGoster() => $"({_sol.IfadeGoster()} / {_sag.IfadeGoster()})";
    }

    // Üs alma
    public class UsAlmaIfadesi : IIfade
    {
        private readonly IIfade _taban, _us;

        public UsAlmaIfadesi(IIfade taban, IIfade us) { _taban = taban; _us = us; }

        public double Yorumla(Baglam b) => Math.Pow(_taban.Yorumla(b), _us.Yorumla(b));
        public string IfadeGoster() => $"({_taban.IfadeGoster()} ^ {_us.IfadeGoster()})";
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Interpreter Deseni - Matematik İfade Yorumlayıcı ===\n");

            var baglam = new Baglam();
            baglam.DegiskenAta("x", 5);
            baglam.DegiskenAta("y", 3);
            baglam.DegiskenAta("z", 2);

            Console.WriteLine("Değişkenler: x=5, y=3, z=2\n");

            // İfade 1: x + y = 5 + 3 = 8
            IIfade ifade1 = new ToplamaIfadesi(
                new DegiskenIfade("x"),
                new DegiskenIfade("y")
            );
            HesapGoster(ifade1, baglam);

            // İfade 2: (x + y) * z = (5 + 3) * 2 = 16
            IIfade ifade2 = new CarpimaIfadesi(
                new ToplamaIfadesi(
                    new DegiskenIfade("x"),
                    new DegiskenIfade("y")
                ),
                new DegiskenIfade("z")
            );
            HesapGoster(ifade2, baglam);

            // İfade 3: x^2 + y^2 = 5² + 3² = 34
            IIfade ifade3 = new ToplamaIfadesi(
                new UsAlmaIfadesi(new DegiskenIfade("x"), new SabitIfade(2)),
                new UsAlmaIfadesi(new DegiskenIfade("y"), new SabitIfade(2))
            );
            HesapGoster(ifade3, baglam);

            // İfade 4: (x * y - z) / z = (5*3-2)/2 = 6.5
            IIfade ifade4 = new BolmeIfadesi(
                new CikarmaIfadesi(
                    new CarpimaIfadesi(new DegiskenIfade("x"), new DegiskenIfade("y")),
                    new DegiskenIfade("z")
                ),
                new DegiskenIfade("z")
            );
            HesapGoster(ifade4, baglam);

            // Değişken güncelle ve yeniden hesapla
            Console.WriteLine("\n--- Değişkenler Güncellendi: x=10, y=4 ---");
            baglam.DegiskenAta("x", 10);
            baglam.DegiskenAta("y", 4);
            HesapGoster(ifade3, baglam); // Aynı ifade, farklı sonuç
        }

        static void HesapGoster(IIfade ifade, Baglam baglam)
        {
            double sonuc = ifade.Yorumla(baglam);
            Console.WriteLine($"  İfade: {ifade.IfadeGoster()}");
            Console.WriteLine($"  Sonuç: {sonuc}");
            Console.WriteLine();
        }
    }
}
