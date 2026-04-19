// =====================================================
// COMMAND TASARIM DESENİ
// Amaç: Bir isteği nesne olarak kapsüller. Geri alma (Undo),
//        yeniden yapma (Redo), kuyruk ve loglama desteği sağlar.
// Kullanım Yeri: Metin editörü (Ctrl+Z), işlem geçmişi,
//                işlem kuyrukları, makro kayıt/oynatma
// =====================================================

namespace DesignPatterns.Behavioral.Command
{
    // ---------- Komut Arayüzü ----------

    public interface IKomut
    {
        void Calistir();
        void GeriAl();        // Undo desteği
        string KomutAdi { get; }
    }

    // ---------- Alıcı (Receiver) - İşi Yapan ----------

    // Metin belgesi - komutların üzerinde çalıştığı nesne
    public class MetinBelgesi
    {
        private string _icerik = "";

        public string Icerik => _icerik;

        public void MetinEkle(string metin)
        {
            _icerik += metin;
        }

        public void MetinSil(int karaterSayisi)
        {
            if (karaterSayisi > _icerik.Length)
                karaterSayisi = _icerik.Length;
            _icerik = _icerik[..^karaterSayisi];
        }

        public void MetinDegistir(string eskiMetin, string yeniMetin)
        {
            _icerik = _icerik.Replace(eskiMetin, yeniMetin);
        }

        public void BelgeGoster()
        {
            Console.WriteLine($"  📄 Belge: \"{_icerik}\"");
        }
    }

    // ---------- Somut Komutlar ----------

    // Metin ekleme komutu
    public class MetinEkleKomutu : IKomut
    {
        public string KomutAdi => "Metin Ekle";
        private readonly MetinBelgesi _belge;
        private readonly string _eklenecekMetin;

        public MetinEkleKomutu(MetinBelgesi belge, string metin)
        {
            _belge = belge;
            _eklenecekMetin = metin;
        }

        public void Calistir()
        {
            _belge.MetinEkle(_eklenecekMetin);
            Console.WriteLine($"  [+] '{_eklenecekMetin}' eklendi.");
        }

        public void GeriAl()
        {
            _belge.MetinSil(_eklenecekMetin.Length);
            Console.WriteLine($"  [↩] '{_eklenecekMetin}' ekleme geri alındı.");
        }
    }

    // Metin silme komutu
    public class MetinSilKomutu : IKomut
    {
        public string KomutAdi => "Metin Sil";
        private readonly MetinBelgesi _belge;
        private readonly int _silinecekKarakter;
        private string _silinenMetin = ""; // Geri alma için sakla

        public MetinSilKomutu(MetinBelgesi belge, int karaterSayisi)
        {
            _belge = belge;
            _silinecekKarakter = karaterSayisi;
        }

        public void Calistir()
        {
            // Silmeden önce ileride geri almak için sakla
            string icerik = _belge.Icerik;
            _silinenMetin = icerik.Length >= _silinecekKarakter
                ? icerik[^_silinecekKarakter..]
                : icerik;

            _belge.MetinSil(_silinecekKarakter);
            Console.WriteLine($"  [-] {_silinecekKarakter} karakter silindi: '{_silinenMetin}'");
        }

        public void GeriAl()
        {
            _belge.MetinEkle(_silinenMetin);
            Console.WriteLine($"  [↩] Silinen '{_silinenMetin}' geri getirildi.");
        }
    }

    // Metin değiştirme komutu
    public class MetinDegistirKomutu : IKomut
    {
        public string KomutAdi => "Metin Değiştir";
        private readonly MetinBelgesi _belge;
        private readonly string _eskiMetin;
        private readonly string _yeniMetin;

        public MetinDegistirKomutu(MetinBelgesi belge, string eskiMetin, string yeniMetin)
        {
            _belge = belge;
            _eskiMetin = eskiMetin;
            _yeniMetin = yeniMetin;
        }

        public void Calistir()
        {
            _belge.MetinDegistir(_eskiMetin, _yeniMetin);
            Console.WriteLine($"  [~] '{_eskiMetin}' → '{_yeniMetin}' değiştirildi.");
        }

        public void GeriAl()
        {
            _belge.MetinDegistir(_yeniMetin, _eskiMetin);
            Console.WriteLine($"  [↩] '{_yeniMetin}' → '{_eskiMetin}' değişiklik geri alındı.");
        }
    }

    // ---------- Invoker (Tetikleyici) - Editör ----------

    // Komutları çalıştırır ve geçmişi yönetir
    public class MetinEditoru
    {
        private readonly MetinBelgesi _belge = new();
        private readonly Stack<IKomut> _gecmis = new();    // Undo stack
        private readonly Stack<IKomut> _ileriGecmis = new(); // Redo stack

        // Komutu çalıştır ve geçmişe ekle
        public void KomutCalistir(IKomut komut)
        {
            komut.Calistir();
            _gecmis.Push(komut);
            _ileriGecmis.Clear(); // Yeni eylem → redo geçmişini temizle
            _belge.BelgeGoster();
        }

        // Son komutu geri al (Ctrl+Z)
        public void GeriAl()
        {
            if (_gecmis.Count == 0)
            {
                Console.WriteLine("  ℹ️  Geri alınacak işlem yok.");
                return;
            }

            IKomut komut = _gecmis.Pop();
            komut.GeriAl();
            _ileriGecmis.Push(komut); // İleri alma için sakla
            _belge.BelgeGoster();
        }

        // Geri alınan komutu yeniden uygula (Ctrl+Y)
        public void YenidenYap()
        {
            if (_ileriGecmis.Count == 0)
            {
                Console.WriteLine("  ℹ️  Yeniden yapılacak işlem yok.");
                return;
            }

            IKomut komut = _ileriGecmis.Pop();
            komut.Calistir();
            _gecmis.Push(komut);
            _belge.BelgeGoster();
        }

        public void GecmisGoster()
        {
            Console.WriteLine($"  📋 İşlem geçmişi ({_gecmis.Count} adım): " +
                              string.Join(" → ", _gecmis.Select(k => k.KomutAdi).Reverse()));
        }
    }

    // ---- Kullanım Örneği ----
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Command Deseni - Metin Editörü ===\n");

            var editor = new MetinEditoru();

            Console.WriteLine("--- İşlemler ---");
            editor.KomutCalistir(new MetinEkleKomutu(editor._belge ?? new MetinBelgesi(), "Merhaba"));

            // Not: Editör kendi belgesini kapsüller, dışarıdan erişim için değiştiriyoruz
            var belge = new MetinBelgesi();
            var editörDuzelt = new MetinEditoru();

            // Komutları sırayla uygula
            editörDuzelt.KomutCalistir(new MetinEkleKomutu(belge, "Merhaba "));
            editörDuzelt.KomutCalistir(new MetinEkleKomutu(belge, "Dünya!"));
            editörDuzelt.KomutCalistir(new MetinDegistirKomutu(belge, "Dünya", "Türkiye"));
            editörDuzelt.KomutCalistir(new MetinEkleKomutu(belge, " 🇹🇷"));

            editörDuzelt.GecmisGoster();

            Console.WriteLine("\n--- Geri Al (Ctrl+Z) x2 ---");
            editörDuzelt.GeriAl();
            editörDuzelt.GeriAl();

            Console.WriteLine("\n--- Yeniden Yap (Ctrl+Y) x1 ---");
            editörDuzelt.YenidenYap();
        }
    }
}
