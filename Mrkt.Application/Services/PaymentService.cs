using FluentResults;
using Microsoft.EntityFrameworkCore;
using Mrkt.Application.Abstractions;
using Mrkt.Application.Mapping;
using Mrkt.Contracts.Models.Payment;
using Mrkt.Domain.Entities;
using Mrkt.Domain.Enums;
using Mrkt.Infrastructure.Data;

namespace Mrkt.Application.Services;

public class PaymentService(AppDbContext db) : IPaymentService
{
    public async Task<Result<InitiatePaymentResponse>> Initiate(Guid userId, InitiatePaymentRequest request, CancellationToken ct = default)
    {
        var reference = $"MRKT-{Guid.NewGuid():N}".ToUpper()[..20];
        var paymentUrl = $"https://payment.mock/{request.Provider.ToString().ToLower()}/pay?ref={reference}&amount={request.Amount}";

        var payment = Payment.Create(userId, request.PropertyId, request.Amount, request.Provider, reference, paymentUrl, request.Description);

        db.Payments.Add(payment);
        await db.SaveChangesAsync(ct);

        return Result.Ok(payment.ToInitiateResponse());
    }

    public async Task<Result<PaymentResponse>> Verify(string reference, CancellationToken ct = default)
    {
        var payment = await db.Payments.FirstOrDefaultAsync(p => p.Reference == reference, ct);
        if (payment is null)
            return Result.Fail<PaymentResponse>("Payment record not found.");

        if (payment.Status != PaymentStatus.Pending)
            return Result.Fail<PaymentResponse>($"Payment is already in '{payment.Status}' state.");

        payment.MarkSuccessful();
        await db.SaveChangesAsync(ct);

        return Result.Ok(payment.ToResponse());
    }

    public async Task<Result<List<PaymentResponse>>> GetHistory(Guid userId, CancellationToken ct = default)
    {
        var payments = await db.Payments
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

        return Result.Ok(payments.Select(p => p.ToResponse()).ToList());
    }

    public async Task<Result<PaymentResponse>> GetById(Guid id, Guid userId, CancellationToken ct = default)
    {
        var payment = await db.Payments.FindAsync([id], ct);
        if (payment is null || payment.UserId != userId)
            return Result.Fail<PaymentResponse>("Payment not found.");

        return Result.Ok(payment.ToResponse());
    }
}
