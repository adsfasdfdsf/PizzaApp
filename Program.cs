
// Program.cs
using System;

namespace PizzaOrdering
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в систему заказа пиццы!");
            Console.WriteLine("Доступные пиццы:");
            Console.WriteLine("1. Margherita - 8.00 USD");
            Console.WriteLine("2. Pepperoni  - 10.00 USD");
            Console.WriteLine("3. Hawaiian   - 9.50 USD");
            Console.Write("Пожалуйста, выберите пиццу (1-3): ");
            
            string input = Console.ReadLine();
            Pizza selectedPizza = null;

            switch (input)
            {
                case "1":
                    selectedPizza = new Pizza("Margherita", 8.00);
                    break;
                case "2":
                    selectedPizza = new Pizza("Pepperoni", 10.00);
                    break;
                case "3":
                    selectedPizza = new Pizza("Hawaiian", 9.50);
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Завершение работы.");
                    return;
            }
            
            Order order = new Order(selectedPizza);
            order.PrintOrder();
            
            Payment payment = new Payment();
            payment.Pay(order.TotalPrice);
            
            Console.WriteLine("Заказ завершён. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }
    }
}
