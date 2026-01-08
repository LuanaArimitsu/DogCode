using Microsoft.AspNetCore.Mvc;

namespace DogCode.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetImage(int code)
        {
            string imageUrl = $"https://http.dog/{code}.jpg";

            ViewData["ImageUrl"] = imageUrl;
            ViewData["StatusCode"] = code;
 
            return View("Index");
        }
    }
}
