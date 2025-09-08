using Microsoft.EntityFrameworkCore;

namespace APILoanProduct.Models
{
    public class context : DbContext
    {
        public context() { }

        public context(DbContextOptions options) : base(options)
        {
        }

        public DbSet<LoanProduct> LoanProducts { get; set; }

        public DbSet<AccountSettings> AccountSettings { get; set; }

        public DbSet<InterestRate> interestRates { get; set; }

        public DbSet<LoanAmountDetails> LoanAmountDetails { get; set; }

        public DbSet<LoanDocuments> LoanDocuments { get; set; }

        public DbSet<RepaymentDetails> RepaymentDetails { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("data source = YASH_MALLADI; database = lp; integrated security = true; trustservercertificate = true;");


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            // LoanAmountDetails one-to-one
            modelBuilder.Entity<LoanProduct>()
                .HasOne(lp => lp.LoanAmountDetails)
                .WithOne(l => l.LoanProduct)
                .HasForeignKey<LoanAmountDetails>(l => l.ProductId);

            // InterestRate one-to-one
            modelBuilder.Entity<LoanProduct>()
                .HasOne(lp => lp.InterestRate)
                .WithOne(i => i.LoanProduct)
                .HasForeignKey<InterestRate>(i => i.ProductId);

            // RepaymentDetails one-to-one
            modelBuilder.Entity<LoanProduct>()
                .HasOne(lp => lp.RepaymentDetails)
                .WithOne(r => r.LoanProduct)
                .HasForeignKey<RepaymentDetails>(r => r.ProductId);

            // LoanDocuments one-to-one
            modelBuilder.Entity<LoanProduct>()
                .HasOne(lp => lp.Documents)
                .WithOne(d => d.LoanProduct)
                .HasForeignKey<LoanDocuments>(d => d.ProductId);

            // ProdAvailability one-to-one
            modelBuilder.Entity<LoanProduct>()
                .HasOne(lp => lp.ProductAvailability)
                .WithOne(p => p.LoanProduct)
                .HasForeignKey<ProductAvailability>(p => p.ProductId);



        }
    }
}
