using Microsoft.AspNetCore.Mvc;

namespace ReyhanOdevDagitimPortali.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Ogrenci"))
                {
                    return RedirectToAction("Index", "Student");
                }
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Login", "Account");
        }
    }
}
