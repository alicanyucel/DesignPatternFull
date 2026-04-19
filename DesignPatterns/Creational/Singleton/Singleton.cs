// =====================================================
// SINGLETON TASARIM DESENİ
// Amaç: Bir sınıftan yalnızca tek bir nesne oluşturulmasını
//        garanti eder ve bu nesneye global erişim sağlar.
// Kullanım Yeri: Veritabanı bağlantısı, loglama, yapılandırma yönetimi
// =====================================================

namespace DesignPatterns.Creational.Singleton
{
    // Thread-safe Singleton sınıfı
    public sealed class Singleton
    {
        // Tek örneği tutan özel statik alan
        private static Singleton? _instance;

        // Çoklu iş parçacığı güvenliği için kilit nesnesi
        private static readonly object _lock = new object();

        // Dışarıdan nesne oluşturmayı engellemek için yapıcı private yapıldı
        private Singleton()
        {
            Console.WriteLine("Singleton nesnesi oluşturuldu.");
        }

        // Tek örneğe erişim noktası (Thread-Safe)
        public static Singleton Instance
        {
            get
            {
                // Çift kontrol kilitleme (Double-Check Locking) kullanılıyor
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Singleton();
                        }
                    }
                }
                return _instance;
            }
        }

        // Singleton üzerinden çağrılabilecek örnek metot
        public void Mesaj()
        {
            Console.WriteLine("Merhaba! Ben tek ve biricik Singleton nesnesiyim.");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Singleton Deseni ===\n");

            // Her iki değişken de aynı nesneyi gösterir
            Singleton nesne1 = Singleton.Instance;
            Singleton nesne2 = Singleton.Instance;

            nesne1.Mesaj();

            // Aynı nesne olduklarını doğrula
            Console.WriteLine($"nesne1 ve nesne2 aynı mı? {ReferenceEquals(nesne1, nesne2)}");
        }
    }
}
