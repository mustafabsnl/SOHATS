# 🏥 SOHATS - Sağlık Ocağı Hasta Takip Sistemi

<div align="center">

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)

**Modern, Güvenli ve Kapsamlı Sağlık Yönetim Sistemi**

[Özellikler](#-temel-özellikler) • [Kurulum](#️-kurulum) • [Kullanım](#-kullanım-kılavuzu) • [Dokümantasyon](#-proje-yapısı) • [Katkıda Bulun](#-katkıda-bulunma)

</div>

---

## 📋 Proje Hakkında

**SOHATS (Sağlık Ocağı Hasta Takip Sistemi)**, sağlık ocaklarında hasta kayıtlarının yönetimi, sevk işlemleri, kullanıcı yönetimi, poliklinik tanımlamaları ve raporlama işlemlerini gerçekleştirmek için geliştirilmiş kapsamlı bir masaüstü uygulamasıdır. Sistem, sağlık personelinin günlük işlemlerini kolaylaştırmak ve hasta bilgilerini güvenli bir şekilde saklamak amacıyla tasarlanmıştır.

Bu proje, modern ve profesyonel bir altyapı ile geliştirilmiş olup, veritabanı tabanlı çalışarak tüm işlemlerin güvenli ve hızlı bir şekilde gerçekleştirilmesini sağlar.

---

## ✨ Temel Özellikler

### 👥 Kullanıcı Yönetimi
- **Güvenli Giriş Sistemi**: Kullanıcı adı ve şifre ile kimlik doğrulama
- **Personel Kaydı ve Yönetimi**: 
  - Detaylı kullanıcı profilleri (Ad, soyad, TC, doğum bilgileri)
  - Baba/Anne adı, iletişim bilgileri (Ev/Cep telefonu)
  - Maaş, ünvan, kan grubu, medeni hal gibi bilgiler
  - İşe başlama tarihi kaydı
- **Yetkilendirme Sistemi**: Admin yetkisi tanımlama
- **Otomatik Kod Üretimi**: Her kullanıcı için benzersiz kod ataması (0001, 0002...)

### 🏥 Hasta Yönetim Sistemi
- **Hasta Kayıt Yönetimi**:
  - Tam hasta demografik bilgileri (TC Kimlik, Ad/Soyad, Doğum yeri/tarihi)
  - Baba/Anne adı, cinsiyet, kan grubu, medeni hal
  - Adres ve iletişim bilgileri
  - Kurum bilgileri ve sicil numarası
- **Dosya Numarası Sistemi**: Otomatik artan dosya numarası üretimi
- **Gelişmiş Arama Sistemi**: 
  - TC Kimlik No ile arama
  - Dosya No ile arama
  - Ad/Soyad ile esnek arama
  - DataGridView üzerinden çift tıklama ile hızlı seçim

### 💊 Sevk İşlemleri (HastaProcess)
- **Sevk Oluşturma ve Yönetim**:
  - Poliklinik seçimi
  - Yapılan işlem tanımlama
  - Doktor ataması
  - Miktar ve birim fiyat girişi
  - Otomatik sıra numarası üretimi
- **Sevk Tarihi Takibi**: Tarih bazlı işlem kaydı
- **Toplam Tutar Hesaplama**: Otomatik maliyet hesaplaması
- **Önceki İşlem Görüntüleme**: Hasta geçmiş kayıtlarına erişim
- **Sevk İşlemi Yazdırma**: Baskı önizleme ve çıktı alma

### 🏢 Poliklinik Yönetimi
- **Poliklinik Tanımlama**: Yeni poliklinik ekleme/düzenleme
- **Durum Yönetimi**: Aktif/Pasif poliklinik kontrolü
- **Açıklama Sistemi**: Her poliklinik için detay notları

### 📊 Raporlama Sistemi
- **Tarih Aralığına Göre Raporlama**:
  - Başlangıç - Bitiş tarihi seçimi
  - Taburcu olmuş/olmamış hasta filtreleme
- **Detaylı Rapor İçeriği**:
  - Hasta dosya numarası
  - Hasta adı/soyadı
  - Sevk tarihi
  - Poliklinik bilgisi
  - Doktor adı/soyadı
- **Baskı Desteği**: Rapor yazdırma ve önizleme

### 🖨️ Baskı Sistemi
- **Print Preview**: Yazdırmadan önce görüntüleme
- **Özelleştirilebilir Çıktı**: Seçili veya tüm kayıtları yazdırma
- **Profesyonel Formatlama**: Tabular rapor tasarımı

---

## 🛠️ Kullanılan Teknolojiler

### Geliştirme Platformu
- **Framework**: .NET Framework 4.7.2
- **Dil**: C# 
- **IDE**: Visual Studio 2015 veya üzeri
- **UI Framework**: Windows Forms (WinForms)

### Veritabanı
- **DBMS**: Microsoft SQL Server (SQL Server Express)
- **Bağlantı**: ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
- **Bağlantı Yönetimi**: Merkezi connection string yapılandırması

### Temel Bileşenler
- **System.Data.SqlClient**: Veritabanı işlemleri
- **System.Windows.Forms**: UI bileşenleri
- **System.Drawing**: Grafik ve yazdırma işlemleri
- **System.Configuration**: Yapılandırma yönetimi

---

## 📂 Proje Yapısı

```
SOHATS/
│
├── SOHATS/                          # Ana uygulama klasörü
│   ├── Program.cs                   # Uygulama giriş noktası
│   ├── App.config                   # Veritabanı bağlantı ayarları
│   ├── Ayarlar.cs                   # Merkezi bağlantı yönetimi
│   │
│   ├── 🔐 Kimlik Doğrulama
│   │   ├── Login.cs                 # Giriş ekranı
│   │   └── Login.Designer.cs
│   │
│   ├── 🏠 Ana Menü
│   │   ├── AnaForm.cs               # Ana MDI formu
│   │   └── AnaForm.Designer.cs
│   │
│   ├── 👥 Kullanıcı Modülü
│   │   ├── Kullanici.cs             # Kullanıcı kayıt/düzenleme
│   │   ├── Kullanici.Designer.cs
│   │   ├── KulTanit.cs              # Kullanıcı tanıtım formu
│   │   └── KulTanit.Designer.cs
│   │
│   ├── 🏥 Hasta Modülü
│   │   ├── HastaInform.cs           # Hasta bilgi formu
│   │   ├── HastaInform.Designer.cs
│   │   ├── HastaProcess.cs          # Sevk işlemleri formu
│   │   ├── HastaProcess.Designer.cs
│   │   ├── DosyaBul.cs              # Hasta arama formu
│   │   └── DosyaBul.Designer.cs
│   │
│   ├── 🏢 Poliklinik Modülü
│   │   ├── PoliTanit.cs             # Poliklinik tanımlama
│   │   └── PoliTanit.Designer.cs
│   │
│   ├── 📊 Raporlama Modülü
│   │   ├── Rapor.cs                 # Rapor formu
│   │   └── Rapor.Designer.cs
│   │
│   ├── Properties/                  # Proje özellikleri
│   │   ├── AssemblyInfo.cs
│   │   ├── Resources.resx
│   │   └── Settings.settings
│   │
│   ├── bin/                         # Derlenmiş dosyalar
│   │   ├── Debug/
│   │   └── Release/
│   │
│   └── obj/                         # Geçici derleme dosyaları
│
├── SOHATS.sln                       # Visual Studio Solution dosyası
└── README.md                        # Proje dokümantasyonu
```

---

## 🗄️ Veritabanı Yapısı

### Veritabanı Adı: `SOHATS`

### 📋 Tablolar

#### 1️⃣ **kullanici** Tablosu
Sistem kullanıcılarını ve personel bilgilerini saklar.

| Kolon Adı | Tip | Açıklama |
|-----------|-----|----------|
| kodu | VARCHAR | Kullanıcı kodu (Otomatik artan: 0001, 0002...) |
| ad | VARCHAR | Kullanıcı adı |
| soyad | VARCHAR | Kullanıcı soyadı |
| tckimlikno | VARCHAR(11) | TC Kimlik numarası |
| dogumyeri | VARCHAR | Doğum yeri |
| dogumtarihi | DATE | Doğum tarihi |
| babaad | VARCHAR | Baba adı |
| annead | VARCHAR | Anne adı |
| evtel | VARCHAR | Ev telefonu |
| ceptel | VARCHAR | Cep telefonu |
| adres | TEXT | Adres bilgisi |
| unvan | VARCHAR | Unvan (Doktor, Hemşire, vb.) |
| maas | DECIMAL | Maaş bilgisi |
| cinsiyet | VARCHAR | Cinsiyet (Erkek/Kadın) |
| kangrubu | VARCHAR | Kan grubu |
| medenihal | VARCHAR | Medeni hal (Bekar/Evli) |
| isebaslama | DATE | İşe başlama tarihi |
| username | VARCHAR | Kullanıcı adı (giriş için) |
| sifre | VARCHAR | Şifre |
| yetki | BIT | Yetki durumu (0: Normal, 1: Admin) |

#### 2️⃣ **hasta** Tablosu
Hasta bilgilerini saklar.

| Kolon Adı | Tip | Açıklama |
|-----------|-----|----------|
| dosyano | VARCHAR | Hasta dosya numarası (Primary Key, Otomatik artan) |
| tckimlikno | VARCHAR(11) | TC Kimlik numarası |
| ad | VARCHAR | Hasta adı |
| soyad | VARCHAR | Hasta soyadı |
| dogumyeri | VARCHAR | Doğum yeri |
| dogumtarihi | DATE | Doğum tarihi |
| babaadi | VARCHAR | Baba adı |
| anneadi | VARCHAR | Anne adı |
| cinsiyet | VARCHAR | Cinsiyet |
| kangrubu | VARCHAR | Kan grubu |
| medenihal | VARCHAR | Medeni hal |
| adres | TEXT | Adres |
| tel | VARCHAR | Telefon numarası |
| yakintel | VARCHAR | Yakın telefonu |
| kurumsicilno | VARCHAR | Kurum sicil numarası |
| kurumadi | VARCHAR | Kurum adı |

#### 3️⃣ **sevk** Tablosu
Hasta sevk işlemlerini ve yapılan tıbbi işlemleri saklar.

| Kolon Adı | Tip | Açıklama |
|-----------|-----|----------|
| sevktarihi | VARCHAR | Sevk tarihi (dd.MM.yyyy) |
| dosyano | VARCHAR | Hasta dosya numarası (Foreign Key) |
| poliklinik | VARCHAR | Poliklinik adı |
| saat | VARCHAR | Sevk saati (HHmm formatında) |
| yapilanislem | VARCHAR | Yapılan işlem |
| drkod | VARCHAR | Doktor kodu (Foreign Key) |
| miktar | INT | İşlem miktarı |
| birimfiyat | DECIMAL | İşlem birim fiyatı |
| sira | INT | Sıra numarası (aynı gün içindeki işlemler için) |
| taburcu | BIT | Taburcu durumu (NULL/1) |

#### 4️⃣ **poliklinik** Tablosu
Poliklinik tanımlarını saklar.

| Kolon Adı | Tip | Açıklama |
|-----------|-----|----------|
| poliklinikadi | VARCHAR | Poliklinik adı (Primary Key) |
| durum | VARCHAR | Durum (0: Aktif, 1: Pasif) |
| aciklama | TEXT | Açıklama |

#### 5️⃣ **islem** Tablosu
Yapılabilecek tıbbi işlemleri tanımlar.

| Kolon Adı | Tip | Açıklama |
|-----------|-----|----------|
| islemadi | VARCHAR | İşlem adı |

---

## ⚙️ Kurulum

### Gereksinimler
- Windows 7 veya üzeri
- .NET Framework 4.7.2 veya üzeri
- Microsoft SQL Server 2012 veya üzeri (Express Edition yeterli)
- Visual Studio 2015 veya üzeri (geliştirme için)

### Adım 1: Projeyi İndirin
```bash
git clone https://github.com/[kullaniciadi]/SOHATS.git
cd SOHATS
```

### Adım 2: Veritabanını Oluşturun
1. SQL Server Management Studio'yu açın
2. Aşağıdaki SQL scriptini çalıştırarak veritabanını oluşturun:

```sql
CREATE DATABASE SOHATS;
GO

USE SOHATS;
GO

-- kullanici tablosu
CREATE TABLE kullanici (
    kodu VARCHAR(10) PRIMARY KEY,
    ad VARCHAR(50),
    soyad VARCHAR(50),
    tckimlikno VARCHAR(11),
    dogumyeri VARCHAR(50),
    dogumtarihi DATE,
    babaad VARCHAR(50),
    annead VARCHAR(50),
    evtel VARCHAR(15),
    ceptel VARCHAR(15),
    adres TEXT,
    unvan VARCHAR(50),
    maas DECIMAL(10,2),
    cinsiyet VARCHAR(10),
    kangrubu VARCHAR(10),
    medenihal VARCHAR(10),
    isebaslama DATE,
    username VARCHAR(50),
    sifre VARCHAR(50),
    yetki BIT
);

-- hasta tablosu
CREATE TABLE hasta (
    dosyano VARCHAR(10) PRIMARY KEY,
    tckimlikno VARCHAR(11),
    ad VARCHAR(50),
    soyad VARCHAR(50),
    dogumyeri VARCHAR(50),
    dogumtarihi DATE,
    babaadi VARCHAR(50),
    anneadi VARCHAR(50),
    cinsiyet VARCHAR(10),
    kangrubu VARCHAR(10),
    medenihal VARCHAR(10),
    adres TEXT,
    tel VARCHAR(15),
    yakintel VARCHAR(15),
    kurumsicilno VARCHAR(20),
    kurumadi VARCHAR(100)
);

-- poliklinik tablosu
CREATE TABLE poliklinik (
    poliklinikadi VARCHAR(50) PRIMARY KEY,
    durum VARCHAR(1),
    aciklama TEXT
);

-- islem tablosu
CREATE TABLE islem (
    islemadi VARCHAR(100)
);

-- sevk tablosu
CREATE TABLE sevk (
    sevktarihi VARCHAR(10),
    dosyano VARCHAR(10),
    poliklinik VARCHAR(50),
    saat VARCHAR(4),
    yapilanislem VARCHAR(100),
    drkod VARCHAR(10),
    miktar INT,
    birimfiyat DECIMAL(10,2),
    sira INT,
    taburcu BIT,
    FOREIGN KEY (dosyano) REFERENCES hasta(dosyano),
    FOREIGN KEY (drkod) REFERENCES kullanici(kodu)
);

-- Varsayılan kullanıcı (admin/admin)
INSERT INTO kullanici (kodu, ad, soyad, username, sifre, yetki)
VALUES ('0001', 'Admin', 'User', 'admin', 'admin', 1);
```

### Adım 3: Bağlantı Ayarlarını Yapın
`App.config` dosyasını açın ve veritabanı bağlantı dizesini güncelleyin:

```xml
<connectionStrings>
    <add name="DbConn"
         connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SOHATS;Integrated Security=True"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

> **Not**: `Data Source` değerini kendi SQL Server instance adınıza göre düzenleyin.

### Adım 4: Projeyi Derleyin ve Çalıştırın
1. Visual Studio'da `SOHATS.sln` dosyasını açın
2. Solution Explorer'da projeye sağ tıklayın → **Build**
3. **F5** tuşuna basarak uygulamayı çalıştırın

---

## 📖 Kullanım Kılavuzu

### Giriş Yapma
1. Uygulama başladığında login ekranı açılır
2. **Kullanıcı Adı**: `admin`
3. **Şifre**: `admin`
4. **Giriş** butonuna tıklayın

### Yeni Kullanıcı Ekleme
1. Menüden **Tanımlar** → **Kullanıcı Tanıt**
2. Tüm gerekli alanları doldurun
3. **Güncelle** butonuna tıklayarak kaydedin

### Hasta Kaydı Oluşturma
1. Menüden **İşlemler** → **Hasta İşlemleri**
2. **Yeni** butonuna tıklayın (otomatik dosya numarası üretilir)
3. **Hasta Bilgileri** butonuna tıklayın
4. Hasta bilgilerini doldurun ve **Güncelle**

### Sevk İşlemi Yapma
1. Hasta İşlemleri ekranında hasta dosya numarasını girin
2. **Bul** butonuna tıklayın
3. Poliklinik, yapılan işlem, doktor seçin
4. Miktar ve birim fiyat girin
5. **Ekle** butonuyla sevk kaydını oluşturun

### Rapor Alma
1. Menüden **Raporlar** → **Rapor**
2. Başlangıç ve bitiş tarihlerini seçin
3. Taburcu filtresi uygulayın (opsiyonel)
4. **Sorgula** butonuna tıklayın
5. **Yazdır** ile raporu alın

---

## 🎯 Öne Çıkan Özellikler

### 🔒 Güvenlik
- Kullanıcı kimlik doğrulama sistemi
- Yetki bazlı erişim kontrolü
- Şifreli kullanıcı girişi

### 💾 Veritabanı Yönetimi
- Merkezi connection string yönetimi
- Parameterized queries ile SQL injection koruması
- Transaction destekli işlemler

### 🎨 Kullanıcı Arayüzü
- MDI (Multiple Document Interface) mimarisi
- Dinamik form yönetimi
- Kullanıcı dostu veri girişi
- DataGridView ile hızlı veri görüntüleme

### 📄 Baskı ve Dışa Aktarma
- Print Preview desteği
- Özelleştirilebilir rapor formatları
- Seçici yazdırma (seçili kayıtlar veya tümü)

---

## 🤝 Katkıda Bulunma

Bu proje açık kaynaklıdır ve katkılarınıza açıktır. Katkıda bulunmak için:

1. Bu repository'yi fork edin
2. Yeni bir branch oluşturun (`git checkout -b feature/yeniOzellik`)
3. Değişikliklerinizi commit edin (`git commit -m 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/yeniOzellik`)
5. Pull Request oluşturun

---

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir. Ticari kullanım için geliştirici ile iletişime geçiniz.

---

## 👨‍💻 Geliştirici

<div align="center">

### **Mustafa BOSNALI**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/mustafa-bosnali/)
[![Portfolio](https://img.shields.io/badge/Portfolio-FF5722?style=for-the-badge&logo=google-chrome&logoColor=white)](https://mustafabsnl.github.io/cv-portfolio/)
[![Email](https://img.shields.io/badge/Email-D14836?style=for-the-badge&logo=gmail&logoColor=white)](mailto:mustafabosnali03@gmail.com)

</div>

---

## 📧 İletişim

Proje hakkında sorularınız veya önerileriniz için benimle iletişime geçebilirsiniz:

- 💼 **LinkedIn**: [Mustafa BOSNALI](https://www.linkedin.com/in/mustafa-bosnali/)
- 🌐 **Portfolio & CV**: [mustafabsnl.github.io](https://mustafabsnl.github.io/cv-portfolio/)
- 📧 **E-posta**: [mustafabosnali03@gmail.com](mailto:mustafabosnali03@gmail.com)
- 🐛 **Bug Report**: [GitHub Issues](https://github.com/mustafabsnl/SOHATS/issues) kullanabilirsiniz

---

## 🙏 Teşekkürler

Bu projeyi incelediğiniz için teşekkür ederiz. SOHATS, sağlık bilişimi alanında modern ve kullanışlı bir çözüm sunmayı hedeflemektedir.

---

**⭐ Projeyi beğendiyseniz yıldız vermeyi unutmayın!**
