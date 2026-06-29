using Mrkt.Domain.Enums;

namespace Mrkt.Contracts.Models.Payment;

public record InitiatePaymentRequest(
    Guid? PropertyId,
    decimal Amount,
    string? Description,
    PaymentProvider Provider
);

public record VerifyPaymentRequest(
    string Reference
);

public record InitiatePaymentResponse(
    Guid PaymentId,
    string Reference,
    string PaymentUrl,
    decimal Amount,
    string Currency
);

public record PaymentResponse(
    Guid Id,
    decimal Amount,
    string Currency,
    PaymentStatus Status,
    string Reference,
    PaymentProvider Provider,
    string? Description,
    DateTime CreatedAt,
    DateTime? CompletedAt
);
