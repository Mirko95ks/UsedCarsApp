using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace UsedCarsApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // opciono – ograniči na admin role
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
