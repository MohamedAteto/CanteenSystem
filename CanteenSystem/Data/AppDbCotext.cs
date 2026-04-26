using Microsoft.EntityFrameworkCore;

namespace CanteenSystem.Data
{
    public class AppDbCotext : DbContext
    {
        public AppDbCotext(DbContextOptions<AppDbCotext> options) : base(options)
        {
        }
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Staff> Staffs { get; set; }
        public DbSet<Models.FoodItem> FoodItems { get; set; }
        public DbSet<Models.Order> Orders { get; set; }
    }
}
