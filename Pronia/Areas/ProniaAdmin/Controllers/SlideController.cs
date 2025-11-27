using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.DAL;
using Pronia.Models;
using Pronia.Utilites.Extantions;

namespace Pronia.Areas.ProniaAdmin.Controllers
{
    [Area("ProniaAdmin")]
    public class SlideController : Controller
    {
        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _env;

        public SlideController(AppDbContext context,IWebHostEnvironment env)
        {
          _context = context;
            _env = env;
        }
        public async Task< IActionResult> Index()
        {
            List<Slide> slide = await _context.Slides.ToListAsync();
            return View(slide);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(Slide slide)
        {

            if (ModelState.IsValid)
            {
                return View();
            }

            bool result = await _context.Slides.AnyAsync(c => c.Order == slide.Order);
            if(result)
            {
                ModelState.AddModelError("Order", "Bu sirada ola bilmez ");
                return View(result);
            }

            if (slide.Order==null)
            {
                ModelState.AddModelError("Order", "Sirasiz ola bilmez");
                return View();
            }
            if(slide.Photo==null)
            {
                ModelState.AddModelError("Photo", "Sekil bos ola bilmez");
                return View();
            }

            if (!slide.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "File tipi uygun deyil");

                return View();
            }
            if (!slide.Photo.CheckFileSize(200))
            {
                ModelState.AddModelError("Photo", "Olcusu uygun deyil");

                return View();
                }

           
           slide.Image= await  slide.Photo.CreateFileAsync(_env.WebRootPath, "assets/images/website-images");

           

            await _context.AddAsync(slide);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }

            Slide slide = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);

            if (slide == null) { return NotFound(); }
            slide.Image.DeleteFile(_env.WebRootPath, "assets/images/website-images");
           _context.Slides.Remove(slide);
           await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));  
        }
        public async Task<IActionResult> UpdateAsync(int id)
        {
            if (id == null || id < 1) return BadRequest();


            Slide existed = await _context.Slides.FirstOrDefaultAsync(c => c.Id == id);
            if (existed == null)
            {
                return NotFound();
            }
            return View(existed);
        }
        

        [HttpPost]

        public async Task<IActionResult> Update(int? id, Slide slide)
        {
            if (id == null || id < 1) return BadRequest();
          

            Slide existed = await _context.Slides.FirstOrDefaultAsync(c => c.Id == id);

            if (existed == null) return NotFound();

            if (slide.Photo != null)
            {
                if (!slide.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photo", "File tipi uygun deyil");

                    return View();
                }
                if (!slide.Photo.CheckFileSize(200))
                {
                    ModelState.AddModelError("Photo", "Olcusu uygun deyil");

                    return View();
                }
                existed.Image.DeleteFile(_env.WebRootPath, "assets/images/website-images");

                existed.Image = await slide.Photo.CreateFileAsync(_env.WebRootPath, "assets/images/website-images");

            }

            existed.Title = slide.Title;
            existed.Order=slide.Order;
            existed.Description = slide.Description;
            existed.SubTitle = slide.SubTitle;




            await  _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));


        }
    }
}
