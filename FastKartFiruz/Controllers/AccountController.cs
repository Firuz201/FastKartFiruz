using FastKartFiruz.Models;
using FastKartFiruz.ViewModels.UserViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastKartFiruz.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existUser = await _userManager.FindByNameAsync(vm.UserName);

            if (existUser is { })
            {
                ModelState.AddModelError("UserName", "This username is already exist");
            }

            var existEmail = await _userManager.FindByEmailAsync(vm.EmailAddress);

            if (existEmail is { })
            {
                ModelState.AddModelError("EmailAddress", "This username is already exist");
            }

            AppUser user = new()
            {
                FullName = vm.FullName,
                Email = vm.EmailAddress,
                UserName = vm.UserName,
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded == false)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }
            return Ok("Ok");
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}
