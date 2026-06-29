using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.Application.Actions.Kyc;

public record RejectKycCommand(Guid Id, Guid AdminId, string ReviewNote) : IRequest<Result<KycStatusResponse>>;

public class RejectKycCommandValidator : AbstractValidator<RejectKycCommand>
{
    public RejectKycCommandValidator()
    {
        RuleFor(x => x.ReviewNote).NotEmpty().WithMessage("A rejection reason is required.");
    }
}

public class RejectKycCommandHandler(IKycService kycService) : IRequestHandler<RejectKycCommand, Result<KycStatusResponse>>
{
    public async Task<Result<KycStatusResponse>> Handle(RejectKycCommand request, CancellationToken cancellationToken)
        => await kycService.Reject(request.Id, request.AdminId, request.ReviewNote, cancellationToken);
}
