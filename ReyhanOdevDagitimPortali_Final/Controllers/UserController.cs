using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IClassroomRepository _classroomRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;

        public UserController(
            IUserRepository userRepository,
            IClassroomRepository classroomRepository,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _classroomRepository = classroomRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var classrooms = await _classroomRepository.GetAllAsync();
            ViewBag.Classrooms = classrooms.OrderBy(c => c.ClassName).ToList();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateClassroomsAsync();
            return View(new UserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateClassroomsAsync(model.ClassroomId);
                return View(model);
            }

            var existingUser = await _userManager.FindByNameAsync(model.UserName);
            if (existingUser != null)
            {
                ModelState.AddModelError("UserName", "Bu kullanıcı adı zaten kullanılmaktadır.");
                await PopulateClassroomsAsync(model.ClassroomId);
                return View(model);
            }

            var user = _mapper.Map<AppUser>(model);
            user.CreatedAt = DateTime.Now;
            if (model.Role != UserRole.Ogrenci)
            {
                user.ClassroomId = null;
            }

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                var roleName = model.Role.ToString();
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new AppRole(roleName));
                }
                await _userManager.AddToRoleAsync(user, roleName);

                TempData["SuccessMessage"] = "Kullanıcı ve rol yetkisi başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            await PopulateClassroomsAsync(model.ClassroomId);
            return View(model);
        }

        // Öğrenci Sınıf Atama / Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeClassroom(int id, int? classroomId)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            user.ClassroomId = classroomId;
            await _userManager.UpdateAsync(user);
            TempData["SuccessMessage"] = $"{user.FullName} kullanıcısının sınıfı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateClassroomsAsync(int? selectedClassroomId = null)
        {
            var classrooms = await _classroomRepository.GetAllAsync();
            ViewBag.Classrooms = new SelectList(classrooms.OrderBy(c => c.ClassName), "ClassroomId", "ClassName", selectedClassroomId);
        }

        // Rol (Yetki) Yönetimi - Kullanıcının Rolünü Güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, UserRole newRole)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (user.UserName == "admin")
            {
                TempData["ErrorMessage"] = "Ana yönetici rolü değiştirilemez.";
                return RedirectToAction(nameof(Index));
            }

            // Mevcut Identity rollerini temizle
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Yeni rolü ekle
            var roleName = newRole.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new AppRole(roleName));
            }
            await _userManager.AddToRoleAsync(user, roleName);

            user.Role = newRole;
            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = $"{user.FullName} adlı kullanıcının rolü '{newRole}' olarak güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user != null && user.UserName != "admin")
            {
                await _userManager.DeleteAsync(user);
                TempData["SuccessMessage"] = "Kullanıcı silindi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
