namespace PizzaOrdering;

public class LegacyPaymentService
{
    private double _money = 0;

    public LegacyPaymentService()
    {
        _money = 100;
    }
    
    public void PayWithCard(double amount) {
        if (_money < amount)
        {
            Console.WriteLine("Not enough money");
            return;
        }
        Console.WriteLine($"Paying {amount} with card");
        _money -= amount;
    }
}