using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ReyhanOdevDagitimPortali.Hubs;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Ogrenci,Admin")]
    public class StudentController : Controller
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IClassroomRepository _classroomRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<PortalHub> _hubContext;

        public StudentController(
            IAssignmentRepository assignmentRepository,
            ISubmissionRepository submissionRepository,
            ICourseRepository courseRepository,
            IClassroomRepository classroomRepository,
            UserManager<AppUser> userManager,
            IWebHostEnvironment env,
            IHubContext<PortalHub> hubContext)
        {
            _assignmentRepository = assignmentRepository;
            _submissionRepository = submissionRepository;
            _courseRepository = courseRepository;
            _classroomRepository = classroomRepository;
            _userManager = userManager;
            _env = env;
            _hubContext = hubContext;
        }

        // Öğrenci Ana Sayfası (Aktif Ödevler & Ders/Sınıf Filtreleme)
        public async Task<IActionResult> Index(int? courseId = null, int? classroomId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            IEnumerable<Assignment> assignments;
            if (classroomId.HasValue)
            {
                assignments = await _assignmentRepository.GetAssignmentsByClassroomAsync(classroomId.Value);
                if (courseId.HasValue)
                {
                    assignments = assignments.Where(a => a.CourseId == courseId.Value);
                }
            }
            else if (courseId.HasValue)
            {
                assignments = await _assignmentRepository.GetAssignmentsByCourseAsync(courseId.Value);
            }
            else
            {
                assignments = await _assignmentRepository.GetAssignmentsWithDetailsAsync();
            }

            var mySubmissions = await _submissionRepository.GetSubmissionsByStudentAsync(currentUser.Id);
            var courses = await _courseRepository.GetAllAsync();
            var classrooms = await _classroomRepository.GetAllAsync();

            ViewBag.Courses = courses;
            ViewBag.Classrooms = classrooms.OrderBy(c => c.ClassName).ToList();
            ViewBag.SelectedCourseId = courseId;
            ViewBag.SelectedClassroomId = classroomId;
            ViewBag.MySubmissions = mySubmissions.ToList();
            ViewBag.UserClassroomName = currentUser.ClassroomId.HasValue
                ? classrooms.FirstOrDefault(c => c.ClassroomId == currentUser.ClassroomId.Value)?.ClassName
                : null;

            return View(assignments);
        }

        // Ödev Detayı
        public async Task<IActionResult> AssignmentDetail(int id)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(id);
            if (assignment == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var existingSubmission = await _submissionRepository.GetStudentSubmissionForAssignmentAsync(currentUser!.Id, id);

            ViewBag.ExistingSubmission = existingSubmission;
            return View(assignment);
        }

        // Ödev Teslim Et (GET)
        [HttpGet]
        public async Task<IActionResult> Submit(int id)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(id);
            if (assignment == null) return NotFound();

            var model = new StudentSubmitViewModel
            {
                AssignmentId = assignment.AssignmentId,
                AssignmentTitle = assignment.Title,
                CourseName = assignment.Course?.CourseName ?? "Genel",
                Deadline = assignment.Deadline
            };

            return View(model);
        }

        // Ödev Teslim Et (POST) -> SignalR Bildirimi Gönderir!
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(StudentSubmitViewModel model)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(model.AssignmentId);
            if (assignment == null) return NotFound();

            if (!ModelState.IsValid || model.SubmissionFile == null || model.SubmissionFile.Length == 0)
            {
                if (model.SubmissionFile == null || model.SubmissionFile.Length == 0)
                {
                    ModelState.AddModelError("SubmissionFile", "Lütfen geçerli bir ödev dosyası yükleyiniz.");
                }
                model.AssignmentTitle = assignment.Title;
                model.CourseName = assignment.Course?.CourseName ?? "Genel";
                model.Deadline = assignment.Deadline;
                return View(model);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Dosyayı kaydet
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "submissions");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var originalFileName = Path.GetFileName(model.SubmissionFile.FileName);
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + originalFileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.SubmissionFile.CopyToAsync(stream);
            }

            var relativePath = "/uploads/submissions/" + uniqueFileName;

            // Eğer öğrenci daha önce teslim ettiyse güncelle, etmediyse yeni kayıt oluştur
            var existingSubmission = await _submissionRepository.GetStudentSubmissionForAssignmentAsync(currentUser.Id, assignment.AssignmentId);
            if (existingSubmission != null)
            {
                existingSubmission.FilePath = relativePath;
                existingSubmission.FileName = originalFileName;
                existingSubmission.StudentNote = model.StudentNote;
                existingSubmission.SubmissionDate = DateTime.Now;
                await _submissionRepository.UpdateAsync(existingSubmission);
            }
            else
            {
                var submission = new Submission
                {
                    AssignmentId = assignment.AssignmentId,
                    StudentId = currentUser.Id,
                    SubmissionDate = DateTime.Now,
                    FilePath = relativePath,
                    FileName = originalFileName,
                    StudentNote = model.StudentNote
                };
                await _submissionRepository.AddAsync(submission);
            }

            // SignalR ile Admin/Öğretmen paneline CANLI bildirim gönder!
            await _hubContext.Clients.All.SendAsync(
                "ReceiveSubmissionNotification",
                currentUser.FullName,
                assignment.Title,
                DateTime.Now.ToString("HH:mm:ss"));

            TempData["SuccessMessage"] = "Ödeviniz başarıyla teslim edildi!";
            return RedirectToAction(nameof(MySubmissions));
        }

        // Öğrencinin Kendi Teslimleri ve Notları
        public async Task<IActionResult> MySubmissions()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return RedirectToAction("Login", "Account");

            var submissions = await _submissionRepository.GetSubmissionsByStudentAsync(currentUser.Id);
            return View(submissions);
        }
    }
}
