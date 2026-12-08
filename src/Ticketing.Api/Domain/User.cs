namespace Ticketing.Api.Domain;

public enum UserRole
{
    Customer,
    Organizer,
}

public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public DateTimeOffset CreatedAt { get; set; }
}
