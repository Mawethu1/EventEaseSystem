using Microsoft.AspNetCore.Mvc;

namespace EventEaseSystem.Services
{
    public class SearchService : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
