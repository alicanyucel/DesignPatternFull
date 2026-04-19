// =====================================================
// BRIDGE TASARIM DESENİ
// Amaç: Soyutlamayı (abstraction) implementasyondan ayırır.
//        Her ikisi de bağımsız olarak değişebilir/genişleyebilir.
// Kullanım Yeri: Farklı platformlarda çalışan uygulamalar,
//                şekil-renk gibi iki boyutlu hiyerarşiler
// =====================================================

namespace DesignPatterns.Structural.Bridge
{
    // ---------- Implementasyon Arayüzü (Implementor) ----------

    // Mesaj gönderme kanalı soyutlaması
    public interface IMesajKanali
    {
        void MesajGonder(string alici, string konu, string icerik);
        string KanalAdi { get; }
    }

    // ---------- Somut Implementasyonlar ----------

    // E-posta kanalı
    public class EmailKanali : IMesajKanali
    {
        public string KanalAdi => "E-Posta";

        public void MesajGonder(string alici, string konu, string icerik)
        {
            Console.WriteLine($"  📧 [EMAIL] Gönderiliyor...");
            Console.WriteLine($"     Alıcı : {alici}");
            Console.WriteLine($"     Konu  : {konu}");
            Console.WriteLine($"     İçerik: {icerik[..Math.Min(50, icerik.Length)]}...");
        }
    }

    // SMS kanalı
    public class SMSKanali : IMesajKanali
    {
        public string KanalAdi => "SMS";

        public void MesajGonder(string alici, string konu, string icerik)
        {
            // SMS'te konu yok, karakter sınırı var
            string kisaIcerik = icerik.Length > 160 ? icerik[..160] + "..." : icerik;
            Console.WriteLine($"  📱 [SMS] Gönderiliyor...");
            Console.WriteLine($"     Alıcı  : {alici}");
            Console.WriteLine($"     Mesaj  : {kisaIcerik}");
        }
    }

    // Push bildirim kanalı
    public class PushBildirimKanali : IMesajKanali
    {
        public string KanalAdi => "Push Bildirim";

        public void MesajGonder(string alici, string konu, string icerik)
        {
            Console.WriteLine($"  🔔 [PUSH] Gönderiliyor...");
            Console.WriteLine($"     Cihaz : {alici}");
            Console.WriteLine($"     Başlık: {konu}");
            Console.WriteLine($"     Metin : {icerik[..Math.Min(40, icerik.Length)]}");
        }
    }

    // Slack kanalı
    public class SlackKanali : IMesajKanali
    {
        public string KanalAdi => "Slack";

        public void MesajGonder(string alici, string konu, string icerik)
        {
            Console.WriteLine($"  💬 [SLACK] Gönderiliyor...");
            Console.WriteLine($"     Kanal : #{alici}");
            Console.WriteLine($"     *{konu}*");
            Console.WriteLine($"     {icerik}");
        }
    }

    // ---------- Soyutlama Hiyerarşisi (Abstraction) ----------

    // Bildirim türü - kanalı bridge ile kullanır
    public abstract class Bildirim
    {
        // İmplementasyon referansı - Bridge bağlantısı
        protected IMesajKanali _kanal;

        protected Bildirim(IMesajKanali kanal)
        {
            _kanal = kanal;
        }

        // Kanal çalışma zamanında değiştirilebilir
        public void KanalDegistir(IMesajKanali yeniKanal)
        {
            Console.WriteLine($"  Kanal değiştirildi: {_kanal.KanalAdi} → {yeniKanal.KanalAdi}");
            _kanal = yeniKanal;
        }

        // Alt sınıflar bu metodu implement eder
        public abstract void Gonder(string alici, string mesaj);
    }

    // ---------- Rafine Soyutlamalar ----------

    // Acil durum bildirimi
    public class AcilBildirim : Bildirim
    {
        public AcilBildirim(IMesajKanali kanal) : base(kanal) { }

        public override void Gonder(string alici, string mesaj)
        {
            Console.WriteLine($"\n🚨 ACİL BİLDİRİM ({_kanal.KanalAdi})");
            _kanal.MesajGonder(alici, "⚠️ ACİL DURUM UYARISI", $"[ACİL] {mesaj}");
        }
    }

    // Normal bildirim
    public class NormalBildirim : Bildirim
    {
        public NormalBildirim(IMesajKanali kanal) : base(kanal) { }

        public override void Gonder(string alici, string mesaj)
        {
            Console.WriteLine($"\nℹ️  NORMAL BİLDİRİM ({_kanal.KanalAdi})");
            _kanal.MesajGonder(alici, "Bilgilendirme", mesaj);
        }
    }

    // Promosyon bildirimi
    public class PromosyonBildirim : Bildirim
    {
        public PromosyonBildirim(IMesajKanali kanal) : base(kanal) { }

        public override void Gonder(string alici, string mesaj)
        {
            Console.WriteLine($"\n🎁 PROMOSYON BİLDİRİMİ ({_kanal.KanalAdi})");
            _kanal.MesajGonder(alici, "Özel Fırsat!", $"🎉 {mesaj} 🛍️ Fırsatı Kaçırma!");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Bridge Deseni - Bildirim Sistemi ===");

            // Acil bildirim → SMS kanalı
            Bildirim acil = new AcilBildirim(new SMSKanali());
            acil.Gonder("+90 555 123 4567",
                "Sunucu yanıt vermiyor! Hemen müdahale gerekli.");

            // Normal bildirim → E-posta kanalı
            Bildirim normal = new NormalBildirim(new EmailKanali());
            normal.Gonder("kullanici@sirket.com",
                "Haftalık sistem raporu hazır. Detaylar için sisteme giriş yapınız.");

            // Promosyon → Push bildirim
            Bildirim promosyon = new PromosyonBildirim(new PushBildirimKanali());
            promosyon.Gonder("device_token_abc123",
                "%50 indirim! Bugün sona eriyor.");

            // Kanalı çalışma zamanında değiştir (Bridge'in gücü!)
            Console.WriteLine("\n--- Kanal Değişimi (Runtime) ---");
            acil.KanalDegistir(new SlackKanali());
            acil.Gonder("devops-alerts",
                "Kritik hata tespit edildi. Tüm sistem yöneticileri bilgilendirilmelidir.");
        }
    }
}
