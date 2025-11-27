using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.DAL;
using Pronia.Models;
using Pronia.Utilites.Extantions;

namespace Pronia.Areas.ProniaAdmin.Controllers
{
    [Area("ProniaAdmin")]
    public class EmployeController : Controller
    {
        readonly AppDbContext _context;
        readonly IWebHostEnvironment _env;
        public EmployeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        

        public async Task< IActionResult> Index()
        {
            List<Employe> employ= await _context.Employees.Include(x=>x.Position).ToListAsync();
            return View(employ);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Employe=await _context.Positions.ToListAsync();
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(Employe employe)
        {
            if(ModelState.IsValid)
            {
                return View();
            }

          
            if (employe.Name == null)
            {
                ModelState.AddModelError("Name", "Ad bos ola bilmez ");
                return View();
            }
            if(employe.Photo == null)
            {
                ModelState.AddModelError("Photo", "Sekil bos ola bilmez ");
                return View();
            }

            if (employe.Photo.Length > 200 * 1024)
            {
                ModelState.AddModelError("Photo", "Sekil olcusu boyukdur");
                return View();
            }
            if(employe.Photo.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("Photo", "Ancaq Sekil Yuklemek olar ");
            }

            employe.Image = await employe.Photo.CreateFileAsync(_env.WebRootPath, "assets/images/website-images");

            await _context.AddAsync(employe);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int?id)
        {
            if(id==null||id<1)
            {
                return BadRequest();
            }

            Employe employe = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employe == null)
            {
                return NotFound();
            }

            
            string path = Path.Combine(_env.WebRootPath, "assets/images/website-images",employe.Image);

           if(System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
           _context.Remove(employe);
           await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int?id)
        {
            if (id==null||id<1)
            {
                return BadRequest();
            }

            Employe existed = await _context.Employees.FirstOrDefaultAsync(x=>x.Id != id);
            if (existed == null)
            {

            }

            if(existed == null)
            {
                return NotFound();
            }
            ViewBag.Position = await _context.Positions.ToListAsync();


            return View(existed);

        }
        [HttpPost]

        public async Task<IActionResult> Update(int?id,Employe employe)
        {
            if(employe == null)
            {
                return BadRequest();
            }
            Employe existed = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

            if (employe.Photo != null)
            {
                if (!employe.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photo", "File tipi uygun deyil");

                    return View();
                }
                if (!employe.Photo.CheckFileSize(200))
                {
                    ModelState.AddModelError("Photo", "Olcusu uygun deyil");

                    return View();
                }
                string path = Path.Combine(_env.WebRootPath, "assets/images/website-images", existed.Image);
                if(System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }

                existed.Image = await employe.Photo.CreateFileAsync(_env.WebRootPath, "assets/images/website-images");

               
            }
            existed.Surname=employe.Surname;
            existed.Position= employe.Position;
            existed.Name=employe.Name;
            existed.Message=employe.Message;
            




            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

    }

