// =====================================================
// PROXY TASARIM DESENİ
// Amaç: Bir nesneye erişimi kontrol eden vekil (temsilci) nesne sağlar.
//        Erişim kontrolü, önbellekleme (cache), loglama gibi işlemler ekler.
// Kullanım Yeri: Lazy loading, güvenlik kontrolü, önbellekleme,
//                uzak nesne erişimi (Remote Proxy)
// =====================================================

namespace DesignPatterns.Structural.Proxy
{
    // ---------- Ortak Arayüz ----------

    // Hem gerçek nesne hem proxy bu arayüzü uygular
    public interface IVeriTabani
    {
        string VeriGetir(int id);
        bool VeriKaydet(int id, string veri);
        void VeriSil(int id);
    }

    // ---------- Gerçek Nesne (Real Subject) ----------

    // Asıl iş yapan sınıf - pahalı/hassas işlemler içerir
    public class GercekVeriTabani : IVeriTabani
    {
        private readonly Dictionary<int, string> _veriler = new();

        public GercekVeriTabani()
        {
            // Başlangıç verileri
            _veriler[1] = "Ahmet Yılmaz - Yazılım Müdürü";
            _veriler[2] = "Fatma Kaya - İnsan Kaynakları";
            _veriler[3] = "Mehmet Demir - Finans Direktörü";
            Console.WriteLine("[VT] Gerçek veritabanı bağlantısı kuruldu.");
        }

        public string VeriGetir(int id)
        {
            Console.WriteLine($"[VT] Veritabanından veri okunuyor: ID={id}");
            Thread.Sleep(100); // Gerçek DB gecikmesi simülasyonu
            return _veriler.TryGetValue(id, out var veri) ? veri : "Bulunamadı";
        }

        public bool VeriKaydet(int id, string veri)
        {
            Console.WriteLine($"[VT] Veritabanına yazılıyor: ID={id}");
            _veriler[id] = veri;
            return true;
        }

        public void VeriSil(int id)
        {
            Console.WriteLine($"[VT] Veritabanından siliniyor: ID={id}");
            _veriler.Remove(id);
        }
    }

    // ---------- Proxy Sınıfı ----------

    // Gerçek nesnenin önüne geçerek kontrol sağlar
    public class VeriTabaniProxy : IVeriTabani
    {
        private GercekVeriTabani? _gercekVT; // Lazy loading - başta null
        private readonly string _kullanici;
        private readonly bool _yazmaYetkisi;

        // Önbellek: Aynı verinin tekrar okunmasını engeller
        private readonly Dictionary<int, (string Veri, DateTime Zaman)> _onbellek = new();
        private readonly TimeSpan _onbellekSuresi = TimeSpan.FromSeconds(30);

        public VeriTabaniProxy(string kullanici, bool yazmaYetkisi = false)
        {
            _kullanici = kullanici;
            _yazmaYetkisi = yazmaYetkisi;
            Console.WriteLine($"[Proxy] '{kullanici}' kullanıcısı için proxy oluşturuldu.");
        }

        // Lazy Loading: Gerçek bağlantı sadece gerektiğinde kurulur
        private GercekVeriTabani GercekVTGetir()
        {
            if (_gercekVT == null)
            {
                Console.WriteLine("[Proxy] İlk erişim - gerçek veritabanı başlatılıyor...");
                _gercekVT = new GercekVeriTabani();
            }
            return _gercekVT;
        }

        public string VeriGetir(int id)
        {
            // Erişim logu
            Console.WriteLine($"[Proxy] '{_kullanici}' veri okuma isteği: ID={id}");

            // Önbellek kontrolü
            if (_onbellek.TryGetValue(id, out var cache))
            {
                if (DateTime.Now - cache.Zaman < _onbellekSuresi)
                {
                    Console.WriteLine($"[Proxy] ✓ Önbellekten döndürülüyor (DB'ye gidilmedi!)");
                    return cache.Veri;
                }
                else
                {
                    Console.WriteLine("[Proxy] Önbellek süresi dolmuş, DB'den güncelleniyor...");
                    _onbellek.Remove(id);
                }
            }

            // Gerçek nesneye eriş ve önbelleğe al
            string veri = GercekVTGetir().VeriGetir(id);
            _onbellek[id] = (veri, DateTime.Now);
            Console.WriteLine($"[Proxy] Veri önbelleğe alındı.");
            return veri;
        }

        public bool VeriKaydet(int id, string veri)
        {
            Console.WriteLine($"[Proxy] '{_kullanici}' yazma isteği: ID={id}");

            // Güvenlik kontrolü
            if (!_yazmaYetkisi)
            {
                Console.WriteLine($"[Proxy] ✗ YETKİSİZ ERİŞİM! '{_kullanici}' yazma yetkisine sahip değil.");
                return false;
            }

            // Önbelleği temizle (veri değişti)
            _onbellek.Remove(id);

            bool sonuc = GercekVTGetir().VeriKaydet(id, veri);
            Console.WriteLine($"[Proxy] ✓ Kayıt başarılı.");
            return sonuc;
        }

        public void VeriSil(int id)
        {
            Console.WriteLine($"[Proxy] '{_kullanici}' silme isteği: ID={id}");

            // Güvenlik kontrolü
            if (!_yazmaYetkisi)
            {
                Console.WriteLine($"[Proxy] ✗ YETKİSİZ ERİŞİM! Silme için yetki gereklidir.");
                return;
            }

            _onbellek.Remove(id);
            GercekVTGetir().VeriSil(id);
            Console.WriteLine($"[Proxy] ✓ Silme başarılı.");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Proxy Deseni ===\n");

            // Sadece okuma yetkili kullanıcı
            Console.WriteLine("--- Salt Okunur Kullanıcı ---");
            IVeriTabani okuyucu = new VeriTabaniProxy("ali.veli", yazmaYetkisi: false);

            string veri1 = okuyucu.VeriGetir(1);
            Console.WriteLine($"Sonuç: {veri1}\n");

            // Önbellek testi - ikinci sorguda DB'ye gidilmez
            Console.WriteLine("-- Aynı veri tekrar istendi (önbellek devreye girmeli) --");
            string veri1Tekrar = okuyucu.VeriGetir(1);
            Console.WriteLine($"Sonuç: {veri1Tekrar}\n");

            // Yetkisiz yazma denemesi
            Console.WriteLine("-- Yetkisiz yazma denemesi --");
            okuyucu.VeriKaydet(1, "Yeni Veri");

            Console.WriteLine("\n--- Yazma Yetkili Kullanıcı ---");
            IVeriTabani yonetici = new VeriTabaniProxy("admin", yazmaYetkisi: true);
            yonetici.VeriKaydet(4, "Zeynep Arslan - Satış Müdürü");
            string yeniVeri = yonetici.VeriGetir(4);
            Console.WriteLine($"Yeni kayıt: {yeniVeri}");
        }
    }
}
