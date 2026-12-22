using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class ClassroomController : Controller
    {
        private readonly IClassroomRepository _classroomRepository;
        private readonly IMapper _mapper;

        public ClassroomController(IClassroomRepository classroomRepository, IMapper mapper)
        {
            _classroomRepository = classroomRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var classrooms = await _classroomRepository.GetClassroomsWithDetailsAsync();
            var viewModels = _mapper.Map<IEnumerable<ClassroomViewModel>>(classrooms);
            return View(viewModels);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ClassroomViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var classroom = _mapper.Map<Classroom>(model);
            await _classroomRepository.AddAsync(classroom);
            TempData["SuccessMessage"] = "Sınıf başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var classroom = await _classroomRepository.GetByIdAsync(id);
            if (classroom == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<ClassroomViewModel>(classroom);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClassroomViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var classroom = await _classroomRepository.GetByIdAsync(model.ClassroomId);
            if (classroom == null)
            {
                return NotFound();
            }

            _mapper.Map(model, classroom);
            await _classroomRepository.UpdateAsync(classroom);
            TempData["SuccessMessage"] = "Sınıf bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _classroomRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Sınıf silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
