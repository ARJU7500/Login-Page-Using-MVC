using Microsoft.AspNetCore.Mvc;

namespace mvcProject.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
