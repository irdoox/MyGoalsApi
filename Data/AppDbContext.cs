using Microsoft.EntityFrameworkCore;
using MyGoalsApi1.Models;

namespace MyGoalsApi1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<GoalItem> Goals { get; set; }
    }
}
