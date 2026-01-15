using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulator_17.Context;
using simulator_17.Models;
using simulator_17.ViewModels.BlogViewModels;
using System.Diagnostics;

namespace simulator_17.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var blogs = await _context.Blogs.Select(x => new BlogGetVM()
            {
                Name = x.Name,
                ImagePath = x.ImagePath,
                Description = x.Description,
                DoctorName = x.Doctor.Name,
                DoctorImage = x.Doctor.ImagePath,
                DoctorPosition = x.Doctor.Position
            }).ToListAsync();
            return View(blogs);
        }
    }
}
