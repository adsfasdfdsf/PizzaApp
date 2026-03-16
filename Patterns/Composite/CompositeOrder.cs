namespace PizzaOrdering;

public class CompositeOrder: IOrderItem
{
    private List<IOrderItem> _components = new();
    
    public double GetPrice(){
        double sum = 0;
        foreach (var item in _components)
        {
            sum += item.GetPrice();
        }
        return sum;
    }

    public void Add(IOrderItem item)
    {
        _components.Add(item);
    }
    
    public void Remove(IOrderItem item)
    {
        _components.Remove(item);
    }
}