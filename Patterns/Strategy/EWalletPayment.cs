namespace PizzaOrdering;

public class EWalletPayment: IPaymentStrategy
{
    private double _money = 0;

    public EWalletPayment()
    {
        _money = 100;
    }
    
    public EWalletPayment(double money)
    {
        _money = money;
    }
    
    public void Pay(double amount)
    {
        if (_money < amount)
        {
            Console.WriteLine("Not enough money");
            return;
        }
        Console.WriteLine($"Paying {amount} with ewallet");
        _money -= amount;
    }
}