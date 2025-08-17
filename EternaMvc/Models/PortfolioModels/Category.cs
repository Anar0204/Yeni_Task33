namespace EternaMvc.Models.PortfolioModels
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CategoryPortfolio> CategoryPortfolios { get; set; }
    }
}
