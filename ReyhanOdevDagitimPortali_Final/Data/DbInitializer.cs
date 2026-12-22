using Microsoft.AspNetCore.Identity;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            AppDbContext context,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager)
        {
            // Veritabanı yoksa oluşturulmasını sağla
            context.Database.EnsureCreated();

            // 1. Rolleri Tanımla (ASP.NET Core Identity Rol Yönetimi)
            string[] roleNames = { "Admin", "Ogretmen", "Ogrenci" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole(roleName));
                }
            }

            // Eğer kullanıcı tablosu doluysa işlem yapma
            if (context.Users.Any())
            {
                return;
            }

            // 2. Örnek Sınıflar (Birden fazla sınıf seçimi için)
            var class1A = new Classroom { ClassName = "BP 1-A", Department = "Bilgisayar Programcılığı", AcademicYear = "2025-2026" };
            var class1B = new Classroom { ClassName = "BP 1-B", Department = "Bilgisayar Programcılığı", AcademicYear = "2025-2026" };
            var class2A = new Classroom { ClassName = "BP 2-A", Department = "Bilgisayar Programcılığı", AcademicYear = "2025-2026" };
            var class2B = new Classroom { ClassName = "BP 2-B", Department = "Bilgisayar Programcılığı", AcademicYear = "2025-2026" };

            context.Classrooms.AddRange(class1A, class1B, class2A, class2B);
            await context.SaveChangesAsync();

            // 3. Örnek Kullanıcıları Identity ile Oluştur
            var admin = new AppUser
            {
                FullName = "Reyhan Yönetici",
                UserName = "admin",
                Email = "admin@reyhanodev.edu.tr",
                Role = UserRole.Admin,
                EmailConfirmed = true,
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(admin, "admin");
            await userManager.AddToRoleAsync(admin, "Admin");

            var teacher1 = new AppUser
            {
                FullName = "Ahmet Yılmaz (Öğretim Görevlisi)",
                UserName = "ogretmen",
                Email = "ahmet@reyhanodev.edu.tr",
                Role = UserRole.Ogretmen,
                EmailConfirmed = true,
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(teacher1, "123");
            await userManager.AddToRoleAsync(teacher1, "Ogretmen");

            var student1 = new AppUser
            {
                FullName = "Reyhan Öğrenci",
                UserName = "ogrenci",
                Email = "ogrenci@reyhanodev.edu.tr",
                Role = UserRole.Ogrenci,
                ClassroomId = class2A.ClassroomId,
                EmailConfirmed = true,
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(student1, "123");
            await userManager.AddToRoleAsync(student1, "Ogrenci");

            var student2 = new AppUser
            {
                FullName = "Mehmet Demir",
                UserName = "mehmet",
                Email = "mehmet@reyhanodev.edu.tr",
                Role = UserRole.Ogrenci,
                ClassroomId = class2B.ClassroomId,
                EmailConfirmed = true,
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(student2, "123");
            await userManager.AddToRoleAsync(student2, "Ogrenci");

            // 4. Örnek Dersler
            var course1 = new Course
            {
                CourseName = "İnternet Programcılığı I",
                CourseCode = "IP101",
                TeacherId = teacher1.Id
            };

            var course2 = new Course
            {
                CourseName = "Veritabanı Yönetim Sistemleri",
                CourseCode = "VT201",
                TeacherId = teacher1.Id
            };

            context.Courses.AddRange(course1, course2);
            await context.SaveChangesAsync();

            // 5. Örnek Ödevler
            var assignment1 = new Assignment
            {
                Title = "ASP.NET Core MVC ile Ödev Dağıtım Portalı (Final Projesi)",
                Description = "Yönergede belirtilen iş paketlerine uygun olarak Repository Pattern, AutoMapper, ASP.NET Identity, SignalR bildirimleri ve Çoklu Sınıf Seçimi içeren eksiksiz web portalı teslim edilecektir.",
                CreatedDate = DateTime.Now.AddDays(-3),
                Deadline = DateTime.Now.AddDays(14),
                CourseId = course1.CourseId,
                TeacherId = teacher1.Id
            };

            var assignment2 = new Assignment
            {
                Title = "SignalR ile Gerçek Zamanlı Dashboard Raporu",
                Description = "WebSockets ve SignalR Hub mimarisi kullanılarak yönetici paneline canlı veri aktarımı adımlarının raporlanması.",
                CreatedDate = DateTime.Now.AddDays(-1),
                Deadline = DateTime.Now.AddDays(7),
                CourseId = course2.CourseId,
                TeacherId = teacher1.Id
            };

            context.Assignments.AddRange(assignment1, assignment2);
            await context.SaveChangesAsync();

            // 6. Ödevleri Birden Fazla Sınıfa ve Öğrencilere Ata
            context.AssignmentClassrooms.AddRange(
                new AssignmentClassroom { AssignmentId = assignment1.AssignmentId, ClassroomId = class2A.ClassroomId },
                new AssignmentClassroom { AssignmentId = assignment1.AssignmentId, ClassroomId = class2B.ClassroomId },
                new AssignmentClassroom { AssignmentId = assignment2.AssignmentId, ClassroomId = class1A.ClassroomId },
                new AssignmentClassroom { AssignmentId = assignment2.AssignmentId, ClassroomId = class2A.ClassroomId }
            );
            context.AssignmentStudents.AddRange(
                new AssignmentStudent { AssignmentId = assignment1.AssignmentId, StudentId = student1.Id },
                new AssignmentStudent { AssignmentId = assignment2.AssignmentId, StudentId = student2.Id }
            );
            await context.SaveChangesAsync();

            // 7. Örnek Ödev Teslimi
            var submission1 = new Submission
            {
                AssignmentId = assignment1.AssignmentId,
                StudentId = student1.Id,
                SubmissionDate = DateTime.Now,
                FileName = "proje_final_raporu.pdf",
                FilePath = "/uploads/ornek_rapor.pdf",
                StudentNote = "Hocam final projemi ve kaynak kodlarımı tamamladım. İncelemenize sunarım.",
                Grade = 100,
                TeacherFeedback = "Mükemmel! AutoMapper, Identity, SignalR ve Çoklu Sınıf seçimi kusursuz çalışıyor. Tebrikler."
            };

            context.Submissions.Add(submission1);
            await context.SaveChangesAsync();
        }
    }
}
