// =====================================================
// FACADE TASARIM DESENİ
// Amaç: Karmaşık bir alt sisteme basitleştirilmiş bir arayüz sunar.
//        İstemciyi alt sistemin karmaşıklığından korur.
// Kullanım Yeri: Ev sinema sistemi, sipariş işleme (stok+ödeme+kargo),
//                API gateway, kütüphane ön yüzleri
// =====================================================

namespace DesignPatterns.Structural.Facade
{
    // ---------- Karmaşık Alt Sistem Sınıfları ----------

    // Stok yönetim sistemi
    public class StokSistemi
    {
        public bool StokKontrol(string urunKodu, int adet)
        {
            Console.WriteLine($"  [Stok] '{urunKodu}' için {adet} adet stok kontrol ediliyor...");
            Console.WriteLine($"  [Stok] ✓ Stok mevcut.");
            return true;
        }

        public void StokDus(string urunKodu, int adet)
        {
            Console.WriteLine($"  [Stok] '{urunKodu}' stoktan {adet} adet düşüldü.");
        }
    }

    // Ödeme sistemi
    public class OdemeSistemi
    {
        public bool OdemeDogrula(string kartNo, decimal tutar)
        {
            Console.WriteLine($"  [Ödeme] Kart doğrulanıyor: {kartNo[..4]}****...");
            Console.WriteLine($"  [Ödeme] ✓ {tutar:N2} ₺ ödeme onaylandı.");
            return true;
        }

        public string OdemeAl(decimal tutar)
        {
            string referansNo = $"PAY-{DateTime.Now.Ticks % 100000}";
            Console.WriteLine($"  [Ödeme] ✓ Ödeme alındı. Referans: {referansNo}");
            return referansNo;
        }
    }

    // Fatura sistemi
    public class FaturaSistemi
    {
        public string FaturaOlustur(string siparisNo, decimal tutar)
        {
            string faturaNo = $"INV-{siparisNo}";
            Console.WriteLine($"  [Fatura] Fatura oluşturuldu: {faturaNo}, Tutar: {tutar:N2} ₺");
            return faturaNo;
        }

        public void FaturaGonder(string faturaNo, string email)
        {
            Console.WriteLine($"  [Fatura] '{faturaNo}' faturası {email} adresine gönderildi.");
        }
    }

    // Kargo sistemi
    public class KargoSistemi
    {
        public string KargoOlustur(string adres, string urunKodu)
        {
            string takipNo = $"TRK-{urunKodu}-{new Random().Next(1000, 9999)}";
            Console.WriteLine($"  [Kargo] Kargo oluşturuldu. Takip No: {takipNo}");
            Console.WriteLine($"  [Kargo] Teslimat adresi: {adres}");
            return takipNo;
        }

        public void KargoGonder(string takipNo)
        {
            Console.WriteLine($"  [Kargo] ✓ '{takipNo}' kargoya verildi. Tahmini: 2-3 iş günü.");
        }
    }

    // Bildirim sistemi
    public class BildirimSistemi
    {
        public void SMSGonder(string telefon, string mesaj)
        {
            Console.WriteLine($"  [SMS] {telefon} → '{mesaj}'");
        }

        public void EmailGonder(string email, string konu, string mesaj)
        {
            Console.WriteLine($"  [Email] {email} → Konu: '{konu}'");
        }
    }

    // ---------- FACADE SINIFI ----------

    // Tüm alt sistemleri basit bir arayüzde birleştirir
    public class SiparisFacade
    {
        // Alt sistem bileşenleri
        private readonly StokSistemi _stok;
        private readonly OdemeSistemi _odeme;
        private readonly FaturaSistemi _fatura;
        private readonly KargoSistemi _kargo;
        private readonly BildirimSistemi _bildirim;

        public SiparisFacade()
        {
            // Facade tüm alt sistemleri yönetir
            _stok = new StokSistemi();
            _odeme = new OdemeSistemi();
            _fatura = new FaturaSistemi();
            _kargo = new KargoSistemi();
            _bildirim = new BildirimSistemi();
        }

        // İstemciye sunulan tek ve basit metot
        // Tüm karmaşıklık burada gizlenir
        public bool SiparisVer(string urunKodu, int adet, string kartNo,
                                decimal tutar, string email, string telefon, string adres)
        {
            Console.WriteLine("\n[ Sipariş İşlemi Başladı ]");
            Console.WriteLine(new string('=', 45));

            // Adım 1: Stok kontrolü
            Console.WriteLine("1. Stok kontrol ediliyor...");
            if (!_stok.StokKontrol(urunKodu, adet))
            {
                Console.WriteLine("✗ Stok yetersiz!");
                return false;
            }

            // Adım 2: Ödeme al
            Console.WriteLine("2. Ödeme işlemi yapılıyor...");
            if (!_odeme.OdemeDogrula(kartNo, tutar))
            {
                Console.WriteLine("✗ Ödeme başarısız!");
                return false;
            }
            string odemeRef = _odeme.OdemeAl(tutar);

            // Adım 3: Stok düş
            Console.WriteLine("3. Stok güncelleniyor...");
            _stok.StokDus(urunKodu, adet);

            // Adım 4: Fatura oluştur ve gönder
            Console.WriteLine("4. Fatura oluşturuluyor...");
            string faturaNo = _fatura.FaturaOlustur(odemeRef, tutar);
            _fatura.FaturaGonder(faturaNo, email);

            // Adım 5: Kargo oluştur
            Console.WriteLine("5. Kargo hazırlanıyor...");
            string takipNo = _kargo.KargoOlustur(adres, urunKodu);
            _kargo.KargoGonder(takipNo);

            // Adım 6: Bildirimler gönder
            Console.WriteLine("6. Bildirimler gönderiliyor...");
            _bildirim.EmailGonder(email, "Siparişiniz Alındı",
                $"Sipariş takip numaranız: {takipNo}");
            _bildirim.SMSGonder(telefon,
                $"Siparişiniz alındı! Kargo takip: {takipNo}");

            Console.WriteLine(new string('=', 45));
            Console.WriteLine("✓ Sipariş başarıyla tamamlandı!\n");
            return true;
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Facade Deseni - Online Alışveriş ===");

            // İstemci sadece Facade ile konuşur
            // Alt sistemlerin hiçbirini bilmek zorunda değil!
            var siparis = new SiparisFacade();

            siparis.SiparisVer(
                urunKodu: "LAPTOP-001",
                adet: 1,
                kartNo: "4111111111111111",
                tutar: 24999.99m,
                email: "ahmet@example.com",
                telefon: "+90 555 123 4567",
                adres: "Atatürk Cad. No:5, İstanbul"
            );
        }
    }
}
