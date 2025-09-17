using Microsoft.EntityFrameworkCore;
using MyLibrary.Model;

namespace MyLibrary.Database
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext() { }
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
            : base(options) { }

        public DbSet<MenuCategoryModel> Categories { get; set; }
        public DbSet<OrderLineModel> OrderLines { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<RestaurantMenuItemModel> MenuItems { get; set; }
        
        
    }
}