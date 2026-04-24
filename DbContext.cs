using Lab1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab1
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
        public DbSet<Calculation> Calculations { get; set; }
    }

}
