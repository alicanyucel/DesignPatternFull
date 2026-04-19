// =====================================================
// COMPOSITE TASARIM DESENİ
// Amaç: Nesneleri ağaç yapısında düzenleyerek tek tek nesnelerle
//        nesne gruplarını aynı şekilde ele almayı sağlar.
// Kullanım Yeri: Dosya/klasör sistemi, organizasyon şeması,
//                GUI bileşen ağacı, menü yapıları
// =====================================================

namespace DesignPatterns.Structural.Composite
{
    // ---------- Bileşen Arayüzü ----------

    // Hem yaprak (dosya) hem dal (klasör) için ortak arayüz
    public abstract class DosyaSistemiOgesi
    {
        public string Ad { get; protected set; }

        protected DosyaSistemiOgesi(string ad)
        {
            Ad = ad;
        }

        // Her öğe boyutunu bildirir
        public abstract long BoyutHesapla();

        // Her öğe kendini gösterir (girintili)
        public abstract void Goster(int girinti = 0);
    }

    // ---------- Yaprak (Leaf) - Dosya ----------

    // Altında başka öğe bulunduramaz
    public class Dosya : DosyaSistemiOgesi
    {
        public long Boyut { get; }
        public string Uzanti { get; }

        public Dosya(string ad, long boyutByte) : base(ad)
        {
            Boyut = boyutByte;
            Uzanti = Path.GetExtension(ad).ToUpper();
        }

        public override long BoyutHesapla() => Boyut;

        public override void Goster(int girinti = 0)
        {
            string bosluk = new string(' ', girinti * 4);
            string ikon = Uzanti switch
            {
                ".CS"   => "📄",
                ".TXT"  => "📝",
                ".PNG"  => "🖼️",
                ".JPG"  => "🖼️",
                ".PDF"  => "📕",
                ".MP4"  => "🎬",
                ".ZIP"  => "🗜️",
                _       => "📃"
            };
            Console.WriteLine($"{bosluk}{ikon} {Ad} ({BoyutFormat(Boyut)})");
        }

        private string BoyutFormat(long bayt)
        {
            if (bayt >= 1_048_576) return $"{bayt / 1_048_576.0:N1} MB";
            if (bayt >= 1024) return $"{bayt / 1024.0:N1} KB";
            return $"{bayt} B";
        }
    }

    // ---------- Dal (Composite) - Klasör ----------

    // Altında başka dosya veya klasör barındırabilir
    public class Klasor : DosyaSistemiOgesi
    {
        // Alt öğelerin listesi - hem Dosya hem Klasör olabilir
        private readonly List<DosyaSistemiOgesi> _icerik = new();

        public Klasor(string ad) : base(ad) { }

        // Alt öğe ekle
        public void Ekle(DosyaSistemiOgesi oge)
        {
            _icerik.Add(oge);
        }

        // Alt öğe çıkar
        public void Cikar(DosyaSistemiOgesi oge)
        {
            _icerik.Remove(oge);
        }

        // Tüm alt öğelerin boyutunu toplar (recursive)
        public override long BoyutHesapla()
        {
            return _icerik.Sum(oge => oge.BoyutHesapla());
        }

        // Ağaç yapısını girintili gösterir (recursive)
        public override void Goster(int girinti = 0)
        {
            string bosluk = new string(' ', girinti * 4);
            long toplamBoyut = BoyutHesapla();
            Console.WriteLine($"{bosluk}📁 {Ad}/ ({toplamBoyut / 1024.0:N1} KB, {_icerik.Count} öğe)");

            // Her alt öğeyi bir seviye girintili göster
            foreach (var oge in _icerik)
            {
                oge.Goster(girinti + 1);
            }
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Composite Deseni - Dosya Sistemi ===\n");

            // Ağaç yapısı oluştur
            var kok = new Klasor("C:/Projeler");

            // WebProjesi klasörü
            var webProjesi = new Klasor("WebProjesi");
            webProjesi.Ekle(new Dosya("index.cs", 4_200));
            webProjesi.Ekle(new Dosya("Program.cs", 8_500));
            webProjesi.Ekle(new Dosya("README.txt", 1_200));

            var staticKlasor = new Klasor("wwwroot");
            staticKlasor.Ekle(new Dosya("logo.png", 245_000));
            staticKlasor.Ekle(new Dosya("style.css", 12_300));
            staticKlasor.Ekle(new Dosya("app.js", 38_000));
            webProjesi.Ekle(staticKlasor);

            // Belgeler klasörü
            var belgeler = new Klasor("Belgeler");
            belgeler.Ekle(new Dosya("teknik-dokumanlar.pdf", 1_500_000));
            belgeler.Ekle(new Dosya("sunum.pdf", 3_200_000));
            belgeler.Ekle(new Dosya("toplanti-notlari.txt", 5_600));

            // Medya klasörü
            var medya = new Klasor("Medya");
            medya.Ekle(new Dosya("tanitim-videosu.mp4", 125_000_000));
            medya.Ekle(new Dosya("ekran-goruntusu.jpg", 840_000));

            // Kök klasöre ekle
            kok.Ekle(webProjesi);
            kok.Ekle(belgeler);
            kok.Ekle(medya);
            kok.Ekle(new Dosya("lisans.txt", 3_400));

            // Ağacı göster
            kok.Goster();

            Console.WriteLine($"\nToplam Boyut: {kok.BoyutHesapla() / 1_048_576.0:N2} MB");
        }
    }
}
