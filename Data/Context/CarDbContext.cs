using Magazin_41.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Magazin_41.Data.Context
{
    public class CarDbContext : DbContext 
    {
        public CarDbContext(DbContextOptions<CarDbContext> options) : base(options)
        {
            Database.EnsureCreated(); //Создает бд при первом обращении к ней
        }

       public DbSet<Car> Cars { get; set; }
       public DbSet<Category> Categories { get; set; }
    }
}
