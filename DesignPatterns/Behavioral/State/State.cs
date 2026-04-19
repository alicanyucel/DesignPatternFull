// =====================================================
// STATE TASARIM DESENİ
// Amaç: Bir nesnenin iç durumu değiştiğinde davranışını değiştirmesini sağlar.
//        Nesne sınıfını değiştiriyormuş gibi görünür.
// Kullanım Yeri: Sipariş durumu yönetimi, trafik ışığı,
//                ATM makinesi, medya oynatıcı (oynat/durdur/beklet)
// =====================================================

namespace DesignPatterns.Behavioral.State
{
    // ---------- State Arayüzü ----------

    // Her sipariş durumu için ortak davranışlar
    public interface ISiparisDurumu
    {
        void Onayla(SiparisContext siparis);
        void Hazirla(SiparisContext siparis);
        void Kargola(SiparisContext siparis);
        void Teslim(SiparisContext siparis);
        void Iptal(SiparisContext siparis);
        string DurumAdi { get; }
    }

    // ---------- Context (Bağlam) Sınıfı ----------

    // Sipariş - mevcut durumunu saklar ve delege eder
    public class SiparisContext
    {
        private ISiparisDurumu _mevcutDurum;
        public string SiparisNo { get; }
        public string UrunAdi { get; }

        public SiparisContext(string siparisNo, string urunAdi)
        {
            SiparisNo = siparisNo;
            UrunAdi = urunAdi;
            _mevcutDurum = new BeklemeDurumu(); // Başlangıç durumu
            Console.WriteLine($"  📦 Sipariş oluşturuldu: {siparisNo} - {urunAdi}");
        }

        // Durum değişimi - State pattern'ın kalbi
        public void DurumDegistir(ISiparisDurumu yeniDurum)
        {
            Console.WriteLine($"  🔄 Durum: [{_mevcutDurum.DurumAdi}] → [{yeniDurum.DurumAdi}]");
            _mevcutDurum = yeniDurum;
        }

        public string MevcutDurum => _mevcutDurum.DurumAdi;

        // Tüm işlemler mevcut duruma delege edilir
        public void Onayla()  => _mevcutDurum.Onayla(this);
        public void Hazirla() => _mevcutDurum.Hazirla(this);
        public void Kargola() => _mevcutDurum.Kargola(this);
        public void Teslim()  => _mevcutDurum.Teslim(this);
        public void Iptal()   => _mevcutDurum.Iptal(this);
    }

    // ---------- Somut Durum Sınıfları ----------

    // Durum 1: Ödeme Bekleniyor
    public class BeklemeDurumu : ISiparisDurumu
    {
        public string DurumAdi => "⏳ Ödeme Bekleniyor";

        public void Onayla(SiparisContext siparis)
        {
            Console.WriteLine($"  ✓ Ödeme alındı. Sipariş onaylandı.");
            siparis.DurumDegistir(new OnaylandiDurumu());
        }

        public void Hazirla(SiparisContext s) => GeciersizIslem("Hazırlama", s);
        public void Kargola(SiparisContext s) => GeciersizIslem("Kargoalama", s);
        public void Teslim(SiparisContext s)  => GeciersizIslem("Teslimat", s);

        public void Iptal(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Sipariş iptal edildi. (Ödeme alınmamıştı)");
            siparis.DurumDegistir(new IptalDurumu());
        }

        private void GeciersizIslem(string islem, SiparisContext s) =>
            Console.WriteLine($"  ✗ [{islem}] yapılamaz! Önce ödeme alınmalı. (Durum: {s.MevcutDurum})");
    }

    // Durum 2: Onaylandı
    public class OnaylandiDurumu : ISiparisDurumu
    {
        public string DurumAdi => "✅ Onaylandı";

        public void Onayla(SiparisContext s) =>
            Console.WriteLine("  ℹ️  Sipariş zaten onaylandı.");

        public void Hazirla(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Depo bildirimi gönderildi. Hazırlık başladı.");
            siparis.DurumDegistir(new HazirlaniyorDurumu());
        }

        public void Kargola(SiparisContext s) =>
            Console.WriteLine($"  ✗ Önce hazırlanmalı!");

        public void Teslim(SiparisContext s) =>
            Console.WriteLine($"  ✗ Önce kargoya verilmeli!");

        public void Iptal(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Sipariş iptal edildi. İade işlemi başlatıldı.");
            siparis.DurumDegistir(new IptalDurumu());
        }
    }

    // Durum 3: Hazırlanıyor
    public class HazirlaniyorDurumu : ISiparisDurumu
    {
        public string DurumAdi => "🔧 Hazırlanıyor";

        public void Onayla(SiparisContext s)  => Console.WriteLine("  ℹ️  Zaten onaylandı.");
        public void Hazirla(SiparisContext s) => Console.WriteLine("  ℹ️  Hazırlık devam ediyor...");

        public void Kargola(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Ürün paketlendi, kargoya verildi.");
            siparis.DurumDegistir(new KargodaDurumu());
        }

        public void Teslim(SiparisContext s) =>
            Console.WriteLine("  ✗ Önce kargoya verilmeli!");

        public void Iptal(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Hazırlık durduruldu, sipariş iptal edildi. İade yapılacak.");
            siparis.DurumDegistir(new IptalDurumu());
        }
    }

    // Durum 4: Kargoda
    public class KargodaDurumu : ISiparisDurumu
    {
        public string DurumAdi => "🚚 Kargoda";

        public void Onayla(SiparisContext s)  => Console.WriteLine("  ℹ️  Zaten onaylandı.");
        public void Hazirla(SiparisContext s) => Console.WriteLine("  ℹ️  Zaten hazırlandı.");
        public void Kargola(SiparisContext s) => Console.WriteLine("  ℹ️  Zaten kargoya verildi.");

        public void Teslim(SiparisContext siparis)
        {
            Console.WriteLine("  ✓ Teslimat onaylandı. Müşteri imzaladı.");
            siparis.DurumDegistir(new TeslimEdildiDurumu());
        }

        public void Iptal(SiparisContext s) =>
            Console.WriteLine("  ✗ Kargodaki sipariş iptal edilemez. Kargo şirketiyle iletişime geçin.");
    }

    // Durum 5: Teslim Edildi (Terminal State)
    public class TeslimEdildiDurumu : ISiparisDurumu
    {
        public string DurumAdi => "🎉 Teslim Edildi";

        public void Onayla(SiparisContext s)  => BitisUyarisi(s);
        public void Hazirla(SiparisContext s) => BitisUyarisi(s);
        public void Kargola(SiparisContext s) => BitisUyarisi(s);
        public void Teslim(SiparisContext s)  => Console.WriteLine("  ℹ️  Zaten teslim edildi.");
        public void Iptal(SiparisContext s)   =>
            Console.WriteLine("  ✗ Teslim edilen sipariş iptal edilemez. İade talebi açınız.");

        private void BitisUyarisi(SiparisContext s) =>
            Console.WriteLine($"  ✗ İşlem yapılamaz! Sipariş tamamlandı. (Durum: {s.MevcutDurum})");
    }

    // Durum 6: İptal Edildi (Terminal State)
    public class IptalDurumu : ISiparisDurumu
    {
        public string DurumAdi => "❌ İptal Edildi";

        public void Onayla(SiparisContext s)  => IptalUyarisi();
        public void Hazirla(SiparisContext s) => IptalUyarisi();
        public void Kargola(SiparisContext s) => IptalUyarisi();
        public void Teslim(SiparisContext s)  => IptalUyarisi();
        public void Iptal(SiparisContext s)   => Console.WriteLine("  ℹ️  Sipariş zaten iptal edildi.");

        private void IptalUyarisi() =>
            Console.WriteLine("  ✗ İptal edilmiş sipariş üzerinde işlem yapılamaz!");
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== State Deseni - Sipariş Yönetimi ===\n");

            // Senaryo 1: Normal sipariş akışı
            Console.WriteLine("--- Senaryo 1: Başarılı Sipariş ---");
            var siparis1 = new SiparisContext("SP-001", "Laptop");
            siparis1.Onayla();   // Ödeme alındı
            siparis1.Hazirla();  // Depoya gönderildi
            siparis1.Kargola();  // Kargoya verildi
            siparis1.Teslim();   // Müşteriye teslim edildi
            siparis1.Iptal();    // Teslimden sonra iptal denenemez

            Console.WriteLine("\n--- Senaryo 2: Hazırlık Aşamasında İptal ---");
            var siparis2 = new SiparisContext("SP-002", "Klavye");
            siparis2.Onayla();
            siparis2.Hazirla();
            siparis2.Iptal(); // Hazırlık sırasında iptal

            Console.WriteLine("\n--- Senaryo 3: Geçersiz İşlemler ---");
            var siparis3 = new SiparisContext("SP-003", "Mouse");
            siparis3.Hazirla(); // Onay olmadan hazırlama - HATA
            siparis3.Kargola(); // Onay olmadan kargo - HATA
            siparis3.Onayla();  // Doğru akış
            siparis3.Kargola(); // Hazırlanmadan kargo - HATA
        }
    }
}
