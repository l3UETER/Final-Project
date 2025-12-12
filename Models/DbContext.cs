using Microsoft.EntityFrameworkCore;
namespace Final_Project.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
    {

    }

    public DbSet<Restaurant> Restaurants {get; set;}
    public DbSet<MenuItem> MenuItems {get; set;}
    public DbSet<Review> Reviews {get; set;}
}