using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace SimpleLoginDemo.Controllers
{
    public class AccountController : Controller
    {
        // For our Demo only: hard-coded credentials
        private const string DemoEmail = "teacher@example.com";
        private const string DemoPassword = "letmein"; 


        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            // 1) Verify credentials (here: simple string compare)
            if (email == DemoEmail && password == DemoPassword)
            {
                // 2) Build identity with two claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "Teacher"),
                    new Claim(ClaimTypes.Email, DemoEmail)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);


                // 3) Issue the auth cookie
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);


                // 4) Go back where we came from, or to a protected page
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);


                return RedirectToAction("Index", "Secret");
            }


            // Invalid: show error
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}