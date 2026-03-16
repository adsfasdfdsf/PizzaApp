namespace PizzaOrdering;

public class OlivesDecorator: Pizza
{
    public OlivesDecorator(Pizza p) 
        : base(p.Name + ", with Olives", p.Price + 15)
    { }
}