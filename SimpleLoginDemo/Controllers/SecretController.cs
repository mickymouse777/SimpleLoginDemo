using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace SimpleLoginDemo.Controllers
{
    [Authorize]
    public class SecretController : Controller
    {
        public IActionResult Index() => View();
    }
}