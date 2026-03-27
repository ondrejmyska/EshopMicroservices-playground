namespace OrderService.Domain;

//Readonly copy of user from UserService, synced by events
public class UserReference
{
    public Guid Id { get; private set; }

    public string FullName { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private UserReference(){}
    
    public UserReference(Guid id, string fullName, DateTime createdAt)
    {
        Id = id;
        FullName = fullName;
        CreatedAt = createdAt;
    }
    
    
    public void SetFullName(string fullName)
    {
        FullName = fullName;
    }

    public void SetCreatedAt(DateTime createdAt)
    {
        CreatedAt = createdAt;
    }
}