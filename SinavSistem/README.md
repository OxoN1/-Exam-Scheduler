# SinavSistemi - Sınav Programı ve Derslik Atama Aracı / Exam Scheduler


### 📋 Proje Hakkında
`SinavSistemi` Windows Forms (WinForms) ile yazılmış, üniversite/ders bazlı sınav programı oluşturma ve derslik atama aracıdır. Öğrenci ve ders listelerini içe aktarır, akıllı derslik ataması yapar, sınav programı oluşturur ve Excel/PDF çıktıları üretir.

Uygulama temel olarak yerel bir MySQL veritabanını kullanır ve EPPlus/PdfSharp gibi kütüphanelerle rapor/döküm oluşturur.

### ✨ Temel Özellikler
- Ders ve öğrenci verilerini Excel'den okuma ve veritabanına kaydetme
- Otomatik sınav zamanlama (seçilen günler, tarih aralığı, günlük başlangıç/bitiş saatleri, bekleme süresi)
- Akıllı derslik atama: bölüm önceliği ve kapasiteye göre otomatik dağıtım
- Manuel derslik atama desteği (Ders düzenleme ekranında)
- Sınav programını Excel olarak dışa aktarma (EPPlus)
- Her derse atanan öğrencileri görselleştirme ve PDF oturma planı oluşturma (PdfSharp)
- Basit kullanıcı yönetimi (kullanıcı ekleme) ve admin yetkileri

---

### 🛠️ Teknolojiler
- .NET 8 (C# 12) — WinForms uygulaması
- MySQL (MySql.Data connector)
- EPPlus — Excel okumak/yazmak
- PdfSharp — PDF çıktı oluşturma
- ZstdSharp (isteğe bağlı, projede kullanılmış görünmekte)

NuGet paketleri örneği: `MySql.Data`, `EPPlus`, `PdfSharp`, `ZstdSharp`.

---

### 📁 Proje Yapısı
Proje kökünde `.sln` ve `SinavSistem` projesi bulunur. Öne çıkan kaynak dosyaları:

- `Form1.cs` — Giriş / Login
- `Form2.cs` — Ana yönetim menüsü, ders/öğrenci içe aktarma
- `DersListesiYukle2.cs`, `dersmenu.cs`, `ogrencimenu.cs` — Menü/gezinti
- `DersDuzenleme.cs` — Derslerin sınav tarih/süre/derslik düzenlemesi
- `ProgramGoruntuleme.cs` — Otomatik program oluşturma, DataGridView ve Excel dışa aktarma
- `AtananOgrencilerForm.cs` — Derslik bazlı atanmış öğrenci görüntüleme ve PDF oturma düzeni
- `FormDerslikDuzenle.cs`, `DerslikEkle` (form dosyaları) — Derslik yönetimi
- `Form3.cs` — Kullanıcı ekleme

(Not: Projedeki isimler ve form bileşenleri repodaki dosyalarla birebir eşleşir.)

---

### 🚀 Kurulum / Çalıştırma
Gereksinimler
- .NET 8 SDK
- Visual Studio (WinForms desteği) veya `dotnet` CLI
- MySQL Server
- (Opsiyonel) Node / frontend yok — proje tamamen WinForms tabanlıdır

1) Depoyu klonlayın ve solution'ı açın
```bash
git clone <repo-url>
cd "SinavSistemi/SinavSistem"
code .   # veya Visual Studio ile açın
```

2) MySQL bağlantı bilgilerini güncelleyin
Proje içinde connection string birçok form içinde sabit tanımlı (`connectionString = "Server=localhost;Database=sinavsistemi;Uid=root;Pwd=...;"`). Aşağıdaki dosyalarda arama yapıp kendi bilgilerinizi girin:
- `Form1.cs`, `Form2.cs`, `ProgramGoruntuleme.cs`, `DersDuzenleme.cs`, `AtananOgrencilerForm.cs`, `FormDerslikDuzenle.cs`, vb.

Not: Daha güvenli bir kullanım için connection string'i merkezi bir konfigürasyona (örn. `appsettings.json` veya statik bir sınıf) taşımanız önerilir.

3) Gerekli NuGet paketlerini yükleyin (Visual Studio otomatik yükler) veya CLI ile:
```bash
dotnet restore
```

4) Projeyi derleyip çalıştırın
- Visual Studio: `F5` ile
- CLI:
```bash
dotnet build
dotnet run --project SinavSistem.csproj
```

---

### 🗄️ Beklenen Veritabanı Tabloları
Aşağıdaki tablolar proje kodunda kullanılmaktadır. Kolon adları uygulamadaki SQL sorgularına göre uyarlanmıştır.

- `derslik`
  - `bolum_adi`, `derslik_kodu`, `derslik_adi`, `derslik_kapasitesi`, `enine_sira`, `boyuna_sira`, `sira_yapisi`

- `dersler`
  - `sinif`, `kod`, `ad`, `ogretimElemani`, `bolum`

- `ogrenciler`
  - `ogrenciNo`, `adSoyad`, `sinif`, `ders`, `bolum`
  - Not: `ogrenciler` tablosunda her satır bir öğrenci-ders ilişkisini tutuyor (aynı öğrenci birden çok satır olabilir).

- `kullanici`
  - `ad`, `soyad`, `eposta`, `sifre`, `bolum` (Form3 üzerinden eklenen kullanıcı için)

Projede tablo oluşturma script'i yoksa basit CREATE TABLE komutları ile başlayabilirsiniz.

---

### 🔎 Nasıl Kullanılır
1. `Form1` ile giriş yapın (kullanıcı verileri `kullanici` tablosunda)
2. `Form2` üzerinden:
   - Ders listesi ve öğrenci listelerini Excel'den içe aktarın
   - Veritabanına kaydedin
3. `DersDuzenleme` ile önceden atanan sınav tarihlerini düzenleyin veya elle girin
4. `ProgramGoruntuleme` ile otomatik yerleştirme yapın ve sonucu inceleyin
   - Buradan Excel formatında sınav programını dışa aktarabilirsiniz
5. `AtananOgrencilerForm` ile derslik bazlı oturma düzenini görüntüleyip PDF indirebilirsiniz

---

### 🔐 Güvenlik & Dikkat Edilmesi Gerekenler
- Uygulama connection string değerlerini kaynak kodda tutuyor; prod ortamı için bunu kaldırıp güvenli bir yere taşıyın
- Excel dosyalarından okunan veriler doğrulanmalı; beklenmeyen veri biçimleri uygulama hatalarına sebep olabilir
- EPPlus lisansı: kod içinde `ExcelPackage.License.SetNonCommercialOrganization("KOU");` kullanılmış. Ticari kullanımda lisans şartlarını kontrol edin.

---

### 🤝 Katkıda Bulunma
1. Depoyu fork edin
2. Yeni bir branch oluşturun: `git checkout -b feature/ozellik-adi`
3. Değişiklikleri commit edin ve push edin
4. Pull request açın

Lütfen PR açıklamasına test adımlarını ve varsa DB değişikliklerini ekleyin.

---

### 📝 Lisans
Bu proje eğitim/kurumsal kullanım amaçlı geliştirilmiştir.

---

### 👥 Geliştiriciler / İletişim
- Yusuf Arslan — https://github.com/yusufarslan7
- Toprak Yozgatlıoğlu (OxoN1) — https://github.com/OxoN1

---

### English (improved)

## 📋 Project Overview
`SinavSistemi` is a Windows Forms (WinForms) desktop application that automates exam scheduling and classroom assignment for university courses. The tool imports course and student data from Excel, calculates exam times and room assignments (including capacity-aware and department-priority logic), and exports results as Excel spreadsheets and seating-plan PDFs.

## ✨ Key Features
- Import courses and students from Excel and persist to MySQL
- Automatic scheduling with support for: selected weekdays, program start/end dates, daily start/end times, exam durations per course and inter-exam breaks
- Smart classroom assignment considering department priority and room capacities
- Manual overrides and per-course room editing
- Export full exam program to Excel (EPPlus)
- Visualize per-room student assignments and export seating plans as PDF (PdfSharp)
- Basic user management (add users) and admin functions

## 🛠️ Tech Stack
- .NET 8 (C# 12) — WinForms desktop application
- MySQL (MySql.Data)
- EPPlus for Excel import/export
- PdfSharp for PDF generation
- Optional: ZstdSharp appears in project dependencies

## 📁 Project Layout (important files)
- `Form1.cs` — Login form
- `Form2.cs` — Main menu / import tools
- `DersDuzenleme.cs` — Edit course exam dates/durations/rooms
- `ProgramGoruntuleme.cs` — Build schedule, shows results in a DataGridView and export to Excel
- `AtananOgrencilerForm.cs` — Per-room student view and PDF seating plan export
- `FormDerslikDuzenle.cs`, `DerslikEkle` — Classroom management
- `ogrencimenu.cs`, `dersmenu.cs`, `DersListesiYukle2.cs` — navigation and listing utilities

## 🚀 Run locally
1. Clone repository and open the solution in Visual Studio (recommended for WinForms)
2. Update embedded MySQL connection strings (search for `connectionString = "Server=localhost;Database=sinavsistemi;..."` in project files) or refactor to central config
3. Restore NuGet packages and build
```bash
dotnet restore
dotnet build
```
4. Run from Visual Studio (F5) or CLI:
```bash
dotnet run --project SinavSistem.csproj
```

The app uses a local MySQL server by default — ensure DB is running and accessible.

## 🗄️ Database (tables used)
- `derslik` — classrooms: `bolum_adi`, `derslik_kodu`, `derslik_adi`, `derslik_kapasitesi`, `enine_sira`, `boyuna_sira`, `sira_yapisi`
- `dersler` — courses: `sinif`, `kod`, `ad`, `ogretimElemani`, `bolum`
- `ogrenciler` — students (each row stores student-course relation): `ogrenciNo`, `adSoyad`, `sinif`, `ders`, `bolum`
- `kullanici` — users: `ad`, `soyad`, `eposta`, `sifre`, `bolum`

If you don't have DB creation scripts in the repo, create tables manually or provide SQL migration files.

## ⚠️ Notes & Security
- Connection strings are hard-coded in multiple files — move them to secure config for production (e.g. `appsettings.json`, environment variables)
- Validate Excel inputs to avoid malformed rows or unexpected formats
- EPPlus license: code sets `ExcelPackage.License.SetNonCommercialOrganization("KOU");` — ensure license compliance if used commercially

## 🤝 Contributing
Fork, create branch, implement changes, push and open a pull request. Include testing steps and DB/migration notes in PR description.

## 📝 License
Educational / internal use. Add a `LICENSE` file (e.g. MIT) if publishing as open source.

## 👥 Authors & Contact
- Yusuf Arslan — https://github.com/yusufarslan7
- Toprak Yozgatlıoğlu (OxoN1) — https://github.com/OxoN1


If you want, I can also:
- generate `appsettings.json.example` and optionally move connection strings there
- add SQL `CREATE TABLE` examples for required tables
- add `CONTRIBUTING.md` or `LICENSE` files

