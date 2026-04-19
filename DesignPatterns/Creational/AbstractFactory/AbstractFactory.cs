// =====================================================
// ABSTRACT FACTORY TASARIM DESENİ
// Amaç: Birbirleriyle ilişkili nesne ailelerini,
//        somut sınıfları belirtmeden oluşturmak için arayüz sağlar.
// Kullanım Yeri: Tema/arayüz değişimi, platform bağımsız UI kütüphaneleri
// =====================================================

namespace DesignPatterns.Creational.AbstractFactory
{
    // ---------- Ürün Arayüzleri ----------

    // Tüm butonların uyması gereken arayüz
    public interface IButon
    {
        void Render();
        void TiklamaOlayi();
    }

    // Tüm metin kutularının uyması gereken arayüz
    public interface IMetinKutusu
    {
        void Render();
        void MetinGir(string metin);
    }

    // Tüm onay kutularının uyması gereken arayüz
    public interface IOnayKutusu
    {
        void Render();
        void Sec(bool durum);
    }

    // ---------- Windows Teması Ürünleri ----------

    public class WindowsButon : IButon
    {
        public void Render() => Console.WriteLine("[Windows] Buton çizildi. (Mavi köşeli görünüm)");
        public void TiklamaOlayi() => Console.WriteLine("[Windows] Buton tıklandı! Animasyon oynatılıyor...");
    }

    public class WindowsMetinKutusu : IMetinKutusu
    {
        public void Render() => Console.WriteLine("[Windows] Metin kutusu çizildi. (Beyaz arka plan, çerçeveli)");
        public void MetinGir(string metin) => Console.WriteLine($"[Windows] Girilen metin: '{metin}'");
    }

    public class WindowsOnayKutusu : IOnayKutusu
    {
        public void Render() => Console.WriteLine("[Windows] Onay kutusu çizildi. (Kare şeklinde)");
        public void Sec(bool durum) => Console.WriteLine($"[Windows] Onay kutusu: {(durum ? "✓ Seçildi" : "☐ Kaldırıldı")}");
    }

    // ---------- MacOS Teması Ürünleri ----------

    public class MacButon : IButon
    {
        public void Render() => Console.WriteLine("[MacOS] Buton çizildi. (Yuvarlak köşeli, gri tonlu)");
        public void TiklamaOlayi() => Console.WriteLine("[MacOS] Buton tıklandı! Hafif efekt gösterildi...");
    }

    public class MacMetinKutusu : IMetinKutusu
    {
        public void Render() => Console.WriteLine("[MacOS] Metin kutusu çizildi. (Minimal tasarım, gri kenarlık)");
        public void MetinGir(string metin) => Console.WriteLine($"[MacOS] Girilen metin: '{metin}'");
    }

    public class MacOnayKutusu : IOnayKutusu
    {
        public void Render() => Console.WriteLine("[MacOS] Onay kutusu çizildi. (Yuvarlak, yeşil tik)");
        public void Sec(bool durum) => Console.WriteLine($"[MacOS] Onay kutusu: {(durum ? "● Seçildi" : "○ Kaldırıldı")}");
    }

    // ---------- Soyut Fabrika Arayüzü ----------

    // Birbirleriyle uyumlu UI bileşen ailesi üretir
    public interface IUIFabrika
    {
        IButon ButonOlustur();
        IMetinKutusu MetinKutusuOlustur();
        IOnayKutusu OnayKutusuOlustur();
    }

    // ---------- Somut Fabrikalar ----------

    // Windows temalı bileşenler üretir
    public class WindowsFabrika : IUIFabrika
    {
        public IButon ButonOlustur() => new WindowsButon();
        public IMetinKutusu MetinKutusuOlustur() => new WindowsMetinKutusu();
        public IOnayKutusu OnayKutusuOlustur() => new WindowsOnayKutusu();
    }

    // MacOS temalı bileşenler üretir
    public class MacFabrika : IUIFabrika
    {
        public IButon ButonOlustur() => new MacButon();
        public IMetinKutusu MetinKutusuOlustur() => new MacMetinKutusu();
        public IOnayKutusu OnayKutusuOlustur() => new MacOnayKutusu();
    }

    // ---------- İstemci Sınıf ----------

    // Fabrikayı kullanarak UI oluşturur - hangi tema olduğunu bilmez
    public class UygulamaUI
    {
        private readonly IButon _buton;
        private readonly IMetinKutusu _metinKutusu;
        private readonly IOnayKutusu _onayKutusu;

        public UygulamaUI(IUIFabrika fabrika)
        {
            // Fabrika üzerinden uyumlu bileşenler alınır
            _buton = fabrika.ButonOlustur();
            _metinKutusu = fabrika.MetinKutusuOlustur();
            _onayKutusu = fabrika.OnayKutusuOlustur();
        }

        public void Render()
        {
            Console.WriteLine("--- Arayüz Render Ediliyor ---");
            _buton.Render();
            _metinKutusu.Render();
            _onayKutusu.Render();
        }

        public void EtkilesimSimulasyonu()
        {
            Console.WriteLine("--- Kullanıcı Etkileşimi ---");
            _buton.TiklamaOlayi();
            _metinKutusu.MetinGir("Merhaba Dünya");
            _onayKutusu.Sec(true);
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Abstract Factory Deseni ===\n");

            // İşletim sistemine göre fabrika seçimi
            string isletimSistemi = "Windows"; // Dinamik olarak değişebilir

            IUIFabrika fabrika = isletimSistemi switch
            {
                "Windows" => new WindowsFabrika(),
                "Mac"     => new MacFabrika(),
                _         => throw new Exception("Desteklenmeyen işletim sistemi!")
            };

            var uygulama = new UygulamaUI(fabrika);
            uygulama.Render();
            Console.WriteLine();
            uygulama.EtkilesimSimulasyonu();

            Console.WriteLine("\n--- Mac temasına geçiliyor ---\n");
            var macUygulama = new UygulamaUI(new MacFabrika());
            macUygulama.Render();
        }
    }
}
