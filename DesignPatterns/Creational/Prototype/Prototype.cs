// =====================================================
// PROTOTYPE TASARIM DESENİ
// Amaç: Mevcut nesneleri kopyalayarak (klonlayarak) yeni nesneler oluşturur.
//        Pahalı nesne yaratma işlemlerinde performans kazancı sağlar.
// Kullanım Yeri: Belge şablonları, oyun karakteri kopyalama,
//                veritabanından yüklenen nesnelerin klonlanması
// =====================================================

namespace DesignPatterns.Creational.Prototype
{
    // ---------- Prototype Arayüzü ----------

    // Klonlanabilir nesneler bu arayüzü uygular
    public interface IKlonlanabilir<T>
    {
        T DerinKopya();  // Derin kopyalama (tüm referanslar yeni oluşturulur)
        T YuzeyselKopya(); // Yüzeysel kopyalama (referanslar paylaşılır)
    }

    // ---------- İç İçe Sınıf (Referans Türü) ----------

    // Adres - referans türü olduğu için derin kopyada önemli
    public class Adres
    {
        public string Sehir { get; set; }
        public string Ulke { get; set; }

        public Adres(string sehir, string ulke)
        {
            Sehir = sehir;
            Ulke = ulke;
        }

        public override string ToString() => $"{Sehir}, {Ulke}";
    }

    // ---------- Somut Prototype Sınıfı ----------

    public class Calisan : IKlonlanabilir<Calisan>
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Departman { get; set; }
        public double Maas { get; set; }
        public List<string> Yetenekler { get; set; }
        public Adres Adres { get; set; }

        public Calisan(int id, string ad, string departman, double maas, Adres adres)
        {
            Id = id;
            Ad = ad;
            Departman = departman;
            Maas = maas;
            Adres = adres;
            Yetenekler = new List<string>();
        }

        // Derin Kopya: Tüm referans türleri de yeniden oluşturulur
        public Calisan DerinKopya()
        {
            var kopyaCalisan = new Calisan(Id, Ad, Departman, Maas,
                new Adres(Adres.Sehir, Adres.Ulke)); // Adres yeni nesne

            // Liste de yeni kopyalanır
            kopyaCalisan.Yetenekler = new List<string>(Yetenekler);

            return kopyaCalisan;
        }

        // Yüzeysel Kopya: Referans türleri paylaşılır (değişim her ikisini etkiler)
        public Calisan YuzeyselKopya()
        {
            return (Calisan)this.MemberwiseClone(); // C# dahili yüzeysel kopya
        }

        public void BilgiGoster()
        {
            Console.WriteLine($"ID: {Id} | Ad: {Ad,-15} | Departman: {Departman,-12} | " +
                              $"Maaş: {Maas,8:N0} ₺ | Adres: {Adres}");
            Console.WriteLine($"  Yetenekler: [{string.Join(", ", Yetenekler)}]");
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Prototype Deseni ===\n");

            // Orijinal çalışan nesnesi
            var orijinal = new Calisan(1, "Ahmet Yılmaz", "Yazılım", 25000,
                new Adres("İstanbul", "Türkiye"));
            orijinal.Yetenekler.AddRange(new[] { "C#", "SQL", "Azure" });

            Console.WriteLine("--- Orijinal Çalışan ---");
            orijinal.BilgiGoster();

            // ---- Derin Kopya Testi ----
            Console.WriteLine("\n--- Derin Kopya ---");
            Calisan derinKopya = orijinal.DerinKopya();
            derinKopya.Id = 2;
            derinKopya.Ad = "Mehmet Kaya";
            derinKopya.Adres.Sehir = "Ankara";      // Orijinali etkilemez!
            derinKopya.Yetenekler.Add("Docker");      // Orijinali etkilemez!
            derinKopya.Maas = 28000;

            Console.WriteLine("Derin kopya (değiştirildi):");
            derinKopya.BilgiGoster();
            Console.WriteLine("Orijinal (etkilenmedi mi?):");
            orijinal.BilgiGoster();

            // ---- Yüzeysel Kopya Testi ----
            Console.WriteLine("\n--- Yüzeysel Kopya ---");
            Calisan yuzeyselKopya = orijinal.YuzeyselKopya();
            yuzeyselKopya.Id = 3;
            yuzeyselKopya.Ad = "Ayşe Demir";
            yuzeyselKopya.Adres.Sehir = "İzmir";   // DİKKAT: Orijinali de etkiler!
            yuzeyselKopya.Yetenekler.Add("Python"); // DİKKAT: Orijinali de etkiler!

            Console.WriteLine("Yüzeysel kopya (değiştirildi):");
            yuzeyselKopya.BilgiGoster();
            Console.WriteLine("Orijinal (etkilendi mi?):");
            orijinal.BilgiGoster();
        }
    }
}
