using EternaMvc.appDbContext;
using EternaMvc.Models.PortfolioModels;
using EternaMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            List<Portfolio> portfolios = _context.Portfolios
                .Include(p => p.CategoryPortfolios)
                    .ThenInclude(cp => cp.Category)
                .ToList();

            List<Category> categories = _context.Categories.Include(x => x.CategoryPortfolios).ToList();

            PortfolioVM portfolioVM = new PortfolioVM()
            {
                Categories = categories,
                Portfolios = portfolios,
            };
            return View(portfolioVM);
        }

        public IActionResult Detail(int Id)
        {
            Portfolio portfolio = _context.Portfolios.SingleOrDefault(p => p.Id == Id);
            return View(portfolio);
        }
    }
}
