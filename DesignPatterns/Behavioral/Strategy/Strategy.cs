// =====================================================
// STRATEGY TASARIM DESENİ
// Amaç: Bir algoritma ailesini tanımlar, her birini kapsüller
//        ve birbirinin yerine kullanılabilir hale getirir.
//        Algoritmanın değişmesini, onu kullanan istemciden bağımsız kılar.
// Kullanım Yeri: Sıralama algoritmaları, ödeme yöntemleri,
//                navigasyon rotası (yürüme/araba/bisiklet), vergi hesaplama
// =====================================================

namespace DesignPatterns.Behavioral.Strategy
{
    // ---------- Strateji Arayüzü ----------

    // Tüm ödeme stratejilerinin uyması gereken sözleşme
    public interface IOdemeStratejisi
    {
        bool OdemeYap(decimal tutar);
        string StratejíAdi { get; }
    }

    // ---------- Somut Stratejiler ----------

    // Kredi kartı ile ödeme
    public class KrediKartiStratejisi : IOdemeStratejisi
    {
        public string StratejíAdi => "Kredi Kartı";
        private readonly string _kartNo;
        private readonly string _cvv;
        private readonly string _sonKullanma;

        public KrediKartiStratejisi(string kartNo, string cvv, string sonKullanma)
        {
            _kartNo = kartNo;
            _cvv = cvv;
            _sonKullanma = sonKullanma;
        }

        public bool OdemeYap(decimal tutar)
        {
            Console.WriteLine($"  💳 Kredi Kartı ile ödeniyor...");
            Console.WriteLine($"     Kart: {_kartNo[..4]}****{_kartNo[^4..]}");
            Console.WriteLine($"     Son Kullanma: {_sonKullanma}");
            Console.WriteLine($"     Tutar: {tutar:N2} ₺");
            Console.WriteLine($"  ✓ Ödeme başarılı! (3D Secure onaylandı)");
            return true;
        }
    }

    // PayPal ile ödeme
    public class PayPalStratejisi : IOdemeStratejisi
    {
        public string StratejíAdi => "PayPal";
        private readonly string _email;

        public PayPalStratejisi(string email)
        {
            _email = email;
        }

        public bool OdemeYap(decimal tutar)
        {
            Console.WriteLine($"  🅿️  PayPal ile ödeniyor...");
            Console.WriteLine($"     Hesap: {_email}");
            Console.WriteLine($"     Tutar: {tutar:N2} ₺ (+ %2.9 işlem ücreti)");
            decimal toplamTutar = tutar * 1.029m;
            Console.WriteLine($"     Toplam: {toplamTutar:N2} ₺");
            Console.WriteLine($"  ✓ PayPal ödemesi tamamlandı!");
            return true;
        }
    }

    // Kripto para ile ödeme
    public class KriptoPara Stratejisi : IOdemeStratejisi
    {
        public string StratejíAdi => "Kripto Para";
        private readonly string _cuzdanAdresi;
        private readonly string _paraBirimi;

        public KriptoParaStratejisi(string cuzdanAdresi, string paraBirimi = "BTC")
        {
            _cuzdanAdresi = cuzdanAdresi;
            _paraBirimi = paraBirimi;
        }

        public bool OdemeYap(decimal tutar)
        {
            decimal btcKurs = 1_800_000m; // Simüle kur
            decimal kripto = tutar / btcKurs;
            Console.WriteLine($"  ₿  {_paraBirimi} ile ödeniyor...");
            Console.WriteLine($"     Cüzdan: {_cuzdanAdresi[..10]}...");
            Console.WriteLine($"     {tutar:N2} ₺ = {kripto:N8} {_paraBirimi}");
            Console.WriteLine($"  ✓ Blockchain işlemi başlatıldı! (Onay bekleniyor...)");
            return true;
        }
    }

    // Havale/EFT ile ödeme
    public class HavaleStratejisi : IOdemeStratejisi
    {
        public string StratejíAdi => "Havale/EFT";
        private readonly string _iban;

        public HavaleStratejisi(string iban)
        {
            _iban = iban;
        }

        public bool OdemeYap(decimal tutar)
        {
            Console.WriteLine($"  🏦 Havale/EFT ile ödeniyor...");
            Console.WriteLine($"     IBAN: {_iban}");
            Console.WriteLine($"     Tutar: {tutar:N2} ₺");
            Console.WriteLine($"     Açıklama: SİPARİŞ-{DateTime.Now.Ticks % 100000}");
            Console.WriteLine($"  ℹ️  Ödeme 1-2 iş günü içinde gerçekleşecektir.");
            return true;
        }
    }

    // ---------- Context (Bağlam) ----------

    // Stratejiyi kullanan alışveriş sepeti
    public class AlisverisSepeti
    {
        private readonly List<(string Urun, decimal Fiyat)> _urunler = new();

        // Strateji dışarıdan enjekte edilir - kolayca değiştirilebilir
        private IOdemeStratejisi? _odemeStratejisi;

        public void UrunEkle(string urun, decimal fiyat)
        {
            _urunler.Add((urun, fiyat));
            Console.WriteLine($"  + '{urun}' sepete eklendi: {fiyat:N2} ₺");
        }

        // Çalışma zamanında strateji değiştirilebilir
        public void OdemeYontemiSec(IOdemeStratejisi strateji)
        {
            _odemeStratejisi = strateji;
            Console.WriteLine($"  ✓ Ödeme yöntemi seçildi: {strateji.StratejíAdi}");
        }

        public bool SepetOde()
        {
            if (_odemeStratejisi == null)
            {
                Console.WriteLine("  ✗ Ödeme yöntemi seçilmedi!");
                return false;
            }

            decimal toplam = _urunler.Sum(u => u.Fiyat);
            Console.WriteLine($"\n  Sepet Toplamı: {toplam:N2} ₺");
            return _odemeStratejisi.OdemeYap(toplam);
        }

        public void SepetiGoster()
        {
            Console.WriteLine("\n  --- Sepet İçeriği ---");
            foreach (var (urun, fiyat) in _urunler)
                Console.WriteLine($"    {urun}: {fiyat:N2} ₺");
            Console.WriteLine($"    TOPLAM: {_urunler.Sum(u => u.Fiyat):N2} ₺");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Strategy Deseni - Ödeme Sistemi ===\n");

            var sepet = new AlisverisSepeti();

            Console.WriteLine("-- Ürünler Ekleniyor --");
            sepet.UrunEkle("Laptop", 18_999.99m);
            sepet.UrunEkle("Mouse", 449.00m);
            sepet.UrunEkle("Klavye", 899.00m);
            sepet.SepetiGoster();

            // Strateji 1: Kredi Kartı
            Console.WriteLine("\n== Ödeme 1: Kredi Kartı ile ==");
            sepet.OdemeYontemiSec(new KrediKartiStratejisi("4111111111111111", "123", "12/26"));
            sepet.SepetOde();

            // Strateji çalışma zamanında değiştirildi
            Console.WriteLine("\n== Ödeme 2: PayPal ile (strateji değiştirildi) ==");
            sepet.OdemeYontemiSec(new PayPalStratejisi("ahmet@email.com"));
            sepet.SepetOde();

            // Strateji 3: Havale
            Console.WriteLine("\n== Ödeme 3: Havale/EFT ile ==");
            sepet.OdemeYontemiSec(new HavaleStratejisi("TR33 0006 1005 1978 6457 8413 26"));
            sepet.SepetOde();
        }
    }
}
