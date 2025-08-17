using EternaMvc.Models.PortfolioModels;

namespace EternaMvc.ViewModels
{
    public class PortfolioVM
    {
        public List<Portfolio> Portfolios { get; set; }
        public List<Category> Categories { get; set; }
    }
}
