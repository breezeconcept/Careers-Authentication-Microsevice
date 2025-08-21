namespace AuthSystem.Domain.Entities;

public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; private set; }

    private User() { } // EF Core needs a private constructor

    public User(string email, string passwordHash, string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        Email = email.ToLowerInvariant();
        PasswordHash = passwordHash;
        PhoneNumber = phoneNumber;
    }

    public void UpdateLastLogin()
    {
        LastLogin = DateTime.UtcNow;
    }
}
