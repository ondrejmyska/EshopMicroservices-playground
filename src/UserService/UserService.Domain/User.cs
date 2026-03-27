namespace UserService.Domain;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public string PasswordHash { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    public User(string firstName, string lastName, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password cannot be empty");

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
    }

    public void ChangePassword(string newHashedPassword)
    {
        if (string.IsNullOrWhiteSpace(newHashedPassword))
            throw new DomainException("Password cannot be empty");

        if (newHashedPassword == PasswordHash)
            throw new DomainException("New password must be different");

        PasswordHash = newHashedPassword;
    }
}