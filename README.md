# 🚗 Otopark Otomasyonu

C# Windows Forms ve Microsoft SQL Server ile geliştirilmiş masaüstü tabanlı otopark yönetim sistemi.

---

## 📋 İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Dosyalar](#dosyalar)
- [Veritabanı](#veritabanı)
- [Kurulum](#kurulum)
- [Proje Raporu](#proje-raporu)

---

## 📌 Proje Hakkında

Otopark Otomasyonu, bir otoparkın günlük operasyonlarını dijital ortamda yönetmek için geliştirilmiş masaüstü uygulamasıdır.

**Temel özellikler:**
- Araç sahibi kayıt, güncelleme ve otoparktan çıkış işlemleri
- 10 adet park yeri için anlık **BOŞ / DOLU** durum takibi — yeşil / kırmızı görsel butonlar
- Araç markası ve rengi için dinamik ComboBox — yeni marka/renk **"+"** butonu ile popup'tan eklenebilir
- Tüm veri tabanı işlemleri **17 adet Stored Procedure** üzerinden ADO.NET ile gerçekleştirilir
- Merkezi **DbHelper** sınıfı sayesinde form kodları temiz ve sade kalır

---

## 📸 Ekran Görüntüleri

### Ekran 1 — Ana Sayfa & Kayıt Ekranı

![Ana Sayfa ve Kayıt Ekranı](images/ekran1.jpg)

**1 — Ana Sayfa**
- Otopark fotoğrafı ve üzerinde "OTOPARK OTOMASYONU" italik yazısı
- 3 buton: **Apartman Sakini Kayıt** | **Otopark'dan Çıkış Yap** | **Araç Durumu**

**2 — Kayıt Ekranı**
- Sol: Araç Sahibi → TC (11 hane), Ad, Soyad, Telefon No
- Sağ: Araç → Plaka, Marka (**"+"** ile yeni ekle), Renk (**"+"** ile yeni ekle), Park Yeri (sadece BOŞ olanlar)
- **Kayıt Ol** → araç kaydedilir, park yeri otomatik DOLU olur
- **Güncelle** → seçili kayıt güncellenir
- Köşelerde mor **Geri** ve **Çıkış** butonları

---

### Ekran 2 — Otopark Yeri Seç & Araç Otopark Yerleri

![Otopark Yeri Seç ve Araç Otopark Yerleri](images/ekran2.jpg)

**3 — Otopark'dan Çıkış (ootoparkyeri_sec)**
- Üstte DataGridView: tüm kayıtlı araçlar
- Plaka Ara ComboBox → seçilince tüm bilgiler otomatik dolar
- Kırmızı **"Otoparktan Ayrıl"** butonu → araç silinir, park yeri BOŞ'a döner
- Köşelerde mor **Geri** ve **Çıkış** butonları

**4 — Araç Otopark Yerleri**
- **OTOPARK GİRİŞ** başlığı
- 10 buton — Parkyeri-1 … Parkyeri-10 (2 sütun 5 satır)
- 🟢 **Yeşil = BOŞ** | 🔴 **Kırmızı = DOLU** — veritabanından anlık renklenir
- Butona tıklanınca o park yerindeki araç bilgisi gösterilir
- **OTOPARK ÇIKIŞ** başlığı
- Köşelerde mor **Geri** ve **Çıkış** butonları

---

### Ekran 3 — Renk & Marka Ekleme

![Renk ve Marka Ekleme Ekranları](images/ekran3.jpg)

**5 — Renk Ekranı (renk)**
- Renk TextBox + **Renk Ekle** butonu
- Kayıt ekranındaki Renk **"+"** butonuna basınca popup olarak açılır
- Kapanınca Renk ComboBox otomatik yenilenir

**6 — Marka Ekranı (marka)**
- Marka TextBox + **Marka Ekle** butonu
- Kayıt ekranındaki Marka **"+"** butonuna basınca popup olarak açılır
- Kapanınca Marka ComboBox otomatik yenilenir

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|-----------|----------------|
| C# .NET Framework 4.7.2 | Ana programlama dili |
| Windows Forms (WinForms) | Masaüstü arayüz |
| ADO.NET | SQL Server bağlantısı |
| Microsoft SQL Server / Express | Veritabanı |
| SQL Server Management Studio 19 | Veritabanı yönetimi |
| Visual Studio 2022 | IDE |

---

## 📂 Dosyalar

| Dosya | Açıklama |
|-------|----------|
| `Program.cs` | Uygulama başlangıç noktası |
| `DbHelper.cs` | Merkezi veritabanı bağlantı sınıfı |
| `AnaSayfa.cs` | Ana menü — 3 buton |
| `OtoparkKayit.cs` | Araç sahibi kayıt ve güncelleme |
| `OtoparkYeriSec.cs` | Otoparktan çıkış işlemi |
| `AracOtoparkYerleri.cs` | 10 park yeri görsel durum ekranı |
| `MarkaForm.cs` | Yeni marka ekleme popup |
| `RenkForm.cs` | Yeni renk ekleme popup |
| `Otopark_Kurulum.sql` | Veritabanı kurulum scripti |
| `images/ekran1.jpg` | Ana Sayfa ve Kayıt ekranı |
| `images/ekran2.jpg` | Çıkış ve Araç Durumu ekranı |
| `images/ekran3.jpg` | Renk ve Marka ekranı |

---

## 🗄️ Veritabanı

### Tablolar

| Tablo | Alanlar | Açıklama |
|-------|---------|----------|
| `arac_durumu` | park_yeri (PK), durumu | 10 park yerinin BOŞ/DOLU durumu |
| `arac_sahibi` | tc_kimlik (PK), ad, soyad, cep_telefonu, plaka_no, arac_marka, arac_renk, park_yeri | Araç sahibi ve araç bilgileri |
| `marka_bilgileri` | marka (PK) | Araç markaları referans tablosu |
| `renk_bilgileri` | renk (PK) | Araç renkleri referans tablosu |

### Stored Procedure'ler (17 adet)

| SP Adı | İşlev |
|--------|-------|
| `arac_durumu_göster` | Tüm park yerlerini listeler |
| `arac_sahibi_göster` | Tüm araç sahiplerini listeler |
| `arac_sahibi_kayit` | TC kontrolüyle yeni araç sahibi ekler |
| `arac_sahibi_güncelle` | Araç sahibi bilgilerini günceller |
| `arac_sahibi_sil` | TC kimliğine göre kaydı siler |
| `plaka_sil` | Plakaya göre kaydı siler (Otoparktan Ayrıl) |
| `arac_sahibi_plaka_secimi` | Plakaya göre araç sahibi getirir |
| `arac_sahibi_parkyeri_secimi` | Park yerine göre araç sahibi getirir |
| `aracdurumu_güncelle` | Park yerini DOLU yapar |
| `aracdurumubos_güncelle` | Park yerini BOŞ yapar |
| `park_yeri_bos` | BOŞ park yerlerini listeler |
| `aracdurumu_dolu_göster` | DOLU park yerlerini listeler |
| `markabilgileri` | Markaları listeler |
| `marka_kayit` | Yeni marka ekler |
| `renkbilgileri` | Renkleri listeler |
| `renk_kayit` | Yeni renk ekler |
| `aracdurumu_aracsahibi_baglantı` | LEFT JOIN: park durumu + araç sahibi |

---

## ⚙️ Kurulum

### 1. Veritabanı

SQL Server Management Studio'da `Otopark_Kurulum.sql` dosyasını aç → **F5** ile çalıştır.

Oluşturulanlar:
- `otopark` veritabanı
- 4 tablo
- 17 stored procedure
- Başlangıç verileri: 10 park yeri (hepsi BOŞ), 40 marka, 15 renk

### 2. Bağlantı Dizesi

`DbHelper.cs` içindeki satırı kendi SQL Server bilginize göre güncelleyin:

```csharp
// SQL Server Express (varsayılan):
"Server=.\\SQLEXPRESS;Database=otopark;Trusted_Connection=True;"

// Tam SQL Server:
"Server=localhost;Database=otopark;Trusted_Connection=True;"
```

### 3. Visual Studio

1. Visual Studio 2022 → **File → New → Project → Windows Forms App (.NET Framework)**
2. Proje adı: `OtoparkOtomasyon`
3. Tüm `.cs` dosyalarını projeye ekle → **Project → Add Existing Item**
4. **Build → Build Solution** (Ctrl+Shift+B)
5. **F5** ile çalıştır

---

## 📝 Proje Raporu

### Giriş

Otopark Otomasyonu, C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilmiş bir araç park yönetim sistemidir. Sistem; araç sahibi kayıt ve güncelleme, otoparktan ayrılma, park yeri doluluk durumu takibi ve araç marka/renk yönetimi işlevlerini kapsamaktadır. Tüm veri tabanı işlemleri Stored Procedure üzerinden ADO.NET katmanıyla gerçekleştirilmektedir.

### Amaç

Projenin amacı bir otoparkın günlük operasyonlarını — araç girişi, çıkışı, park yeri doluluk durumu — bilgisayar ortamında hızlı ve hatasız biçimde yönetmektir. 10 park yeri butonunun anlık yeşil/kırmızı renk değişimi sayesinde personel herhangi bir arama yapmadan park yeri durumunu görebilir.

### Tanım

Proje Visual Studio 2022 IDE'sinde Windows Forms App (.NET Framework) şablonu kullanılarak geliştirilmiştir. Veri tabanı işlemleri Microsoft SQL Server üzerinden, ADO.NET'in SqlCommand ve SqlDataAdapter sınıfları aracılığıyla gerçekleştirilmiştir. Merkezi DbHelper sınıfı, form kodlarını veri tabanı bağlantı detaylarından soyutlamaktadır.

### Gereksinimler

- Visual Studio 2022 — Windows Forms App (.NET Framework)
- Microsoft SQL Server / SQL Server Express
- SQL Server Management Studio 19
- Ek NuGet paketi gerekmez — yalnızca .NET Framework standart kütüphaneleri kullanılmıştır

### Analiz

Proje tasarım aşamasından önce analiz süreci gerçekleştirilmiştir. Oluşturulacak ekranlar, gerekli veri tabanı tabloları ve aralarındaki ilişkiler belirlenmiştir.

**Veri Tabanı İlişkileri:**
- `arac_sahibi.park_yeri` → `arac_durumu.park_yeri` bire-bir ilişki
- `arac_sahibi.arac_marka` → `marka_bilgileri.marka` referans
- `arac_sahibi.arac_renk` → `renk_bilgileri.renk` referans

**Form Akışı:**
- AnaSayfa merkez nokta — tüm diğer formlara ShowDialog() ile geçiş
- MarkaForm ve RenkForm, OtoparkKayit içinden popup olarak açılır
- Popup kapanınca ilgili ComboBox otomatik yenilenir

### Uygulama Ekranları

**AnaSayfa.cs** — Ana menü formudur. PictureBox üzerine Paint() olayıyla "OTOPARK / OTOMASYONU" italik sarı yazısı çizilir. Üç buton diğer modüllere erişim sağlar.

**OtoparkKayit.cs** — Araç sahibi kayıt ve güncelleme formudur. İki GroupBox ile sol bölümde araç sahibi kişisel bilgileri, sağ bölümde araç teknik bilgileri toplanmıştır. Marka ve Renk ComboBox'larının yanındaki "+" butonları popup formlarını açar; kapanınca ComboBox yenilenir. Kayıt Ol butonuna basılınca `arac_sahibi_kayit` ve `aracdurumu_güncelle` SP'leri sırayla çağrılır.

**OtoparkYeriSec.cs** — Otoparktan çıkış işlemi formudur. Üstteki DataGridView tüm araçları listeler. Plaka Ara ComboBox'ından plaka seçilince araç bilgileri otomatik dolar. Kırmızı "Otoparktan Ayrıl" butonu onay aldıktan sonra `plaka_sil` SP ile kaydı siler ve `aracdurumubos_güncelle` SP ile park yerini BOŞ'a çevirir.

**AracOtoparkYerleri.cs** — Park yeri görsel takip formudur. 10 adet buton iki sütun beş satır düzeninde yerleştirilmiştir. `arac_durumu_göster` SP'den gelen veriye göre her butonun rengi Lime (BOŞ) veya Red (DOLU) olarak atanır. Butona tıklanınca `arac_sahibi_parkyeri_secimi` SP çağrılır ve araç bilgisi MessageBox ile gösterilir.

**MarkaForm.cs / RenkForm.cs** — Basit tek işlevli popup formlardır. TextBox'a girilen değer ilgili SP aracılığıyla referans tablosuna eklenir. SP içinde IF NOT EXISTS kontrolü ile mükerrer kayıt engellenir.

**DbHelper.cs** — Tüm veri tabanı erişimini merkezi olarak yöneten statik yardımcı sınıftır. ExecuteProcedure() SELECT işlemleri için DataTable döndürür; ExecuteNonQuery() INSERT/UPDATE/DELETE için kullanılır. Tüm SqlException'lar bu sınıf içinde yakalanır; form kodları temiz kalır.

### Uygulama Akışı

```
Araç Kaydı
    ↓
arac_sahibi_kayit SP   →  arac_sahibi tablosuna eklenir
aracdurumu_güncelle SP →  park_yeri durumu "DOLU" olur
                          AracOtoparkYerleri buton KIRMIZI olur

Otoparktan Ayrılma
    ↓
plaka_sil SP              →  arac_sahibi tablosundan silinir
aracdurumubos_güncelle SP →  park_yeri durumu "BOŞ" olur
                              AracOtoparkYerleri buton YEŞİL olur
```

### Sonuç

Otopark Otomasyonu projesi tüm gereksinimleri eksiksiz karşılayan çalışır halde tamamlanmıştır. 4 tablo, 17 stored procedure ve 6 form sınıfından oluşan proje; araç kaydı, güncelleme, otoparktan ayrılma ve anlık park yeri durumu görselleştirme işlevlerini başarıyla yerine getirmektedir. Stored Procedure mimarisi sayesinde veri tabanı iş mantığı SQL Server tarafında tutulmuş, form kodları sade kalmıştır. DbHelper merkezi sınıfı tekrar eden bağlantı kodunu ortadan kaldırmıştır.
