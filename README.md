# Ödev Dağıtım Portalı - İnternet Programcılığı I Final Projesi

**Öğrenci Adı:** Reyhan  
**Bölüm:** Bilgisayar Programcılığı  
**Ders:** İnternet Programcılığı I  
**Ödev Konusu:** Ödev Dağıtım Portalı (Öğrenci No Son Rakamı: **8**)  
**Platform / Altyapı:** Visual Studio 2022, .NET 7.0 Core MVC, SQL Server, Entity Framework Core (Code-First), ASP.NET Core Identity, SignalR, Bootstrap 4+, AJAX  

---

## 📋 Final İş Paketleri Uygunluk Tablosu (Tüm Vize + Final İsterleri)

| İş Paketi | Durum | Projedeki Karşılığı |
|---|:---:|---|
| **1. Veritabanının Tasarımı** | ✅ | Code-First ile `AppUser`, `AppRole`, `Course`, `Assignment`, `Submission` ilişkisel tabloları kuruldu. |
| **2. Model ve ViewModel'lerin Oluşturulması** | ✅ | `Models/` ve `ViewModels/` altında DataAnnotations doğrulamalı sınıflar + `Mapping/MappingProfile.cs` ile **AutoMapper** entegrasyonu kuruldu. |
| **3. Veritabanı Bağlantısı ve Migration** | ✅ | `AppDbContext.cs` (`IdentityDbContext`) ve `appsettings.json` üzerinden SQL Server bağlantısı ve otomatik Seed Data (`Classroom`, `AssignmentClassroom` dahil) oluşturuldu. |
| **4. Repository Yapısının Oluşturulması** | ✅ | `IRepository<T>`, `GenericRepository<T>` ve her modele özel somut repository interface'leri ile tam Dependency Injection uygulandı. |
| **5. Yönetici (Admin) Panelin Tasarımı** | ✅ | Bootstrap 4 tabanlı SB Admin 2 şablonu "Reyhan Ödev Dağıtım Portalı" kimliğiyle uyarlandı. |
| **6. Cookie & Identity Bazlı Oturum Açma** | ✅ | Cookie yapılandırmalı ASP.NET Core Identity oturum açma, kayıt olma ve yetkilendirme sistemi kuruldu. |
| **7. Yönetici Sayfalarının Kodlanması** | ✅ | Dashboard, Ödev Yönetimi (CRUD + **Çoklu Sınıf Seçimi**), Sınıf Yönetimi, Ders Yönetimi, Teslim Değerlendirme & Not Verme, Kullanıcı ve Rol Yönetimi kodlandı. |
| **8. En Az Bir Bölümde AJAX Kullanımı** | ✅ | Ödevler listesinde SweetAlert2 destekli **sayfa yenilenmeden çalışan AJAX POST Silme (`deleteAssignmentAjax`)** uygulandı. |
| **9. Kullanıcı (Öğrenci) Arayüzünün Tasarımı** | ✅ | Öğrencilere özel temiz, responsive Bootstrap 4 `_LayoutStudent.cshtml` arayüzü tasarlandı. |
| **10. Kullanıcı (Öğrenci) Sayfalarının Kodlanması** | ✅ | `StudentController` altında aktif ödevler panosu, ders filtreleme, ödev detayı, dosya yüklemeli teslim ekranı ve not/geri bildirim takip ekranları kodlandı. |
| **11. Yönetici Panelinde SignalR Kullanımı** | ✅ | `PortalHub` ile öğrenci ödev teslim ettiğinde Admin paneline **gerçek zamanlı anlık bildirim ve zil sayacı güncellemesi**; öğretmen yeni ödev eklediğinde öğrenci paneline canlı bildirim eklendi. |
| **12. ASP.NET Identity Üyelik Sisteminin Kurulumu** | ✅ | `IdentityDbContext<AppUser, AppRole, int>`, `UserManager<AppUser>`, `SignInManager<AppUser>`, `RoleManager<AppRole>` tam entegre edildi. |
| **13. Rol (Yetki) Yönetimi** | ✅ | `Admin`, `Ogretmen`, `Ogrenci` rolleri kuruldu; Yönetici panelinden kullanıcıların rolleri dinamik olarak değiştirilebilecek (`ChangeRole`) şekilde kodlandı. |
| **14. GitHub Güncellemesi & YouTube Tanıtımı** | ✅ | GitHub'a yüklenmeye hazır temiz `.gitignore` ve 5 dakikalık YouTube video anlatım planı eklendi. |

---

## 🔑 Hazır Test Hesapları (Seed Data)

Proje ilk çalıştırıldığında veritabanı ve örnek veriler otomatik olarak oluşturulur:

| Rol | Kullanıcı Adı | Şifre | Yönlendirilen Panel |
|---|---|---|---|
| **Yönetici (Admin)** | `admin` | `admin` | Admin Yönetim Paneli (`/Admin/Index`) |
| **Öğretmen** | `ogretmen` | `123` | Admin / Ödev Paneli (`/Admin/Index`) |
| **Öğrenci** | `ogrenci` | `123` | Öğrenci Ödev Portalı (`/Student/Index`) |

---

## 🚀 Projeyi Çalıştırma Adımları

1. **`ReyhanOdevDagitimPortali_Final.sln`** çözüm dosyasını Visual Studio 2022 ile açın.
2. `appsettings.json` dosyasında veritabanı bağlantısı varsayılan olarak `(localdb)\mssqllocaldb` (`ReyhanOdevDagitimFinalDb`) şeklinde ayarlıdır.
3. **F5** tuşuna basarak projeyi başlatın. `DbInitializer.InitializeAsync` veritabanını, rolleri ve örnek hesapları otomatik oluşturacaktır.

---

## 🎬 5 Dakikalık YouTube Tanıtım Videosu Akış Planı

1. **0:00 - 0:45 | Giriş & Mimari Tanıtım:** Visual Studio'da Solution Explorer'ı göstererek katmanları (`Models`, `Data/AppDbContext`, `Repositories`, `Hubs/PortalHub`, `Controllers`) kısaca tanıtın.
2. **0:45 - 1:45 | ASP.NET Identity & Rol Yönetimi:** Giriş ekranından önce `admin` olarak giriş yapın, ardından "Kullanıcı & Rol Yönetimi" sayfasından yeni kullanıcı ekleme / rol değiştirme özelliğini gösterin.
3. **1:45 - 2:45 | Yönetici İşlemleri & AJAX:** Yeni bir ödev ekleyin, ardından Ödevler listesinde **AJAX ile sayfa yenilenmeden silme** işlemini gösterin.
4. **2:45 - 4:15 | Öğrenci Arayüzü & SignalR Canlı Bildirim:** İki tarayıcı penceresini yan yana açın (Biri Admin, biri gizli sekmede Öğrenci). Öğrenci penceresinden bir ödeve dosya yükleyip teslim edin ve **Admin panelinin sağ üst köşesinde SignalR canlı bildiriminin anında düştüğünü** gösterin!
5. **4:15 - 5:00 | Notlandırma & Kapanış:** Admin panelinden teslim edilen ödeve puan/yorum verin, Öğrenci ekranında puanın görüntülendiğini gösterip videoyu bitirin.
