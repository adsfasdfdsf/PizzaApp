namespace PizzaOrdering;

public interface IOrderObserver
{
    void Update(string status);
}