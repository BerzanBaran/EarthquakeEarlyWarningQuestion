# 🌍 Deprem Erken Uyarı Sistemi - Dinamik Izgara Tamponu

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-purple.svg)](https://dotnet.microsoft.com/download/dotnet-framework)
[![C#](https://img.shields.io/badge/C%23-7.3-blue.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 📋 Proje Açıklaması

Bu proje, **Doğu Anadolu Fay Hattı** üzerinde konuşlandırılmış ivmeölçer sensör ağı için geliştirilmiş dinamik bir hafıza yönetim sistemidir. Sistem, sensör ızgarasını veri kaybı olmadan genişletip daraltabilir ve anlık yama (patch) güncellemelerini güvenli bir şekilde uygulayabilir.

### 🎯 Problem Senaryosu

- **3 × 5** ivmeölçer ızgarası 50 ms aralıkla yer sarsıntısı verisi yayınlar
- Kış koşullarında bazı istasyonlar devre dışı kalabilir
- Sensörler "hot swap" edilip koordinatları değişebilir
- Anlık veri haritası canlı yayın olarak televizyona akar
- **Kritik:** Yanlış veri kopyalama, toplu SMS paniğine yol açabilir!

## ✨ Özellikler

| Özellik | Açıklama |
|---------|----------|
| **Generic Yapı** | `GridBuffer<T>` sınıfı her veri tipiyle çalışabilir |
| **Boyut Koruma** | Izgara boyutu değiştirilirken mevcut veriler korunur |
| **Güvenli Yama** | Sınır kontrolü ile güvenli patch uygulama |
| **Esnek Başlatma** | Null kontrolü ile güvenli constructor |

## 🏗️ Mimari

```
┌─────────────────────────────────────────────┐
│           IzgaraTamponu<T>                  │
├─────────────────────────────────────────────┤
│  - _izgara: T[,]                            │
├─────────────────────────────────────────────┤
│  + IzgaraTamponu(T[,] baslangicIzgarasi)    │
│  + BoyutlandirVeKoru(int, int): void        │
│  + YamaUygula(int, int, T[,]): void         │
│  + IzgarayiYazdir(): void                   │
└─────────────────────────────────────────────┘
```

## 🚀 Kullanım

### Temel Kullanım

```csharp
// 3x5 sensör ızgarası oluştur (tüm sensörler aktif = 1)
int[,] baslangicVerisi = {
         {0,0,0,0 },
         { 1, 1, 1,1},
         { 2, 2, 2, 2}
};

// Generic sınıfı int türüyle başlat
IzgaraTamponu<int> depremSistemi = new IzgaraTamponu<int>(baslangicVerisi);
```

### Izgara Boyutunu Değiştirme (Veri Koruyarak)

```csharp
// Yeni istasyonlar eklendi, ızgarayı 5x6'ya genişlet
depremSistemi.BoyutlandirVeKoru(5, 6);
// Mevcut 3x5 veri korunur, yeni hücreler default değer alır
```

### Yama (Patch) Uygulama

```csharp
// 2x2 güncelleme yaması
int[,] yamaVerisi = {
      {7,7 }, 
      { 8, 8 },
      { 9, 9 }
};

// Yamayı [1,3] koordinatına uygula
depremSistemi.YamaUygula(1, 3, yamaVerisi);
```

## 📊 Örnek Çıktı

```
-- Izgara Durumu (3x4) --
0       0       0       0
1       1       1       1
2       2       2       2
-----------------------------
> Sistem yeniden boyutlandırıldı: 5x6
-- Izgara Durumu (5x6) --
0       0       0       0       0       0
1       1       1       1       0       0
2       2       2       2       0       0
0       0       0       0       0       0
0       0       0       0       0       0
-----------------------------
> Yama uygulandı. Konum: [1,3]
-- Izgara Durumu (5x6) --
0       0       0       0       0       0
1       1       1       7       7       0
2       2       2       8       8       0
0       0       0       9       9       0
0       0       0       0       0       0
-----------------------------
```

## 🔧 Metodlar

### `BoyutlandirVeKoru(int yeniSatirSayisi, int yeniSutunSayisi)`

Izgaranın boyutunu değiştirirken mevcut verileri korur.

**Algoritma:**
1. Yeni boyutlarda geçici matris oluştur
2. Kopyalama sınırlarını belirle (taşma önleme)
3. Eski verileri yeni matrise aktar
4. Referansı güncelle

### `YamaUygula(int baslangicSatiri, int baslangicSutunu, T[,] yama)`

Belirtilen koordinata küçük bir yamayı güvenli şekilde yapıştırır.

**Güvenlik Önlemleri:**
- Hedef koordinat sınır kontrolü
- Izgara dışına taşan yamalar otomatik kırpılır
- Sunucu çökmesi önlenir

## 📁 Proje Yapısı

```
DepremErkenUyariSistemi/
├── Program.cs                      # Ana uygulama kodu
├── DepremErkenUyariSistemi.csproj  # Proje dosyası
└── README.md                       # Bu dosya
```

## 🛠️ Gereksinimler

- .NET Framework 4.8.1
- Visual Studio 2019 veya üzeri (önerilen)

## 📦 Kurulum

```bash
# Repoyu klonla
git clone https://github.com/kullanici-adi/DepremErkenUyariSistemi.git

# Proje dizinine git
cd DepremErkenUyariSistemi

# Visual Studio ile aç veya komut satırından derle
msbuild DepremErkenUyariSistemi.csproj
```

## 🧪 Test Senaryosu

Proje, `Program.cs` içinde aşağıdaki test senaryosunu içerir:

1. **Başlangıç:** 3×5 sensör ızgarası (tümü aktif)
2. **Genişletme:** Izgara 5×6'ya genişletilir
3. **Yama:** 2×2 güncelleme [1,3] konumuna uygulanır

## 🤝 Katkıda Bulunma

1. Bu repoyu fork edin
2. Feature branch oluşturun (`git checkout -b feature/YeniOzellik`)
3. Değişikliklerinizi commit edin (`git commit -m 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/YeniOzellik`)
5. Pull Request açın

## 📄 Lisans

Bu proje MIT Lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

## 👤 Yazar

**Geliştirici Adı**

- GitHub: [@kullanici-adi](https://github.com/kullanici-adi)

---

⭐ Bu proje faydalı olduysa yıldız vermeyi unutmayın!
