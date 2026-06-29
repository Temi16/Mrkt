using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Payment;
using Mrkt.Domain.Enums;

namespace Mrkt.Application.Actions.Payment;

public record InitiatePaymentCommand(Guid UserId, Guid? PropertyId, decimal Amount, string? Description, PaymentProvider Provider) : IRequest<Result<InitiatePaymentResponse>>;

public class InitiatePaymentCommandValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        RuleFor(x => x.Provider).IsInEnum();
    }
}

public class InitiatePaymentCommandHandler(IPaymentService paymentService) : IRequestHandler<InitiatePaymentCommand, Result<InitiatePaymentResponse>>
{
    public async Task<Result<InitiatePaymentResponse>> Handle(InitiatePaymentCommand request, CancellationToken cancellationToken)
        => await paymentService.Initiate(request.UserId,
            new InitiatePaymentRequest(request.PropertyId, request.Amount, request.Description, request.Provider),
            cancellationToken);
}
