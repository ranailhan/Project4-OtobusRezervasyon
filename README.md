<h1 align="center">🚌 OtobusRezervasyon</h1>

<p align="center">
  <strong>SoftITO Backend Developer Eğitimi kapsamında geliştirilmiş 4. Proje: Otobüs Rezervasyon Sistemi</strong><br>
  ASP.NET Core Razor Pages ve SQL Server (ADO.NET) kullanılarak geliştirilmiş, üye ve admin panelli bilet satış ve yönetim uygulaması.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET%208.0-512BD4?style=for-the-badge&logo=.net&logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/QuestPDF-E91E63?style=for-the-badge&logo=pdf&logoColor=white" alt="QuestPDF" />
  <img src="https://img.shields.io/badge/Razor%20Pages-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="Razor Pages" />
</p>

<p align="center">
  <a href="#-türkçe">🇹🇷 Türkçe</a> • <a href="#-english">🇬🇧 English</a>
</p>

---

# 📸 Ekran Görüntüleri / Screenshots

### 📊 Yönetici Paneli & Raporlama / Admin Dashboard & Reporting
<p align="center">
  <img src="OtobusRezervasyonScreenshots/adminDashboard.png" width="850" alt="Yönetici Paneli" /><br>
  <em>Yönetici Kontrol Paneli / Admin Dashboard</em>
</p>
<p align="center">
  <img src="OtobusRezervasyonScreenshots/RezervasyonRaporlarıEkrani.png" width="850" alt="Raporlar Ekranı" /><br>
  <em>Raporlama Ekranı / Reporting Dashboard</em>
</p>

### 🔍 Sefer Arama & Bilet Alımı / Route Search & Booking
<p align="center">
  <img src="OtobusRezervasyonScreenshots/SeferArama.png" width="850" alt="Sefer Arama" /><br>
  <em>Sefer Arama / Route Search</em>
</p>
<p align="center">
  <img src="OtobusRezervasyonScreenshots/KoltukRezervasyon.png" width="850" alt="Koltuk Seçimi" /><br>
  <em>Koltuk Seçimi / Seat Selection</em>
</p>
<p align="center">
  <img src="OtobusRezervasyonScreenshots/Bilet.png" width="850" alt="Bilet Detayı" /><br>
  <em>Bilet Detayı / Ticket Details</em>
</p>

### 👤 Yolcu & Üyelik İşlemleri / Passenger & Member Operations
<p align="center">
  <img src="OtobusRezervasyonScreenshots/UyeKaydi.png" width="850" alt="Üye Kaydı" /><br>
  <em>Üye Kaydı / Member Registration</em>
</p>
<p align="center">
  <img src="OtobusRezervasyonScreenshots/YolcuEkrani.png" width="850" alt="Yolcu Paneli" /><br>
  <em>Yolcu Biletlerim Ekranı / My Tickets Panel</em>
</p>

### 📄 PDF Raporları ve Bilet Çıktıları / PDF Invoices & Reports
<p align="center">
  <img src="OtobusRezervasyonScreenshots/BiletPdf.png" width="400" alt="Bilet PDF" />
  <img src="OtobusRezervasyonScreenshots/RezervasyonPdf.png" width="400" alt="Rapor PDF" /><br>
  <em>Bilet PDF Faturası ve Satış Raporu / Ticket PDF Invoice & Sales Report</em>
</p>

---

<h2 id="-türkçe">🇹🇷 Türkçe</h2>

### 📌 Proje Hakkında
Bu proje, **SoftITO Backend Developer Eğitimi** kapsamında geliştirilmiş **4. proje** olan otobüs bilet rezervasyon sistemidir. Sistem hem son kullanıcıların (Yolcu) bilet almasını ve biletlerini görüntülemesini sağlar, hem de yöneticilerin (Admin) otobüsleri, şoförleri, yolcuları ve rezervasyonları yönetip PDF formatında raporlar alabilmesine olanak tanır.

### 🚀 Özellikler

#### 👤 Yolcu Özellikleri
- **Bilet Alımı:** Sefer seçimi, interaktif koltuk seçimi ve yolcu bilgileri girişiyle bilet alma.
- **Üye Kaydı & Giriş:** Yolcuların sisteme kayıt olması ve güvenli giriş yapması.
- **Biletlerim:** Yolcuların satın aldıkları biletleri listelemesi ve PDF olarak fatura/bilet çıktısı alması.

#### 🔑 Yönetici (Admin) Özellikleri
- **Kontrol Paneli (Dashboard):** Sefer ve doluluk oranlarının izlenmesi.
- **Otobüs Yönetimi:** Otobüs ekleme, silme, düzenleme ve plaka/koltuk kapasitesi yönetimi.
- **Şoför Yönetimi:** Şoför bilgilerini (ad, soyad, telefon vb.) yönetme.
- **Yolcu Yönetimi:** Kayıtlı yolcuların bilgilerini listeleme ve düzenleme.
- **Rezervasyon Yönetimi:** Tüm aktif bilet satışlarını görüntüleme, güncelleme veya iptal etme.
- **Raporlama:** QuestPDF entegrasyonu ile satış raporları ve yolcu listelerinin PDF formatında indirilmesi.

### 🛠️ Teknolojiler
- **Framework:** ASP.NET Core Razor Pages (.NET 8)
- **Veritabanı:** MS SQL Server & ADO.NET (`Microsoft.Data.SqlClient`)
- **Yetkilendirme:** Cookie Authentication (Rol bazlı: Admin / Yolcu)
- **PDF Kütüphanesi:** QuestPDF (Community License)
- **Tasarım:** HTML5, CSS3, JavaScript (Responsive tasarım)

---

### 💻 Kurulum ve Çalıştırma

1. **Projeyi Klonlayın:**
   ```bash
   git clone https://github.com/kullaniciadi/OtobusRezervasyon.git
   cd OtobusRezervasyon
   ```

2. **Veritabanı Ayarları:**
   `appsettings.json` dosyasındaki SQL Server bağlantı adresini (Connection String) kendi yerel veritabanınıza göre güncelleyin:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   *Not: Proje ilk kez çalıştırıldığında veritabanı tablolarını otomatik olarak (`DatabaseHelper.InitializeDatabase()`) oluşturacaktır.*

3. **Projeyi Çalıştırın:**
   ```bash
   dotnet restore
   dotnet run
   ```
   Tarayıcınızda `https://localhost:7000` (veya terminalde belirtilen port) adresine giderek uygulamayı açabilirsiniz.

---

<h2 id="-english">🇬🇧 English</h2>

### 📌 About the Project
This project is a bus ticket reservation system developed as the **4th project** under the **SoftITO Backend Developer Training**. The system allows end-users (Passengers) to book tickets and view their history, while enabling administrators (Admins) to manage buses, drivers, passengers, reservations, and generate reports in PDF format.

### 🚀 Features

#### 👤 Passenger Features
- **Ticket Booking:** Interactive seat selection, route choice, and passenger information entry.
- **Registration & Login:** Secure member registration and login.
- **My Tickets:** List booked tickets and download invoices/tickets as PDF.

#### 🔑 Admin Features
- **Dashboard:** Monitor general operation status and occupancy rates.
- **Bus Management:** Create, read, update, and delete (CRUD) buses, manage plates and seat capacities.
- **Driver Management:** Manage driver profiles (name, phone number, etc.).
- **Passenger Management:** List and edit passenger details.
- **Reservation Management:** View, update, or cancel all active bookings.
- **Reporting:** Download sales reports and passenger manifests in PDF format using QuestPDF.

### 🛠️ Tech Stack
- **Framework:** ASP.NET Core Razor Pages (.NET 8)
- **Database:** MS SQL Server & ADO.NET (`Microsoft.Data.SqlClient`)
- **Authentication:** Cookie Authentication (Role-based: Admin / Passenger)
- **PDF Engine:** QuestPDF (Community License)
- **Frontend:** HTML5, CSS3, JavaScript (Responsive layout)

---

### 💻 Installation and Running

1. **Clone the Project:**
   ```bash
   git clone https://github.com/username/OtobusRezervasyon.git
   cd OtobusRezervasyon
   ```

2. **Database Configuration:**
   Update the SQL Server connection string in `appsettings.json` to match your local instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.;Database=OtobusRezervasyon;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   *Note: The application will automatically create the required database tables (`DatabaseHelper.InitializeDatabase()`) on its first run.*

3. **Run the Project:**
   ```bash
   dotnet restore
   dotnet run
   ```
   Open your browser and navigate to `https://localhost:7000` (or the port shown in your terminal).
