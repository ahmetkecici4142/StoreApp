using System.Reflection;
using Data.Config;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;


namespace Data
{
    public class StoreAppContext(DbContextOptions<StoreAppContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // modelBuilder.ApplyConfiguration(new ProductConfig());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }

}