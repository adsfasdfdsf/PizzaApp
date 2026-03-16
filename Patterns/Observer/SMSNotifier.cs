namespace PizzaOrdering;

public class SMSNotifier: IOrderObserver
{
    public void Update(string status)
    {
        Console.WriteLine($"Sending sms order: {status}");
    }
}