namespace PizzaOrdering;

public class CardPayment: IPaymentStrategy
{

    private double _money = 0;

    public CardPayment()
    {
        _money = 100;
    }
    
    public CardPayment(double money)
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
        Console.WriteLine($"Paying {amount} with card");
        _money -= amount;
    }
}