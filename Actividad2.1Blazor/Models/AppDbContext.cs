using Microsoft.EntityFrameworkCore;

namespace Actividad2._1Blazor.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Material> Materiales { get; set; }
    }
}