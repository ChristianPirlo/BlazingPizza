namespace BlazingPizza.Data
{
    public class PizzaService
    {
        private readonly Pizza[] pizzas = new Pizza[]
        {
            new Pizza { Id = 1, Name = "Margherita", Price = 9.99m },
            new Pizza { Id = 2, Name = "Pepperoni", Price = 11.99m },
            new Pizza { Id = 3, Name = "Hawaiian", Price = 10.99m }
        };

        public Task<Pizza[]> GetPizzasAsync()
        {
            return Task.FromResult(pizzas);
        }
    }
}
