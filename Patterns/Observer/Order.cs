
// Order.cs
using System;

namespace PizzaOrdering
{
    public class Order: IOrderObservable, IOrder
    {
        
        public Pizza Pizza { get; set; }

        private List<IOrderObserver> _observers = new();
        
        public Order(Pizza pizza)
        {
            Pizza = pizza;
        }

        public void PrintOrder()
        {
            Console.WriteLine("Детали заказа:");
            Console.WriteLine($"Пицца: {Pizza.Name}");
            Console.WriteLine($"Общая стоимость: {Pizza.GetPrice():0.00} USD");
        }

        public double GetTotalPrice()
        {
            return Pizza.GetPrice();
        }
        
        public void Attach(IOrderObserver observer)
        {
            _observers.Add(observer);
        }

        public void UpdateStatus(string status)
        {
            foreach (var observer in _observers)
            {
                observer.Update(status);
            }
        }
        
    }
}
