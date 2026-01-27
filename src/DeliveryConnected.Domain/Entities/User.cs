public abstract class User
{
    public Guid Id { get; protected set; }
    public string Name { get; protected set; }
    public string Email { get; protected set; }
    public UserRole Role { get; protected set; }
    public bool IsActive { get; protected set; }

    protected User() { }

    protected User(string name, string email, UserRole role)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        Role = role;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
