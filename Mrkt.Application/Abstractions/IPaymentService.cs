using FluentResults;
using Mrkt.Contracts.Models.Payment;

namespace Mrkt.Application.Abstractions;

public interface IPaymentService
{
    Task<Result<InitiatePaymentResponse>> Initiate(Guid userId, InitiatePaymentRequest request, CancellationToken ct = default);
    Task<Result<PaymentResponse>> Verify(string reference, CancellationToken ct = default);
    Task<Result<List<PaymentResponse>>> GetHistory(Guid userId, CancellationToken ct = default);
    Task<Result<PaymentResponse>> GetById(Guid id, Guid userId, CancellationToken ct = default);
}
