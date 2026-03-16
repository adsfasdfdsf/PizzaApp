namespace PizzaOrdering;

public class User
{

    public string Role { get; set; }
    
    public bool IsAdmin => Role == "Admin";
    public bool IsManager => Role == "Manager";
    public bool CanModifyOrders => Role == "Customer" || IsManager || IsAdmin;
    
    public User(string role)
    {
        Role = role;
    }
}