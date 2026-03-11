
// Order.cs
using System;

namespace PizzaOrdering
{
    public class Order
    {
        public Pizza Pizza { get; set; }
        public double TotalPrice { get; set; }

        public Order(Pizza pizza)
        {
            Pizza = pizza;
            TotalPrice = pizza.Price;
        }

        public void PrintOrder()
        {
            Console.WriteLine("Детали заказа:");
            Console.WriteLine($"Пицца: {Pizza.Name}");
            Console.WriteLine($"Общая стоимость: {TotalPrice:0.00} USD");
        }
    }
}
