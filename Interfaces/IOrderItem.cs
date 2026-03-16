namespace PizzaOrdering;

public interface IOrderItem
{
    double GetPrice();
    void Add(IOrderItem item);

    void Remove(IOrderItem item);
}