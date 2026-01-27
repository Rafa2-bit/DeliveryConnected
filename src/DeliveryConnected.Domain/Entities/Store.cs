public class Store : User
{
    public Store(string name, string email)
        : base(name, email, UserRole.Store) { }

    public Order CreateOrder()
    {
        return new Order(Id);
    }
}
