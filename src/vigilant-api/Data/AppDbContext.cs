using Microsoft.EntityFrameworkCore;
using VigilantApi.Models;  

namespace VigilantApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Bicycle> Bicycles { get; set; }
    }
}
