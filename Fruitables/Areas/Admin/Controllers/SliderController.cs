using Microsoft.AspNetCore.Mvc;
using Fruitables.Data;
using Fruitables.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace Fruitables.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var sliders = _context.Sliders.ToList();
            return View(sliders);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Slider slider, IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return View(slider);

            if (photo != null && photo.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads", "sliders");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }

                slider.ImageUrl = fileName;
            }

            _context.Sliders.Add(slider);
            _context.SaveChanges(); // ✅ Burada DB-yə yazılır

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var slider = _context.Sliders.Find(id);
            if (slider == null) return NotFound();

            if (!string.IsNullOrEmpty(slider.ImageUrl))
            {
                string path = Path.Combine(_env.WebRootPath, "uploads", "sliders", slider.ImageUrl);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Sliders.Remove(slider);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
