namespace PizzaOrdering;

public class PaymentAdapter: IPaymentStrategy
{
    private LegacyPaymentService _paymentService;

    public PaymentAdapter(LegacyPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
    
    public void Pay(double amount)
    {
        _paymentService.PayWithCard(amount);
    }
}