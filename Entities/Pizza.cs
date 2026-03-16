
// Pizza.cs
using System;

namespace PizzaOrdering
{
    public class Pizza: IOrderItem
    {
        private List<IOrderItem> _components = new();
    
        public string Name { get; set; }
        public double Price { get; set; }
        
        public Pizza(string name, double price)
        {
            Name = name;
            Price = price;
        }
        
        public double GetPrice(){
            double sum = Price;
            foreach (var item in _components)
            {
                sum += item.GetPrice();
            }
            return sum;
        }

        public void Add(IOrderItem item)
        {
            _components.Add(item);
        }
    
        public void Remove(IOrderItem item)
        {
            _components.Remove(item);
        }
    }
}
