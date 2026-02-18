# Katkı Ekonomisi - Unity Mobile App

**Platform:** Android & iOS
**Engine:** Unity 2022.3 LTS+
**Dil:** C# (.NET Standard 2.1)

---

## Vizyon

> Katkı yap → Statü kazan → Görünür ol → Fırsat yakala → Güçlen → Daha büyük katkı yap

Scroll yok. Pasif tüketim yok.
**Aktif üretim ve karşılığını alma var.**

---

## Ana Döngü

```
Kullanıcı ihtiyaç hisseder
    ↓
Eylem yapar (Post / Mentorluk / Etkinlik / Eğitim / CV / Referans)
    ↓
Ödül alır (XP + Coin + Rozet + Görünürlük ↑)
    ↓
Fırsat yakalar (İş teklifi / Network / VIP etkinlik / Öne çıkan profil)
    ↓
Güçlenir (Level atlar → Yeni özellikler → Daha büyük fırsatlar)
    ↓
Döngü yeniden başlar
```

---

## Proje Yapısı

```
Assets/Scripts/
├── Core/
│   ├── GameManager.cs          ← Singleton, tüm sistemleri başlatır
│   ├── LevelSystem.cs          ← XP + katkı çeşitliliğiyle level hesaplar
│   ├── EconomySystem.cs        ← Coin kazanma/harcama, Career Express satın alımı
│   ├── AppBootstrapper.cs      ← Uygulama başlangıç akışı
│   └── NotificationService.cs  ← Push bildirimleri (Android/iOS)
│
├── Contribution/
│   ├── ContributionType.cs     ← Enum + temel ödül tablosu
│   ├── RewardCalculator.cs     ← Level, streak, kalite çarpanlı ödül hesabı
│   └── ContributionManager.cs  ← Ana katkı akışı + badge sistemi
│
├── Visibility/
│   ├── AlgorithmScorer.cs      ← Like değil; mentorluk/referans/kalite bazlı skor
│   └── VisibilityEngine.cs     ← Skoru takip eder ve UI'ya bildirir
│
├── Career/
│   └── CareerExpressManager.cs ← İş ilanları ve VIP etkinlik yönetimi
│
├── Network/
│   ├── APIManager.cs           ← REST API, bearer token auth
│   └── UserConnection.cs       ← Kullanıcı bağlantı istekleri
│
├── UI/
│   ├── HUDController.cs        ← XP bar, Coin, Level, Görünürlük HUD
│   ├── NavigationManager.cs    ← Alt tab navigasyon
│   ├── LoginUI.cs              ← Giriş / Kayıt ekranı
│   ├── ProfileUI.cs            ← Profil + rozet + istatistik ekranı
│   ├── ContributionPanelUI.cs  ← Katkı butonları + ödül animasyonu
│   ├── CareerExpressUI.cs      ← CV Boost, Priority, VIP satın alma
│   ├── CareerListUI.cs         ← İş ilanları ve VIP etkinlik listesi
│   ├── LevelUpPopup.cs         ← Level-up kutlama animasyonu
│   └── BadgeTooltip.cs         ← Rozet açıklaması
│
└── Data/
    ├── UserData.cs             ← Kullanıcı veri modeli
    └── SaveSystem.cs           ← JSON tabanlı yerel kayıt
```

---

## Level Sistemi

| Level | Unvan | XP Gereksinimi | Çeşitlilik |
|-------|-------|----------------|------------|
| 0 | Katılımcı | 0 | - |
| 1 | Bağlantı Kurucu | 500 | 2 farklı katkı tipi |
| 2 | Destek Veren | 2.000 | 3 farklı katkı tipi |
| 3 | Etki Sahibi | 6.000 | 4 farklı katkı tipi |
| 4 | Lider | 15.000 | 5 farklı katkı tipi |

---

## Görünürlük Algoritması

Like sayısına **değil**, kaliteli katkıya dayalı:

| Katkı | Ağırlık |
|-------|---------|
| Eğitim Verme | 6× |
| Mentorluk | 5× |
| Referans | 4× |
| CV Yükleme | 3× |
| Etkinlik | 2× |
| Post | 1× |
| Çeşitlilik Bonusu | +20 per extra tür |

---

## Coin Ekonomisi

**Kazanma:** Her katkıda otomatik Coin kazanılır.
**Harcama (Career Express):**

| Özellik | Fiyat |
|---------|-------|
| CV Boost 7 gün | 150 Coin |
| CV Boost 30 gün | 400 Coin |
| Öncelikli Görünürlük | 100 Coin |
| VIP Etkinlik Girişi | 250 Coin |
| Öne Çıkan Profil 24h | 80 Coin |
| Direkt Mesaj Kilidi Aç | 30 Coin |

---

## Kurulum

1. Unity 2022.3 LTS veya üzerini açın
2. `unity-mobile-app/` klasörünü proje olarak açın
3. Package Manager'dan gerekli paketleri yükleyin (`Packages/manifest.json`)
4. `ProjectSettings` → `Player` → Bundle ID'yi ayarlayın
5. `Assets/Scripts/Network/APIManager.cs` içinde `baseUrl`'i backend adresinizle güncelleyin
6. Android/iOS build ayarlarını yapılandırın

---

## Geliştirme Notları

- Tüm sistemler event-driven tasarlanmıştır (Observer pattern)
- `GameManager` singleton; sahneler arası korunur (`DontDestroyOnLoad`)
- Yerel veri: `Application.persistentDataPath/user_data.json`
- Network hataları için retry mekanizması API katmanında yönetilmeli
