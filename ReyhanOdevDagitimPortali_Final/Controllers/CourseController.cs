using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class CourseController : Controller
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public CourseController(ICourseRepository courseRepository, IUserRepository userRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetCoursesWithTeachersAsync();
            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateTeachersAsync();
            return View(new CourseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTeachersAsync(model.TeacherId);
                return View(model);
            }

            var course = _mapper.Map<Course>(model);

            await _courseRepository.AddAsync(course);
            TempData["SuccessMessage"] = "Ders başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<CourseViewModel>(course);

            await PopulateTeachersAsync(course.TeacherId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CourseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTeachersAsync(model.TeacherId);
                return View(model);
            }

            var course = await _courseRepository.GetByIdAsync(model.CourseId);
            if (course == null)
            {
                return NotFound();
            }

            _mapper.Map(model, course);

            await _courseRepository.UpdateAsync(course);
            TempData["SuccessMessage"] = "Ders bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Ders silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTeachersAsync(int? selectedTeacherId = null)
        {
            var teachers = await _userRepository.GetTeachersAsync();
            ViewBag.Teachers = new SelectList(teachers, "Id", "FullName", selectedTeacherId);
        }
    }
}
