// =====================================================
// MEDIATOR TASARIM DESENİ
// Amaç: Nesnelerin birbirleriyle doğrudan haberleşmesini engelleyerek
//        aralarındaki bağımlılığı azaltır. Merkezi iletişim noktası.
// Kullanım Yeri: Chat uygulamaları, hava trafik kontrolü,
//                UI bileşenleri arası iletişim, event bus sistemi
// =====================================================

namespace DesignPatterns.Behavioral.Mediator
{
    // ---------- Mediator Arayüzü ----------

    public interface ISohbetMediatoru
    {
        void MesajGonder(string mesaj, Kullanici gonderen, string? aliciAdi = null);
        void KullaniciKaydet(Kullanici kullanici);
        void KullaniciCikar(string kullaniciAdi);
        IReadOnlyList<string> CevrimicKullanicilariGetir();
    }

    // ---------- Somut Mediator ----------

    // Sohbet odası - tüm iletişimi yönetir
    public class SohbetOdasi : ISohbetMediatoru
    {
        private readonly Dictionary<string, Kullanici> _kullanicilar = new();
        private readonly string _odaAdi;

        public SohbetOdasi(string odaAdi)
        {
            _odaAdi = odaAdi;
            Console.WriteLine($"[Oda: {_odaAdi}] Sohbet odası oluşturuldu.");
        }

        public void KullaniciKaydet(Kullanici kullanici)
        {
            _kullanicilar[kullanici.Ad] = kullanici;
            kullanici.Mediator = this;
            Console.WriteLine($"[Oda: {_odaAdi}] ✅ '{kullanici.Ad}' odaya katıldı.");

            // Odaya katılım bildirimi gönder
            MesajGonder($"'{kullanici.Ad}' odaya katıldı 👋", kullanici);
        }

        public void KullaniciCikar(string kullaniciAdi)
        {
            if (_kullanicilar.TryGetValue(kullaniciAdi, out var kullanici))
            {
                _kullanicilar.Remove(kullaniciAdi);
                MesajGonder($"'{kullaniciAdi}' odadan ayrıldı 👋", kullanici);
                Console.WriteLine($"[Oda: {_odaAdi}] ❌ '{kullaniciAdi}' odadan ayrıldı.");
            }
        }

        // Mesaj dağıtım merkezi
        public void MesajGonder(string mesaj, Kullanici gonderen, string? aliciAdi = null)
        {
            if (aliciAdi != null)
            {
                // Özel mesaj (DM)
                if (_kullanicilar.TryGetValue(aliciAdi, out var alici))
                {
                    alici.MesajAl($"[DM'den {gonderen.Ad}]: {mesaj}");
                }
                else
                {
                    Console.WriteLine($"  ⚠️  '{aliciAdi}' çevrimiçi değil.");
                }
            }
            else
            {
                // Herkese yayınla (broadcast)
                foreach (var (ad, kullanici) in _kullanicilar)
                {
                    if (ad != gonderen.Ad) // Gönderene tekrar gönderme
                    {
                        kullanici.MesajAl($"[{gonderen.Ad}]: {mesaj}");
                    }
                }
            }
        }

        public IReadOnlyList<string> CevrimicKullanicilariGetir()
        {
            return _kullanicilar.Keys.ToList();
        }
    }

    // ---------- Colleague (Katılımcı) ----------

    // Mediator üzerinden iletişim kuran kullanıcı
    public class Kullanici
    {
        public string Ad { get; }
        public ISohbetMediatoru? Mediator { get; set; }

        // Mesaj geçmişi
        private readonly List<string> _mesajGecmisi = new();

        public Kullanici(string ad)
        {
            Ad = ad;
        }

        // Herkese mesaj gönder
        public void MesajYayinla(string mesaj)
        {
            Console.WriteLine($"\n  💬 {Ad} (Herkese): \"{mesaj}\"");
            Mediator?.MesajGonder(mesaj, this);
        }

        // Özel mesaj gönder
        public void OzelMesajGonder(string aliciAdi, string mesaj)
        {
            Console.WriteLine($"\n  🔒 {Ad} → {aliciAdi} (Özel): \"{mesaj}\"");
            Mediator?.MesajGonder(mesaj, this, aliciAdi);
        }

        // Mesaj al (Mediator çağırır)
        public void MesajAl(string mesaj)
        {
            _mesajGecmisi.Add(mesaj);
            Console.WriteLine($"    📩 [{Ad}] {mesaj}");
        }

        public void MesajGecmisiniGoster()
        {
            Console.WriteLine($"\n  📋 [{Ad}] Mesaj geçmişi ({_mesajGecmisi.Count} mesaj):");
            foreach (var msg in _mesajGecmisi)
                Console.WriteLine($"     {msg}");
        }

        public void CevrimiciKullanicilariGoster()
        {
            var liste = Mediator?.CevrimicKullanicilariGetir() ?? new List<string>();
            Console.WriteLine($"  👥 Çevrimiçi kullanıcılar: {string.Join(", ", liste)}");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Mediator Deseni - Sohbet Uygulaması ===\n");

            // Mediator oluştur
            var oda = new SohbetOdasi("Genel Sohbet");

            // Kullanıcılar oluştur (birbirlerini bilmezler - sadece mediator'ı bilirler)
            var ahmet = new Kullanici("Ahmet");
            var fatma = new Kullanici("Fatma");
            var mehmet = new Kullanici("Mehmet");
            var zeynep = new Kullanici("Zeynep");

            Console.WriteLine("\n--- Kullanıcılar Katılıyor ---");
            oda.KullaniciKaydet(ahmet);
            oda.KullaniciKaydet(fatma);
            oda.KullaniciKaydet(mehmet);
            oda.KullaniciKaydet(zeynep);

            Console.WriteLine("\n--- Genel Mesajlaşma ---");
            ahmet.CevrimiciKullanicilariGoster();
            ahmet.MesajYayinla("Merhaba herkese! 👋");
            fatma.MesajYayinla("Hey! Nasılsınız?");

            Console.WriteLine("\n--- Özel Mesajlaşma ---");
            ahmet.OzelMesajGonder("Fatma", "Toplantı saat 3'te, unutma!");
            zeynep.OzelMesajGonder("Mehmet", "Raporu bana iletir misin?");

            Console.WriteLine("\n--- Kullanıcı Ayrılıyor ---");
            oda.KullaniciCikar("Mehmet");
            fatma.MesajYayinla("Mehmet gitti, iyi çalışmalar!");

            Console.WriteLine("\n--- Mesaj Geçmişi ---");
            fatma.MesajGecmisiniGoster();
        }
    }
}
