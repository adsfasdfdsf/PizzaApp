
// Payment.cs
using System;

namespace PizzaOrdering
{
    public class Payment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Получена оплата в размере {amount:0.00} USD. Спасибо за заказ!");
        }
    }
}
