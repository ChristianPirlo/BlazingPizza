using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Data
{
    public class PizzaContext : DbContext
    {
        public PizzaContext(DbContextOptions<PizzaContext> options) : base(options) { }

        public DbSet<Pizza> Pizzas => Set<Pizza>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pizza>().HasData(
                new Pizza { Id = 1, Name = "Pepperoni", Price = 8.99m },
                new Pizza { Id = 2, Name = "Veggie", Price = 7.99m },
                new Pizza { Id = 3, Name = "Meat Lovers", Price = 9.99m }
            );
        }
    }
}
