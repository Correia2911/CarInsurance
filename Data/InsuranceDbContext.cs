using System.Data.Entity;
using CarInsurance.Models;

namespace CarInsurance.Data
{
    public class InsuranceDbContext : DbContext
    {
        public InsuranceDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<Insuree> Insurees { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Insuree>()
                .Property(insuree => insuree.Quote)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
