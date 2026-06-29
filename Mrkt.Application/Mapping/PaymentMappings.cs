using Mrkt.Contracts.Models.Payment;
using Mrkt.Domain.Entities;

namespace Mrkt.Application.Mapping;

public static class PaymentMappings
{
    public static PaymentResponse ToResponse(this Payment p) =>
        new(p.Id, p.Amount, p.Currency, p.Status, p.Reference, p.Provider, p.Description, p.CreatedAt, p.CompletedAt);

    public static InitiatePaymentResponse ToInitiateResponse(this Payment p) =>
        new(p.Id, p.Reference, p.PaymentUrl!, p.Amount, p.Currency);
}
