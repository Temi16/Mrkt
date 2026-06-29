using FluentResults;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.Application.Actions.Kyc;

public record GetPendingKycQuery : IRequest<Result<List<KycListItem>>>;

public class GetPendingKycQueryHandler(IKycService kycService) : IRequestHandler<GetPendingKycQuery, Result<List<KycListItem>>>
{
    public async Task<Result<List<KycListItem>>> Handle(GetPendingKycQuery request, CancellationToken cancellationToken)
        => await kycService.GetPending(cancellationToken);
}
