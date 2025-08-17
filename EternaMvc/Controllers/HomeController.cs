using System.Diagnostics;
using EternaMvc.appDbContext;
using EternaMvc.Models;
using EternaMvc.Models.SliderModels;
using Microsoft.AspNetCore.Mvc;

namespace EternaMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly EternaDbContext _context;

        public HomeController(EternaDbContext eternaDbContext)
        {
            _context = eternaDbContext;
        }
        public IActionResult Index()
        {
            List<Slider> sliders = _context.Sliders.ToList();

            return View(sliders);
        }
    }
}
