using FluentResults;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.Application.Actions.Kyc;

public record GetKycStatusQuery(Guid UserId) : IRequest<Result<KycStatusResponse>>;

public class GetKycStatusQueryHandler(IKycService kycService) : IRequestHandler<GetKycStatusQuery, Result<KycStatusResponse>>
{
    public async Task<Result<KycStatusResponse>> Handle(GetKycStatusQuery request, CancellationToken cancellationToken)
        => await kycService.GetStatus(request.UserId, cancellationToken);
}
