using Mrkt.Domain.Enums;

namespace Mrkt.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Buyer;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}".Trim();

    public ICollection<KycRecord> KycRecords { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<Property> Properties { get; set; } = [];

    public static User Create(string firstName, string lastName, string email, string phone, string passwordHash, UserRole role) =>
        new()
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email.ToLower(),
            Phone = phone,
            PasswordHash = passwordHash,
            Role = role
        };
}
