using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulator_17.Context;
using simulator_17.Helper;
using simulator_17.Models;
using simulator_17.ViewModels.DoctorViewModels;
using System.Threading.Tasks;

namespace simulator_17.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DoctorController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public  DoctorController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var doctors = await _context.Doctors.Select(x => new DoctorGetVM()
            {
                Id=x.Id,
                Name=x.Name,
                ImagePath=x.ImagePath,
                Position=x.Position
            }).ToListAsync();
            return View(doctors);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DoctorCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Olcu 2mb boyukm ola bilmez");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "Image type olmalidi");
                return View(vm);
            }
            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
            Doctor doctor = new()
            {
                Name=vm.Name,
                Position=vm.Position,
                ImagePath=uniqueFileName
            };
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor is null)
            {
                return NotFound();
            }
            DoctorUpdateVM vm = new()
            {
                Name= doctor.Name,
                Position=doctor.Position
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(DoctorUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            if (!vm.Image?.CheckSize(2)??false)
            {
                ModelState.AddModelError("Image", "Olcu 2mb boyukm ola bilmez");
                return View(vm);
            }
            if (!vm.Image?.CheckType("image")??false)
            {
                ModelState.AddModelError("Image", "Image type olmalidi");
                return View(vm);
            }
            var existDoctor = await _context.Doctors.FindAsync(vm.Id);
            if(existDoctor is null)
            {
                return BadRequest();
            }
            existDoctor.Name = vm.Name;
            existDoctor.Position = vm.Position;
            if(vm.Image is { })
            {
                string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                string oldFileName = Path.Combine(_folderPath, existDoctor.ImagePath);
                FileHelper.FileDelete(oldFileName);
                existDoctor.ImagePath = uniqueFileName;
            }
             _context.Doctors.Update(existDoctor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if(doctor is null)
            {
                return NotFound();
            }
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            string deleteFileName = Path.Combine(_folderPath, doctor.ImagePath);
            FileHelper.FileDelete(deleteFileName);
            return RedirectToAction(nameof(Index));
        }

    }
}
