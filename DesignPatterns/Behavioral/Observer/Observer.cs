// =====================================================
// OBSERVER TASARIM DESENİ
// Amaç: Bir nesnedeki (Subject) değişiklikleri, ona bağımlı
//        nesnelere (Observer) otomatik olarak bildirir.
//        "Yayın-Abone" (Publish-Subscribe) modeli olarak da bilinir.
// Kullanım Yeri: Olay sistemi, hisse senedi takibi,
//                sosyal medya bildirimleri, MVC'de View güncelleme
// =====================================================

namespace DesignPatterns.Behavioral.Observer
{
    // ---------- Observer Arayüzü ----------

    // Abone olan tüm nesnelerin uyması gereken sözleşme
    public interface IBorsaAbonesi
    {
        void HisseBildirimiAl(string hisseKodu, decimal eskiFiyat, decimal yeniFiyat);
        string AboneAdi { get; }
    }

    // ---------- Subject Arayüzü ----------

    // Yayıncı nesnenin sözleşmesi
    public interface IBorsa
    {
        void AboneEkle(IBorsaAbonesi abone);
        void AboneCikar(IBorsaAbonesi abone);
        void TumAbonelereHaber(string hisseKodu, decimal eskiFiyat, decimal yeniFiyat);
    }

    // ---------- Somut Subject (Yayıncı) ----------

    public class Borsa : IBorsa
    {
        // Abone listesi
        private readonly List<IBorsaAbonesi> _aboneler = new();

        // Hisse fiyatları
        private readonly Dictionary<string, decimal> _hisseFiyatlari = new()
        {
            { "THYAO", 245.50m },
            { "GARAN", 87.30m },
            { "ASELS", 412.00m },
            { "BIMAS", 620.75m }
        };

        public void AboneEkle(IBorsaAbonesi abone)
        {
            _aboneler.Add(abone);
            Console.WriteLine($"[Borsa] '{abone.AboneAdi}' borsa bildirimlerine abone oldu.");
        }

        public void AboneCikar(IBorsaAbonesi abone)
        {
            _aboneler.Remove(abone);
            Console.WriteLine($"[Borsa] '{abone.AboneAdi}' abonelikten çıktı.");
        }

        // Tüm aboneleri bilgilendir
        public void TumAbonelereHaber(string hisseKodu, decimal eskiFiyat, decimal yeniFiyat)
        {
            Console.WriteLine($"\n[Borsa] 📊 {hisseKodu}: {eskiFiyat:N2} → {yeniFiyat:N2} ₺ " +
                              $"({(yeniFiyat > eskiFiyat ? "▲" : "▼")} " +
                              $"{Math.Abs(yeniFiyat - eskiFiyat) / eskiFiyat * 100:N2}%)");

            foreach (var abone in _aboneler)
            {
                abone.HisseBildirimiAl(hisseKodu, eskiFiyat, yeniFiyat);
            }
        }

        // Fiyat güncelle ve aboneleri bilgilendir
        public void FiyatGuncelle(string hisseKodu, decimal yeniFiyat)
        {
            if (_hisseFiyatlari.TryGetValue(hisseKodu, out decimal eskiFiyat))
            {
                _hisseFiyatlari[hisseKodu] = yeniFiyat;
                TumAbonelereHaber(hisseKodu, eskiFiyat, yeniFiyat);
            }
        }
    }

    // ---------- Somut Observer'lar (Aboneler) ----------

    // Hisse portföyü takip eden yatırımcı
    public class Yatirimci : IBorsaAbonesi
    {
        public string AboneAdi { get; }
        private readonly Dictionary<string, int> _portfoy; // hisse → adet
        private decimal _karZarar = 0;

        public Yatirimci(string ad, Dictionary<string, int> portfoy)
        {
            AboneAdi = ad;
            _portfoy = portfoy;
        }

        public void HisseBildirimiAl(string hisseKodu, decimal eskiFiyat, decimal yeniFiyat)
        {
            if (_portfoy.TryGetValue(hisseKodu, out int adet))
            {
                decimal degisim = (yeniFiyat - eskiFiyat) * adet;
                _karZarar += degisim;
                string durum = degisim >= 0 ? "💰 KAR" : "📉 ZARAR";
                Console.WriteLine($"  [{AboneAdi}] {hisseKodu} x{adet} adet | " +
                                  $"{durum}: {degisim:+N2;-N2} ₺ | Toplam K/Z: {_karZarar:+N2;-N2} ₺");
            }
        }
    }

    // Belirli bir fiyat eşiği için alarm kuran bot
    public class FiyatAlarmBotu : IBorsaAbonesi
    {
        public string AboneAdi { get; }
        private readonly string _takipHisse;
        private readonly decimal _alarmFiyati;
        private readonly bool _yukseleAlarm; // true=yükselse, false=düşerse

        public FiyatAlarmBotu(string ad, string hisse, decimal fiyat, bool yukseleAlarm)
        {
            AboneAdi = ad;
            _takipHisse = hisse;
            _alarmFiyati = fiyat;
            _yukseleAlarm = yukseleAlarm;
        }

        public void HisseBildirimiAl(string hisseKodu, decimal eskiFiyat, decimal yeniFiyat)
        {
            if (hisseKodu != _takipHisse) return;

            bool tetiklendi = _yukseleAlarm
                ? yeniFiyat >= _alarmFiyati && eskiFiyat < _alarmFiyati
                : yeniFiyat <= _alarmFiyati && eskiFiyat > _alarmFiyati;

            if (tetiklendi)
            {
                Console.WriteLine($"  🔔 [{AboneAdi}] ALARM! {hisseKodu} = {yeniFiyat:N2} ₺ " +
                                  $"| Eşik: {_alarmFiyati:N2} ₺ {(_yukseleAlarm ? "aşıldı ▲" : "altına düştü ▼")}");
            }
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Observer Deseni - Borsa Takip Sistemi ===\n");

            var borsa = new Borsa();

            // Yatırımcılar abone olur
            var yatirimci1 = new Yatirimci("Ahmet Bey",
                new Dictionary<string, int> { { "THYAO", 100 }, { "GARAN", 200 } });

            var yatirimci2 = new Yatirimci("Fatma Hanım",
                new Dictionary<string, int> { { "ASELS", 50 }, { "THYAO", 30 } });

            var alarm1 = new FiyatAlarmBotu("THY-Alarm", "THYAO", 250.00m, yukseleAlarm: true);
            var alarm2 = new FiyatAlarmBotu("Garanti-Alarm", "GARAN", 85.00m, yukseleAlarm: false);

            borsa.AboneEkle(yatirimci1);
            borsa.AboneEkle(yatirimci2);
            borsa.AboneEkle(alarm1);
            borsa.AboneEkle(alarm2);

            Console.WriteLine("\n--- Fiyat Değişimleri ---");
            borsa.FiyatGuncelle("THYAO", 252.30m); // Alarm tetiklenmeli!
            borsa.FiyatGuncelle("GARAN", 83.50m);   // Alarm tetiklenmeli!
            borsa.FiyatGuncelle("ASELS", 425.00m);

            // Abone çık
            Console.WriteLine();
            borsa.AboneCikar(yatirimci1);
            borsa.FiyatGuncelle("THYAO", 248.00m); // Ahmet Bey artık bildirim almaz
        }
    }
}
