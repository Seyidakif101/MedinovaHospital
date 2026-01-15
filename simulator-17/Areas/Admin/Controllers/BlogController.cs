using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using simulator_17.Context;
using simulator_17.Helper;
using simulator_17.Models;
using simulator_17.ViewModels.BlogViewModels;

namespace simulator_17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BlogController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public BlogController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "img");
        }
        public async Task<IActionResult> Index()
        {
            var blogs = await _context.Blogs.Select(x => new BlogGetVM()
            {
                Id=x.Id,
                Name = x.Name,
                ImagePath = x.ImagePath,
                Description=x.Description,
                DoctorName=x.Doctor.Name,
                DoctorImage=x.Doctor.ImagePath,
                DoctorPosition=x.Doctor.Position
            }).ToListAsync();
            return View(blogs);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _sendDoctorWithViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BlogCreateVM vm)
        {
            await _sendDoctorWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existDoctor = await _context.Doctors.AnyAsync(x => x.Id == vm.DoctorId);
            if (!existDoctor)
            {
                ModelState.AddModelError("DoctorId", "Bele Doctor yopxdur");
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
            Blog blog = new()
            {
                Name = vm.Name,
                Description=vm.Description,
                DoctorId=vm.DoctorId,
                ImagePath = uniqueFileName
            };
            await _context.Blogs.AddAsync(blog);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            await _sendDoctorWithViewBag();
            var blog = await _context.Blogs.FindAsync(id);
            if (blog is null)
            {
                return NotFound();
            }
            BlogUpdateVM vm = new()
            {
                Name = blog.Name,
                Description=blog.Description,
                DoctorId=blog.DoctorId,

            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(BlogUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existDoctor = await _context.Doctors.AnyAsync(x => x.Id == vm.DoctorId);
            if (!existDoctor)
            {
                ModelState.AddModelError("DoctorId", "Bele Doctor yopxdur");
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("Image", "Olcu 2mb boyukm ola bilmez");
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("Image", "Image type olmalidi");
                return View(vm);
            }
            var existBlog = await _context.Blogs.FindAsync(vm.Id);
            if (existBlog is null)
            {
                return BadRequest();
            }
            existBlog.Name = vm.Name;
            existBlog.Description = vm.Description;
            existBlog.DoctorId = vm.DoctorId;
            if (vm.Image is { })
            {
                string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                string oldFileName = Path.Combine(_folderPath, existBlog.ImagePath);
                FileHelper.FileDelete(oldFileName);
                existBlog.ImagePath = uniqueFileName;
            }
            _context.Blogs.Update(existBlog);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Blogs.FindAsync(id);
            if (doctor is null)
            {
                return NotFound();
            }
            _context.Blogs.Remove(doctor);
            await _context.SaveChangesAsync();
            string deleteFileName = Path.Combine(_folderPath, doctor.ImagePath);
            FileHelper.FileDelete(deleteFileName);
            return RedirectToAction(nameof(Index));
        }
        private async Task _sendDoctorWithViewBag()
        {
            var doctors = await _context.Doctors.Select(d => new SelectListItem()
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToListAsync();
            ViewBag.Doctors = doctors;
        }

    }
}
