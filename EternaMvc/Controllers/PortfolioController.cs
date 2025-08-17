using EternaMvc.appDbContext;
using EternaMvc.Models.PortfolioModels;
using EternaMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EternaMvc.Controllers
{
    public class PortfolioController : Controller
    {

        private readonly EternaDbContext _context;

        public PortfolioController(EternaDbContext eternaDbContext)
        {
            _context = eternaDbContext;
        }


        public IActionResult Index()
        {
            List<Portfolio> portfolios = _context.Portfolios.ToList();

            List<Category> categories = _context.Categories.ToList();

            PortfolioVM portfolioVM = new PortfolioVM()
            {
                Categories = categories,
                Portfolios = portfolios
            };
            return View(portfolios);
        }

        public IActionResult Detail()
        {

            return View();
        }
    }
}
