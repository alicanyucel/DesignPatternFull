// =====================================================
// DECORATOR TASARIM DESENİ
// Amaç: Bir nesneye, sınıfını değiştirmeden dinamik olarak
//        yeni davranışlar/sorumluluklar ekler.
// Kullanım Yeri: Kahve/pizza siparişi fiyatlandırma,
//                stream işleme (GZip, SSL), loglama katmanı ekleme
// =====================================================

namespace DesignPatterns.Structural.Decorator
{
    // ---------- Temel Bileşen Arayüzü ----------

    // Tüm içeceklerin uyması gereken sözleşme
    public interface IIcecek
    {
        string Aciklama();
        double Fiyat();
    }

    // ---------- Somut Bileşenler (Temel İçecekler) ----------

    // Sade espresso
    public class Espresso : IIcecek
    {
        public string Aciklama() => "Espresso";
        public double Fiyat() => 25.0;
    }

    // Sade filtre kahve
    public class FiltreKahve : IIcecek
    {
        public string Aciklama() => "Filtre Kahve";
        public double Fiyat() => 18.0;
    }

    // Sade çay
    public class Cay : IIcecek
    {
        public string Aciklama() => "Çay";
        public double Fiyat() => 10.0;
    }

    // ---------- Soyut Decorator ----------

    // Decorator temel sınıfı - IIcecek'i sarmalar ve delege eder
    public abstract class IcecekDecorator : IIcecek
    {
        // Sarmaladığı bileşene referans
        protected readonly IIcecek _icecek;

        protected IcecekDecorator(IIcecek icecek)
        {
            _icecek = icecek;
        }

        // Alt sınıflar bu metodları genişletir
        public virtual string Aciklama() => _icecek.Aciklama();
        public virtual double Fiyat() => _icecek.Fiyat();
    }

    // ---------- Somut Decorator'lar (Ekstralar) ----------

    // Süt ekler
    public class SutDecorator : IcecekDecorator
    {
        public SutDecorator(IIcecek icecek) : base(icecek) { }
        public override string Aciklama() => _icecek.Aciklama() + " + Süt";
        public override double Fiyat() => _icecek.Fiyat() + 5.0;
    }

    // Şeker ekler
    public class SekerDecorator : IcecekDecorator
    {
        private readonly int _miktar;
        public SekerDecorator(IIcecek icecek, int miktar = 1) : base(icecek)
        {
            _miktar = miktar;
        }
        public override string Aciklama() => _icecek.Aciklama() + $" + Şeker({_miktar} kesme)";
        public override double Fiyat() => _icecek.Fiyat() + (_miktar * 1.5);
    }

    // Krema ekler
    public class KremaDecorator : IcecekDecorator
    {
        public KremaDecorator(IIcecek icecek) : base(icecek) { }
        public override string Aciklama() => _icecek.Aciklama() + " + Krema";
        public override double Fiyat() => _icecek.Fiyat() + 8.0;
    }

    // Vanilya şurubu ekler
    public class VanilyaDecorator : IcecekDecorator
    {
        public VanilyaDecorator(IIcecek icecek) : base(icecek) { }
        public override string Aciklama() => _icecek.Aciklama() + " + Vanilya Şurubu";
        public override double Fiyat() => _icecek.Fiyat() + 12.0;
    }

    // Ekstra shot espresso ekler
    public class EkstraShotDecorator : IcecekDecorator
    {
        public EkstraShotDecorator(IIcecek icecek) : base(icecek) { }
        public override string Aciklama() => _icecek.Aciklama() + " + Ekstra Shot";
        public override double Fiyat() => _icecek.Fiyat() + 10.0;
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Decorator Deseni - Kahve Dükkanı ===\n");

            // Sipariş 1: Sade Espresso
            IIcecek siparis1 = new Espresso();
            GosterSiparis(siparis1);

            // Sipariş 2: Sütlü şekerli espresso
            IIcecek siparis2 = new Espresso();
            siparis2 = new SutDecorator(siparis2);
            siparis2 = new SekerDecorator(siparis2, 2);
            GosterSiparis(siparis2);

            // Sipariş 3: Tam donanımlı kahve (zincirleme decorator)
            IIcecek siparis3 = new FiltreKahve();
            siparis3 = new SutDecorator(siparis3);
            siparis3 = new KremaDecorator(siparis3);
            siparis3 = new VanilyaDecorator(siparis3);
            siparis3 = new EkstraShotDecorator(siparis3);
            siparis3 = new SekerDecorator(siparis3, 1);
            GosterSiparis(siparis3);

            // Sipariş 4: Şekerli çay
            IIcecek siparis4 = new Cay();
            siparis4 = new SekerDecorator(siparis4, 3);
            GosterSiparis(siparis4);
        }

        static void GosterSiparis(IIcecek icecek)
        {
            Console.WriteLine($"İçerik : {icecek.Aciklama()}");
            Console.WriteLine($"Fiyat  : {icecek.Fiyat():N2} ₺");
            Console.WriteLine(new string('-', 50));
        }
    }
}
