using Microsoft.AspNetCore.Mvc;

namespace TB3.AuthMvcApp.Controllers
{
    public class AccessDeniedController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
