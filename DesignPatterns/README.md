# 🏛️ C# Tasarım Desenleri - Türkçe Açıklamalı

Bu proje, yazılım mühendisliğinde kullanılan **23 klasik Tasarım Deseni**nin
C# ile uygulanmış, Türkçe açıklamalı örneklerini içermektedir.

---

## 📁 Klasör Yapısı

```
DesignPatterns/
├── Creational/          ← Oluşturucu Desenler (5 desen)
│   ├── Singleton/
│   ├── FactoryMethod/
│   ├── AbstractFactory/
│   ├── Builder/
│   └── Prototype/
│
├── Structural/          ← Yapısal Desenler (7 desen)
│   ├── Adapter/
│   ├── Decorator/
│   ├── Facade/
│   ├── Proxy/
│   ├── Composite/
│   ├── Bridge/
│   └── Flyweight/
│
└── Behavioral/          ← Davranışsal Desenler (11 desen)
    ├── Observer/
    ├── Strategy/
    ├── Command/
    ├── TemplateMethod/
    ├── Iterator/
    ├── State/
    ├── ChainOfResponsibility/
    ├── Mediator/
    ├── Visitor/
    ├── Memento/
    └── Interpreter/
```

---

## 🔵 Creational (Oluşturucu) Desenler

Nesne oluşturma süreçlerini soyutlar. Sistemin hangi nesneleri,
nasıl ve ne zaman oluşturacağından bağımsız olmasını sağlar.

| Desen | Amaç | Örnek Senaryo |
|-------|------|---------------|
| **Singleton** | Tek nesne garantisi | Veritabanı bağlantısı, Logger |
| **Factory Method** | Alt sınıf nesne kararı verir | Araba fabrikaları |
| **Abstract Factory** | İlişkili nesne aileleri | Windows/Mac UI bileşenleri |
| **Builder** | Adım adım karmaşık nesne | Bilgisayar konfigürasyonu |
| **Prototype** | Klonlama ile nesne üretme | Çalışan kopyalama |

---

## 🟢 Structural (Yapısal) Desenler

Sınıf ve nesnelerin daha büyük yapılarda nasıl bir araya
geleceğini tanımlar.

| Desen | Amaç | Örnek Senaryo |
|-------|------|---------------|
| **Adapter** | Uyumsuz arayüzleri uyumlu kılar | Eski banka sistemi entegrasyonu |
| **Decorator** | Dinamik davranış ekleme | Kahve dükkanı sipariş sistemi |
| **Facade** | Karmaşıklığı gizler | Online sipariş pipeline'ı |
| **Proxy** | Erişim kontrolü | Cache + yetki kontrolü |
| **Composite** | Ağaç yapısı | Dosya/klasör sistemi |
| **Bridge** | Soyutlama ↔ Implementasyon | Bildirim kanalları |
| **Flyweight** | Bellek optimizasyonu | Araç filosu yönetimi |

---

## 🔴 Behavioral (Davranışsal) Desenler

Nesneler arasındaki iletişim ve sorumluluk dağılımını tanımlar.

| Desen | Amaç | Örnek Senaryo |
|-------|------|---------------|
| **Observer** | Yayın-Abone sistemi | Borsa takip sistemi |
| **Strategy** | Algoritma aileleri | Ödeme yöntemleri |
| **Command** | İsteği nesne olarak kapsülleme | Metin editörü (Ctrl+Z) |
| **Template Method** | Algoritma iskeleti | Sıcak içecek hazırlama |
| **Iterator** | Koleksiyon gezinme | Kitap rafı iterator |
| **State** | Duruma bağlı davranış | Sipariş durumu yönetimi |
| **Chain of Responsibility** | Sorumluluk zinciri | Harcama onay sistemi |
| **Mediator** | Merkezi iletişim | Sohbet uygulaması |
| **Visitor** | Sınıf değiştirmeden yeni işlem | Vergi hesaplama sistemi |
| **Memento** | Durum kaydet/geri yükle | Oyun kayıt sistemi |
| **Interpreter** | Dil/gramer yorumlama | Matematiksel ifade parser |

---

## 🚀 Nasıl Çalıştırılır?

Her `.cs` dosyasında kendi `Program` sınıfı ve `Main` metodu bulunmaktadır.
İstediğiniz deseni ayrı bir Console Application projesi olarak çalıştırabilirsiniz.

```bash
# Örnek: Singleton desenini çalıştırmak için
cd DesignPatterns/Creational/Singleton
dotnet run
```

---

## 📚 Tasarım Deseni Seçim Rehberi

```
Yeni nesne mi oluşturacaksın?
  → Creational desenlerden birini seç

Sınıfları daha iyi organize mi edeceksin?
  → Structural desenlerden birini seç

Nesneler arası iletişimi mi düzenleyeceksin?
  → Behavioral desenlerden birini seç
```

---

> 📖 Referans: "Design Patterns: Elements of Reusable Object-Oriented Software"
> - Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides (Gang of Four)
