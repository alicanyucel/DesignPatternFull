// =====================================================
// FACTORY METHOD TASARIM DESENİ
// Amaç: Nesne oluşturma sorumluluğunu alt sınıflara bırakır.
//        Hangi sınıftan nesne oluşturulacağına alt sınıf karar verir.
// Kullanım Yeri: Farklı veritabanı sürücüleri, platform bağımsız UI bileşenleri
// =====================================================

namespace DesignPatterns.Creational.FactoryMethod
{
    // Ürün arayüzü - tüm ürünlerin uyması gereken sözleşme
    public interface IAraba
    {
        void BilgiGoster();
        string Marka { get; }
    }

    // Somut Ürün 1: BMW
    public class BMW : IAraba
    {
        public string Marka => "BMW";
        public void BilgiGoster()
        {
            Console.WriteLine($"[{Marka}] - Alman mühendisliğinin zirvesi. Lüks ve performans bir arada.");
        }
    }

    // Somut Ürün 2: Mercedes
    public class Mercedes : IAraba
    {
        public string Marka => "Mercedes";
        public void BilgiGoster()
        {
            Console.WriteLine($"[{Marka}] - Konfor ve güvenliğin simgesi. Üstün teknoloji.");
        }
    }

    // Somut Ürün 3: Toyota
    public class Toyota : IAraba
    {
        public string Marka => "Toyota";
        public void BilgiGoster()
        {
            Console.WriteLine($"[{Marka}] - Güvenilirlik ve ekonominin buluşma noktası.");
        }
    }

    // Soyut Fabrika - nesne oluşturma metodunu soyut bırakır
    public abstract class ArabaFabrikasi
    {
        // Factory Method - alt sınıflar bu metodu override eder
        public abstract IAraba ArabaUret();

        // Fabrika işlemi - ürünü üretip kullanan şablon metot
        public void ArabaUretVeGoster()
        {
            IAraba araba = ArabaUret(); // Alt sınıf hangi arabayı üretecek karar verir
            Console.Write("Üretilen araba: ");
            araba.BilgiGoster();
        }
    }

    // Somut Fabrika 1: BMW Fabrikası
    public class BMWFabrikasi : ArabaFabrikasi
    {
        public override IAraba ArabaUret()
        {
            Console.WriteLine("BMW fabrikasında üretim başladı...");
            return new BMW();
        }
    }

    // Somut Fabrika 2: Mercedes Fabrikası
    public class MercedesFabrikasi : ArabaFabrikasi
    {
        public override IAraba ArabaUret()
        {
            Console.WriteLine("Mercedes fabrikasında üretim başladı...");
            return new Mercedes();
        }
    }

    // Somut Fabrika 3: Toyota Fabrikası
    public class ToyotaFabrikasi : ArabaFabrikasi
    {
        public override IAraba ArabaUret()
        {
            Console.WriteLine("Toyota fabrikasında üretim başladı...");
            return new Toyota();
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Factory Method Deseni ===\n");

            // Her fabrika kendi ürününü üretir - istemci detayları bilmez
            ArabaFabrikasi[] fabrikalar = {
                new BMWFabrikasi(),
                new MercedesFabrikasi(),
                new ToyotaFabrikasi()
            };

            foreach (var fabrika in fabrikalar)
            {
                fabrika.ArabaUretVeGoster();
                Console.WriteLine();
            }
        }
    }
}
