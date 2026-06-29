using FluentResults;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.Application.Abstractions;

public interface IKycService
{
    Task<Result<KycStatusResponse>> Submit(Guid userId, SubmitKycRequest request, CancellationToken ct = default);
    Task<Result<KycStatusResponse>> GetStatus(Guid userId, CancellationToken ct = default);
    Task<Result<List<KycListItem>>> GetPending(CancellationToken ct = default);
    Task<Result<KycStatusResponse>> GetById(Guid id, CancellationToken ct = default);
    Task<Result<KycStatusResponse>> Approve(Guid id, Guid adminId, CancellationToken ct = default);
    Task<Result<KycStatusResponse>> Reject(Guid id, Guid adminId, string note, CancellationToken ct = default);
}
