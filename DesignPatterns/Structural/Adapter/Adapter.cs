// =====================================================
// ADAPTER TASARIM DESENİ
// Amaç: Uyumsuz arayüzlere sahip sınıfların birlikte çalışmasını sağlar.
//        Bir sınıfın arayüzünü, istemcinin beklediği arayüze dönüştürür.
// Kullanım Yeri: Eski kod entegrasyonu, 3. parti kütüphane uyumu,
//                farklı veri formatı dönüşümleri (XML → JSON)
// =====================================================

namespace DesignPatterns.Structural.Adapter
{
    // ---------- İstemcinin Beklediği Arayüz ----------

    // Modern ödeme sistemi arayüzü (istemci bu arayüzü kullanıyor)
    public interface IModernOdemesistemi
    {
        bool OdemeYap(string alici, decimal tutar, string para_birimi);
        decimal BakiyeSorgula(string hesapNo);
    }

    // ---------- Uyarlanacak Eski Sistem (Adaptee) ----------

    // Eski banka sistemi - farklı metodlar kullanıyor, değiştiremiyoruz!
    public class EskiBankaSistemi
    {
        public int TransferGerceklestir(long gonderen, long alici, double miktar)
        {
            Console.WriteLine($"[ESKİ SİSTEM] Transfer: {gonderen} → {alici}, Miktar: {miktar:N2} TL");
            return 12345; // İşlem referans numarası
        }

        public double HesapBakiyesiGetir(long hesapNumarasi)
        {
            Console.WriteLine($"[ESKİ SİSTEM] Bakiye sorgulandı. Hesap: {hesapNumarasi}");
            return 15750.50; // Simüle edilmiş bakiye
        }
    }

    // ---------- Adapter Sınıfı ----------

    // Eski sistemi modern arayüze uyarlar
    public class BankaAdapter : IModernOdemesistemi
    {
        private readonly EskiBankaSistemi _eskiSistem;

        // Eski sistemi enjekte ederek sarar (Composition)
        public BankaAdapter(EskiBankaSistemi eskiSistem)
        {
            _eskiSistem = eskiSistem;
        }

        // Modern arayüz metodunu eski sisteme çevirir
        public bool OdemeYap(string alici, decimal tutar, string paraBirimi)
        {
            Console.WriteLine($"[ADAPTER] Modern çağrı → Eski sisteme dönüştürülüyor...");
            Console.WriteLine($"[ADAPTER] Alıcı IBAN → Hesap numarasına çevriliyor: {alici}");

            // Dönüşümler
            long gondererHesap = 1234567890L;
            long aliciHesap = long.Parse(alici.Replace("TR", "").Replace(" ", "").Substring(0, 10));
            double miktar = (double)tutar;

            // Para birimi dönüşümü
            if (paraBirimi != "TRY")
            {
                Console.WriteLine($"[ADAPTER] {paraBirimi} → TRY dönüşümü yapılıyor...");
                miktar *= paraBirimi == "USD" ? 32.5 : 35.0; // Simüle kur
            }

            int referansNo = _eskiSistem.TransferGerceklestir(gondererHesap, aliciHesap, miktar);
            Console.WriteLine($"[ADAPTER] İşlem başarılı! Referans: {referansNo}");
            return true;
        }

        public decimal BakiyeSorgula(string hesapNo)
        {
            Console.WriteLine($"[ADAPTER] Bakiye sorgusu → Eski sisteme yönlendiriliyor...");
            long hesapNumarasi = long.Parse(hesapNo.Replace("-", "").Substring(0, 10));
            double bakiye = _eskiSistem.HesapBakiyesiGetir(hesapNumarasi);
            return (decimal)bakiye; // double → decimal dönüşümü
        }
    }

    // ---------- İstemci Sınıf ----------

    // Sadece modern arayüzü bilir, eski sistemi umursamaz
    public class OdemeIslemcisi
    {
        private readonly IModernOdemesistemi _odemeSistemi;

        public OdemeIslemcisi(IModernOdemesistemi odemeSistemi)
        {
            _odemeSistemi = odemeSistemi;
        }

        public void FaturaOde(string aliciIBAN, decimal tutar)
        {
            Console.WriteLine($"\nFatura ödeniyor: {tutar:N2} TRY → {aliciIBAN}");
            bool basarili = _odemeSistemi.OdemeYap(aliciIBAN, tutar, "TRY");
            Console.WriteLine($"Ödeme sonucu: {(basarili ? "✓ Başarılı" : "✗ Başarısız")}");
        }

        public void BakiyeGoster(string hesapNo)
        {
            decimal bakiye = _odemeSistemi.BakiyeSorgula(hesapNo);
            Console.WriteLine($"Hesap Bakiyesi: {bakiye:N2} ₺");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Adapter Deseni ===\n");

            // Eski sistem - doğrudan değiştirilemez
            var eskiSistem = new EskiBankaSistemi();

            // Adapter, eski sistemi modern arayüze sarar
            IModernOdemesistemi adapter = new BankaAdapter(eskiSistem);

            // İstemci sadece modern arayüzle çalışır
            var islemci = new OdemeIslemcisi(adapter);

            islemci.BakiyeGoster("12345678901234");
            islemci.FaturaOde("TR33 0006 1005 1978 6457 8413 26", 1500.00m);
        }
    }
}
