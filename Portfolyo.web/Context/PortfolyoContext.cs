using Microsoft.EntityFrameworkCore;
using Portfolyo.web.Entities;

namespace Portfolyo.web.Context
{
    public class PortfolyoContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-Q2VMMCV\\SQLEXPRESS; database=MyAcademyPortfolioDb; integrated security=true;TrustServerCertificate=true");
        }

        public DbSet<About> Abouts { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<project> Projects { get; set; }
    }

     

}
