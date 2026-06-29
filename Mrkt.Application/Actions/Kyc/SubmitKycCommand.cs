using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Kyc;
using Mrkt.Domain.Enums;

namespace Mrkt.Application.Actions.Kyc;

public record SubmitKycCommand(Guid UserId, DocumentType DocumentType, string DocumentUrl, string? DocumentNumber) : IRequest<Result<KycStatusResponse>>;

public class SubmitKycCommandValidator : AbstractValidator<SubmitKycCommand>
{
    public SubmitKycCommandValidator()
    {
        RuleFor(x => x.DocumentType).IsInEnum();
        RuleFor(x => x.DocumentUrl).NotEmpty().MaximumLength(1000);
    }
}

public class SubmitKycCommandHandler(IKycService kycService) : IRequestHandler<SubmitKycCommand, Result<KycStatusResponse>>
{
    public async Task<Result<KycStatusResponse>> Handle(SubmitKycCommand request, CancellationToken cancellationToken)
        => await kycService.Submit(request.UserId, new SubmitKycRequest(request.DocumentType, request.DocumentUrl, request.DocumentNumber), cancellationToken);
}
