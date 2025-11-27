using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Pronia.DAL;
using Pronia.Models;
using Pronia.ViewModels;

namespace Pronia.Controllers
{
    public class BasketController : Controller
    {

        readonly AppDbContext _context;

        public BasketController(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            List<BasketItemVM> item = new List<BasketItemVM>();

            if (Request.Cookies["Basket"]!=null)
            {
                List<BasketCookiesVM> baskets= JsonConvert.DeserializeObject<List<BasketCookiesVM>>(Request.Cookies["Basket"]);

                for (int i = 0; i < baskets.Count; i++)
                {
                    Product product = await _context.Products.
                        Include(x=>x.ProductImages.Where(x=>x.IsPrimary==true)).
                        FirstOrDefaultAsync(x => x.Id == baskets[i].Id);


                    item.Add(new BasketItemVM
                    {
                        Name = product.Name,
                        Price = product.Price,
                        Count = baskets[i].Count,
                        Image = product.ProductImages[0].Image

                    }) ;
                
                }
   }
            return View(item);
        }




        public async Task<IActionResult> AddBasket(int?id)
        {
            if(id == null || id < 1)
            {
                return BadRequest();
            }
            Product existed = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);

            if(existed == null)
            {
                return NotFound();
            }
            List<BasketCookiesVM> basket;
            if (Request.Cookies["Basket"] == null) 
            {
                 basket = new List<BasketCookiesVM>();
                basket.Add(new BasketCookiesVM
                {
                    Id = existed.Id,
                    Count = 1
                });
            }
            else
            {
               basket=  JsonConvert.DeserializeObject<List<BasketCookiesVM>>(Request.Cookies["Basket"]);
              
                BasketCookiesVM basketexsted =basket.FirstOrDefault(x=>x.Id==existed.Id);
                if(basketexsted != null)
                {
                    basketexsted.Count++;
                }
                else
                {
                    basket.Add(new BasketCookiesVM
                    {
                        Id = existed.Id,
                        Count = 1
                    });

                }
                
            }
            

           string json = JsonConvert.SerializeObject(basket);

            Response.Cookies.Append("Basket", json);

            return RedirectToAction("Index","Home");
        }



        public IActionResult GetBasket(int id)
        {
            List<BasketCookiesVM> basketCookies = JsonConvert.DeserializeObject<List<BasketCookiesVM>>(Request.Cookies["Basket"]);
            return Json(basketCookies);

        }







    }
}
