namespace PizzaOrdering;

public class CheeseDecorator: Pizza
{
    public CheeseDecorator(Pizza p) 
        : base(p.Name + ", with Cheese", p.Price + 20)
    { }
}