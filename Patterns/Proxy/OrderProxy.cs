namespace PizzaOrdering;

public class OrderProxy: IOrder
{
    private readonly IOrder _realOrder;
    private readonly User _currentUser;
    
    public OrderProxy(IOrder realOrder, User currentUser)
    {
        _realOrder = realOrder ?? throw new ArgumentNullException(nameof(realOrder));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
    }
    
    public void PrintOrder()
    {
        
        _realOrder.PrintOrder();
    }
    
    public double GetTotalPrice()
    {
        if (CanGetTotalPrice())
        {
            return _realOrder.GetTotalPrice();
        }

        return 0;
    }
    
    
    private bool CanGetTotalPrice()
    {
        if (_currentUser.IsAdmin || _currentUser.IsManager)
        {
            Console.WriteLine($"Can get total price role {_currentUser.Role}");
            return true;
        }
        Console.WriteLine($"Can not get total price order role {_currentUser.Role}");
        return _currentUser.CanModifyOrders;
    }
}

