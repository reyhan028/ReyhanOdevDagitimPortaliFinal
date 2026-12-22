using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class AdminController : Controller
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IUserRepository _userRepository;
        private readonly ISubmissionRepository _submissionRepository;

        public AdminController(
            IAssignmentRepository assignmentRepository,
            ICourseRepository courseRepository,
            IUserRepository userRepository,
            ISubmissionRepository submissionRepository)
        {
            _assignmentRepository = assignmentRepository;
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _submissionRepository = submissionRepository;
        }

        public async Task<IActionResult> Index()
        {
            var totalAssignments = await _assignmentRepository.CountAsync();
            var totalCourses = await _courseRepository.CountAsync();
            var totalStudents = await _userRepository.CountAsync(u => u.Role == UserRole.Ogrenci);
            var totalSubmissions = await _submissionRepository.CountAsync();
            var pendingSubmissions = await _submissionRepository.CountAsync(s => s.Grade == null);

            var recentAssignments = await _assignmentRepository.GetAssignmentsWithDetailsAsync();
            var recentSubmissions = await _submissionRepository.GetSubmissionsWithDetailsAsync();

            var viewModel = new DashboardViewModel
            {
                TotalAssignments = totalAssignments,
                TotalCourses = totalCourses,
                TotalStudents = totalStudents,
                TotalSubmissions = totalSubmissions,
                PendingSubmissions = pendingSubmissions,
                RecentAssignments = recentAssignments.Take(5),
                RecentSubmissions = recentSubmissions.Take(5)
            };

            return View(viewModel);
        }
    }
}
