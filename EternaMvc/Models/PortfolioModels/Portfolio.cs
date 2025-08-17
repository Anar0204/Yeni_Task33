namespace EternaMvc.Models.PortfolioModels
{
    public class Portfolio
    {
        public int Id { get; set; }
        public string Client {  get; set; }
        public DateTime ProjectDate { get; set; }
        public string ProjectURL { get; set; }
        public string imageUrl { get; set; }
        public List<CategoryPortfolio> CategoryPortfolios { get; set; }

    }
}
