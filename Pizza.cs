
// Pizza.cs
using System;

namespace PizzaOrdering
{
    public class Pizza
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Pizza(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}
