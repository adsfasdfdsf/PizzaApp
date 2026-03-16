namespace PizzaOrdering;

public interface IOrderObservable
{
    void Attach(IOrderObserver observer);
    void UpdateStatus(string status);
}