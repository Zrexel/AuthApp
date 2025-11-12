using Microsoft.AspNetCore.Mvc;
using AuthorizationApp.Models;
using System.Collections.Generic; 
using System.Linq; 
using Microsoft.AspNetCore.Http; 

namespace AuthorizationApp.Controllers
{
    public class AccountController : Controller
    {
        //Fake dataBase
        private static List<User> _users = new List<User>();


        [HttpGet]
        public IActionResult Register()
        {
            return View(); 
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_users.Any(u => u.Login == model.Login))
                {
                    ModelState.AddModelError("", "Цей логін вже зайнятий.");
                    return View(model);
                }

                var user = new User { Login = model.Login, Email = model.Email, Password = model.Password };
                _users.Add(user);

                return RedirectToAction("Login");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _users.FirstOrDefault(u => u.Login == model.Login && u.Password == model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserLogin", user.Login);

                    return RedirectToAction("Welcome");
                }

                ModelState.AddModelError("", "Неправильний логін або пароль.");
            }
            return View(model);
        }


        [HttpGet]
        public IActionResult Welcome()
        {
            var userLogin = HttpContext.Session.GetString("UserLogin");
            if (string.IsNullOrEmpty(userLogin))
            {
                return RedirectToAction("Login"); 
            }

            ViewBag.User = userLogin;
            return View();
        }


        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserLogin");
            return RedirectToAction("Login");
        }
    }
}