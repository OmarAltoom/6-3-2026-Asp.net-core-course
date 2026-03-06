using Microsoft.AspNetCore.Mvc;

namespace Pioneersacademy.Web.Controllers
{
    public class UserController : Controller
    {  
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult AllUsers()
        {
            return View();
        }
    }
}
