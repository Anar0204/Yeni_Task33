namespace EternaMvc.Models.PortfolioModels
{
    public class CategoryPortfolio
    {
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int PortfolioId { get; set; }
        public Portfolio Portfolio { get; set; }
    }
}
