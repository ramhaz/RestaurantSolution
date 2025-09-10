using Microsoft.EntityFrameworkCore;
using MyLibrary.Model;

public class RestaurantDbContext : DbContext
{
    // Constructor
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options)
    {
        
    }

    // DbSets = Tables
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderLine> OrderLines { get; set; }
    public DbSet<RestaurantMenuItem> MenuItems { get; set; }
    public DbSet<MenuKategori> Categories { get; set; }

    // Configure relationships and table rules
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One Order -> many OrderLines
        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderLines)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        // One Category -> many MenuItems
        modelBuilder.Entity<RestaurantMenuItem>()
            .HasOne<MenuKategori>()          // each MenuItem has one category
            .WithMany()                      // no navigation property in MenuKategori
            .HasForeignKey(mi => mi.MenuCategoryId) // FK in MenuItem
            .OnDelete(DeleteBehavior.Cascade);

        // OrderLine requires MenuItemId (FK)
        modelBuilder.Entity<OrderLine>()
            .HasOne<RestaurantMenuItem>() // link to menu item
            .WithMany()
            .HasForeignKey(ol => ol.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}