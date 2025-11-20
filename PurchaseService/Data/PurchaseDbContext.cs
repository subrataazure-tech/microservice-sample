using Microsoft.EntityFrameworkCore;
using PurchaseService.Models;

namespace PurchaseService.Data
{
    public class PurchaseDbContext: DbContext
    {
        public PurchaseDbContext(DbContextOptions<PurchaseDbContext> options)
            : base(options) { }

        public DbSet<Purchase> Purchases { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Purchase>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
