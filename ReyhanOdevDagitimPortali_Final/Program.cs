using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Data;
using ReyhanOdevDagitimPortali.Hubs;
using ReyhanOdevDagitimPortali.Mapping;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC ve Controller Servisleri
builder.Services.AddControllersWithViews();

// 2. SQL Server Veritabanı Bağlantısı (Code-First)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=ReyhanOdevDagitimFinalV3Db;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// 3. ASP.NET Core Identity Üyelik ve Rol Sistemi (Final Şartı)
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    // Test ve sunum kolaylığı için esnek şifre kuralları
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 4. Cookie Yapılandırması
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "ReyhanOdevDagitimFinal.Auth";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(3);
    options.SlidingExpiration = true;
});

// 5. Repository Deseni Bağımlılıkları (Dependency Injection)
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IClassroomRepository, ClassroomRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<ISubmissionRepository, SubmissionRepository>();

// 6. AutoMapper Nesne Dönüşüm (Mapping) Servisi
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 7. SignalR Gerçek Zamanlı Bildirim Servisi (Final Şartı)
builder.Services.AddSignalR();

var app = builder.Build();

// 7. İlk Başlangıçta Veritabanını Oluşturma, Rolleri ve Seed Data'yı Yükleme
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
        await DbInitializer.InitializeAsync(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabanı başlatılırken bir hata oluştu.");
    }
}

// 8. HTTP İstek Hattı (Middleware Pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 9. SignalR Hub Rotası ve MVC Varsayılan Rotası
app.MapHub<PortalHub>("/portalHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
