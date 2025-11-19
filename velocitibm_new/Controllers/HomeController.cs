using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using velocitibm_new.Models;

namespace velocitibm_new.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            return View();
        }


        [Route("civil-materials")]
        public IActionResult civilMaterials()
        {
            return View();
        }
        [Route("plumbing-materials")]
        public IActionResult plumbingMaterials()
        {
            return View();
        }
        [Route("electrical-material")]
        public IActionResult electricalMaterial()
        {
            return View();
        }
        [Route("sanitory-materials")]
        public IActionResult sanitoryMaterials()
        {
            return View();
        }
        [Route("ac-materials")]
        public IActionResult acMaterials()
        {
            return View();
        }
        [Route("cleaning-materials")]
        public IActionResult cleaningMaterials()
        {
            return View();
        }
        [Route("Hardware-tools")]
        public IActionResult HardwareTools()
        {
            return View();
        }
        [Route("paint-coat")]
        public IActionResult paintCoat()
        {
            return View();
        }
        [Route("about-us")]
        public IActionResult aboutUs()
        {
            return View();
        }
        [Route("contact-us")]
        public IActionResult contactUs()
        {
            return View();
        }
        [Route("products")]
        public IActionResult products()
        {
            return View();
        }

        [Route("form")]
        public IActionResult form()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
