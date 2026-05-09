using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
        }

        public DbSet<School> Schools { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<School>().HasData(
                new School
                {
                    Id = 1,
                    Name = "ENISo",
                    Sections = "IA, GTE, GMP",
                    Director = "Director 1",
                    Rating = 3.5,
                    WebSite = "http://www.eniso.rnu.tn"
                },
                new School
                {
                    Id = 2,
                    Name = "ENIM",
                    Sections = "Mécanique, énergétique, textile",
                    Director = "Director 2",
                    Rating = 4.0
                    // No WebSite (nullable)
                },
                new School
                {
                    Id = 3,
                    Name = "ENIT",
                    Sections = "Télécom, Info, Indus",
                    Director = "Director 3",
                    Rating = 4.5,
                    WebSite = "http://www.enit.rnu.tn"
                }
            );
        }
    }
}