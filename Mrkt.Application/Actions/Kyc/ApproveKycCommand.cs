using FluentResults;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.Application.Actions.Kyc;

public record ApproveKycCommand(Guid Id, Guid AdminId) : IRequest<Result<KycStatusResponse>>;

public class ApproveKycCommandHandler(IKycService kycService) : IRequestHandler<ApproveKycCommand, Result<KycStatusResponse>>
{
    public async Task<Result<KycStatusResponse>> Handle(ApproveKycCommand request, CancellationToken cancellationToken)
        => await kycService.Approve(request.Id, request.AdminId, cancellationToken);
}
