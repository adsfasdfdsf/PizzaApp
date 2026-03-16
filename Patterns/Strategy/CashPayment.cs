namespace PizzaOrdering;

public class CashPayment: IPaymentStrategy
{
    private double _money = 0;

    public CashPayment(double money)
    {
        _money = money;
    }
    
    public CashPayment()
    {
        _money = 100;
    }
    
    public void Pay(double amount)
    {
        if (_money < amount)
        {
            Console.WriteLine("Not enough money");
            return;
        }
        Console.WriteLine($"Paying {amount} with cash");
        _money -= amount;
    }
}