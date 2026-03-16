using System.ComponentModel;

namespace PizzaOrdering;

public class PizzaFactory
{
    public static Pizza CreatePizza(string type) => type.ToLower() switch
    {
        "margherita" => new Pizza(type, 8.00),
        "pepperoni" => new Pizza(type, 10.00),
        "hawaiian" => new Pizza(type, 9.50),
        _ => new Pizza(type, 100),
    };
}