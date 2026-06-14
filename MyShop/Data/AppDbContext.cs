using Microsoft.EntityFrameworkCore;
using MyShop.Dto;
using MyShop.Models;

namespace MyShop.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            :base(options)
        
        {
            
        }

      public DbSet<Product> Product {  get; set; }

        public DbSet<Category> Category { get; set; }

        public DbSet<User> Users { get; set; }
    }
}
