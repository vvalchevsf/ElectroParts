namespace ElectroParts.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Http;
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode)
        {           
            switch (statusCode)
            {                
                case StatusCodes.Status400BadRequest:  return View("Error400");
                case StatusCodes.Status403Forbidden:return View("Error403");
                case StatusCodes.Status404NotFound: return View("Error404");
                case null: 
                case StatusCodes.Status500InternalServerError: return View("Error500");
                
            }
            return View("ErrorUnknown",statusCode);
        }

       

    }
}
