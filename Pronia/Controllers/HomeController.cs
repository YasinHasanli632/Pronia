using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia.DAL;
using Pronia.Models;
using Pronia.ViewModels;
using System.Collections.Generic;
using System.Drawing;

namespace Pronia.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Slide> slides = _context.Slides.OrderBy(s => s.Order).Take(3).ToList();
            List<Employe> clients = _context.Employees.ToList();
            List<Product> products = _context.Products.Include(p => p.Category).Include(p => p.ProductImages).ToList();

            HomeVM homeVM = new HomeVM
            {
                slides = slides,
                employes = clients,
                products = products
            };

            return View(homeVM);

          
        }
        public IActionResult Details()
        {
            return View();
        }
    }
}
