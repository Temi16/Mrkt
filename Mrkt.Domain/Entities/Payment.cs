using Mrkt.Domain.Enums;

namespace Mrkt.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? PropertyId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "NGN";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Reference { get; set; } = string.Empty;
    public string? PaymentUrl { get; set; }
    public PaymentProvider Provider { get; set; } = PaymentProvider.Paystack;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public User User { get; set; } = null!;
    public Property? Property { get; set; }

    public static Payment Create(Guid userId, Guid? propertyId, decimal amount, PaymentProvider provider, string reference, string paymentUrl, string? description) =>
        new()
        {
            UserId = userId,
            PropertyId = propertyId,
            Amount = amount,
            Provider = provider,
            Reference = reference,
            PaymentUrl = paymentUrl,
            Description = description
        };

    public void MarkSuccessful()
    {
        Status = PaymentStatus.Successful;
        CompletedAt = DateTime.UtcNow;
    }
}
