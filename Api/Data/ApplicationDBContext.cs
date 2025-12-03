using Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions): base(dbContextOptions)
        {
                
        }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public DbSet<Portfolio> Portfolios { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Portfolio>(x => x.HasKey(p => new { p.AppUserId, p.StockId }));
            builder.Entity<Portfolio>()
                .HasOne(p => p.AppUser)
                .WithMany(p => p.portfolios)
                .HasForeignKey(p => p.AppUserId);

            builder.Entity<Portfolio>()
                .HasOne(x => x.Stock)
                .WithMany(x => x.portfolios)
                .HasForeignKey(x => x.StockId);    


            List<IdentityRole> roles = new List<IdentityRole>
            {
            new IdentityRole{Id="1", Name="Admin",NormalizedName="ADMIN"}, 
            new IdentityRole{Id="2", Name="User", NormalizedName="USER"}
            };
            builder.Entity<IdentityRole>().HasData(roles);


        }
    }
}
