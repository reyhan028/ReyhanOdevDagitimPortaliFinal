using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using ReyhanOdevDagitimPortali.Hubs;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;
using System.Security.Claims;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class AssignmentController : Controller
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IClassroomRepository _classroomRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<PortalHub> _hubContext;
        private readonly IMapper _mapper;

        public AssignmentController(
            IAssignmentRepository assignmentRepository,
            ICourseRepository courseRepository,
            IClassroomRepository classroomRepository,
            IUserRepository userRepository,
            IWebHostEnvironment env,
            IHubContext<PortalHub> hubContext,
            IMapper mapper)
        {
            _assignmentRepository = assignmentRepository;
            _courseRepository = courseRepository;
            _classroomRepository = classroomRepository;
            _userRepository = userRepository;
            _env = env;
            _hubContext = hubContext;
            _mapper = mapper;
        }

        // Ödev Listesi (Sınıfa göre opsiyonel filtreleme ile)
        public async Task<IActionResult> Index(int? classroomId = null)
        {
            var assignments = classroomId.HasValue
                ? await _assignmentRepository.GetAssignmentsByClassroomAsync(classroomId.Value)
                : await _assignmentRepository.GetAssignmentsWithDetailsAsync();

            var classrooms = await _classroomRepository.GetAllAsync();
            ViewBag.Classrooms = classrooms.OrderBy(c => c.ClassName).ToList();
            ViewBag.SelectedClassroomId = classroomId;

            return View(assignments);
        }

        // Yeni Ödev Ekle (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new AssignmentViewModel { Deadline = DateTime.Now.AddDays(7) });
        }

        // Yeni Ödev Ekle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AssignmentViewModel model)
        {
            if ((model.SelectedClassroomIds == null || !model.SelectedClassroomIds.Any()) &&
                (model.SelectedStudentIds == null || !model.SelectedStudentIds.Any()))
            {
                ModelState.AddModelError("SelectedClassroomIds", "Lütfen en az bir sınıf veya en az bir öğrenci seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model.CourseId);
                return View(model);
            }

            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            string? attachmentPath = null;
            if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.AttachmentFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.AttachmentFile.CopyToAsync(fileStream);
                }
                attachmentPath = "/uploads/" + uniqueFileName;
            }

            // AutoMapper ile ViewModel -> Model dönüşümü
            var assignment = _mapper.Map<Assignment>(model);
            assignment.TeacherId = currentUserId;
            assignment.CreatedDate = DateTime.Now;
            assignment.AttachmentPath = attachmentPath;

            await _assignmentRepository.AddAsync(assignment);

            // Seçilen birden fazla sınıfı ve öğrenciyi ödeve bağla
            if (model.SelectedClassroomIds != null && model.SelectedClassroomIds.Any())
            {
                await _assignmentRepository.UpdateAssignmentClassroomsAsync(assignment.AssignmentId, model.SelectedClassroomIds);
            }

            if (model.SelectedStudentIds != null && model.SelectedStudentIds.Any())
            {
                await _assignmentRepository.UpdateAssignmentStudentsAsync(assignment.AssignmentId, model.SelectedStudentIds);
            }

            // SignalR ile bağlı tüm kullanıcılara gerçek zamanlı ödev bildirimi gönder
            var course = await _courseRepository.GetByIdAsync(assignment.CourseId);
            await _hubContext.Clients.All.SendAsync("ReceiveAssignmentNotification", assignment.Title, course?.CourseName ?? "Genel", DateTime.Now.ToString("HH:mm"));

            TempData["SuccessMessage"] = "Ödev seçilen sınıflara başarıyla dağıtıldı ve yayınlandı.";
            return RedirectToAction(nameof(Index));
        }

        // Ödev Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            // AutoMapper ile Model -> ViewModel dönüşümü
            var model = _mapper.Map<AssignmentViewModel>(assignment);

            await PopulateDropdownsAsync(assignment.CourseId);
            return View(model);
        }

        // Ödev Düzenle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AssignmentViewModel model)
        {
            if ((model.SelectedClassroomIds == null || !model.SelectedClassroomIds.Any()) &&
                (model.SelectedStudentIds == null || !model.SelectedStudentIds.Any()))
            {
                ModelState.AddModelError("SelectedClassroomIds", "Lütfen en az bir sınıf veya en az bir öğrenci seçiniz.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model.CourseId);
                return View(model);
            }

            var assignment = await _assignmentRepository.GetByIdAsync(model.AssignmentId);
            if (assignment == null)
            {
                return NotFound();
            }

            // AutoMapper ile ViewModel -> mevcut Model güncelleme
            _mapper.Map(model, assignment);

            if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.AttachmentFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.AttachmentFile.CopyToAsync(fileStream);
                }
                assignment.AttachmentPath = "/uploads/" + uniqueFileName;
            }

            await _assignmentRepository.UpdateAsync(assignment);

            if (model.SelectedClassroomIds != null)
            {
                await _assignmentRepository.UpdateAssignmentClassroomsAsync(assignment.AssignmentId, model.SelectedClassroomIds);
            }

            await _assignmentRepository.UpdateAssignmentStudentsAsync(assignment.AssignmentId, model.SelectedStudentIds ?? new List<int>());

            TempData["SuccessMessage"] = "Ödev ve sınıf atamaları başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ödev Detayları
        public async Task<IActionResult> Details(int id)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }
            return View(assignment);
        }

        // -------------------------------------------------------------
        // AJAX İLE ÖDEV SİLME METODU (Yönerge Madde 8 Şartı)
        // -------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            try
            {
                var assignment = await _assignmentRepository.GetByIdAsync(id);
                if (assignment == null)
                {
                    return Json(new { success = false, message = "Silinmek istenen ödev bulunamadı." });
                }

                if (!string.IsNullOrEmpty(assignment.AttachmentPath))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, assignment.AttachmentPath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                await _assignmentRepository.DeleteAsync(id);
                return Json(new { success = true, message = $"'{assignment.Title}' başlıklı ödev başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Silme işlemi sırasında hata oluştu: " + ex.Message });
            }
        }

        // Standart Silme Fallback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _assignmentRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Ödev silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedCourseId = null)
        {
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = new SelectList(courses, "CourseId", "CourseName", selectedCourseId);

            var classrooms = await _classroomRepository.GetAllAsync();
            ViewBag.Classrooms = classrooms.OrderBy(c => c.ClassName).ToList();

            var students = await _userRepository.GetStudentsAsync();
            ViewBag.Students = students.OrderBy(s => s.FullName).ToList();
        }
    }
}
