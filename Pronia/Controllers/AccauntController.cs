using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pronia.Models;
using Pronia.ViewModels;

namespace Pronia.Controllers
{
    public class AccauntController : Controller
    {
        readonly UserManager<AppUser> _user;
        private readonly SignInManager<AppUser> _signInManager;

        public AccauntController(UserManager<AppUser> user,SignInManager<AppUser> signInManager)
        {
            _user = user;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(RegisterVM register)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }
            AppUser user = new AppUser
            {
                Name = register.Name,
                Email = register.Email,
                UserName = register.Username,

            };
          IdentityResult result=  await _user.CreateAsync(user,register.Pasword);
          if(!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
                return View();
            }
            
          await _signInManager.SignInAsync(user,  false);

          return RedirectToAction(nameof(Index));
        }
    }
}
