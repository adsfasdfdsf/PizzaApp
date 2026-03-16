namespace PizzaOrdering;

public class CustomerNotifier: IOrderObserver
{
    public void Update(string status)
    {
        Console.WriteLine($"Customer your order: {status}");
    }
}