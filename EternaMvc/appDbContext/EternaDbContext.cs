using Microsoft.EntityFrameworkCore;

namespace EternaMvc.appDbContext
{
    using EternaMvc.Models.PortfolioModels;
    using EternaMvc.Models.SliderModels;
    using Microsoft.EntityFrameworkCore;

    public class EternaDbContext : DbContext
    {
        public EternaDbContext(DbContextOptions<EternaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<CategoryPortfolio> CategoryPortfolios { get; set; }
        public DbSet<Slider> Sliders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CategoryPortfolio>()
                .HasKey(cp => new { cp.CategoryId, cp.PortfolioId });

            modelBuilder.Entity<CategoryPortfolio>()
                .HasOne(cp => cp.Category)
                .WithMany(c => c.CategoryPortfolios)
                .HasForeignKey(cp => cp.CategoryId);

            modelBuilder.Entity<CategoryPortfolio>()
                .HasOne(cp => cp.Portfolio)
                .WithMany(p => p.CategoryPortfolios)
                .HasForeignKey(cp => cp.PortfolioId);
        }
    }

}
