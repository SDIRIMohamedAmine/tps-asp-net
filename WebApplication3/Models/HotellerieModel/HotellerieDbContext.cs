using Microsoft.EntityFrameworkCore;
using WebApplication3.Models.HotellerieModel;

namespace Hotellerie_X.Models.HotellerieModel
{
    public class HotellerieDbContext : DbContext
    {
             public HotellerieDbContext(DbContextOptions<HotellerieDbContext> options) : base(options)
        {
        }

               public virtual DbSet<Hotel> Hotels { get; set; }
        public DbSet<WebApplication3.Models.HotellerieModel.Appreciation> Appreciation { get; set; } = default!;
    }
}