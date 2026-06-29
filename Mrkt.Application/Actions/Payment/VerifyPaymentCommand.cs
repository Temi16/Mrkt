using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Payment;

namespace Mrkt.Application.Actions.Payment;

public record VerifyPaymentCommand(string Reference) : IRequest<Result<PaymentResponse>>;

public class VerifyPaymentCommandValidator : AbstractValidator<VerifyPaymentCommand>
{
    public VerifyPaymentCommandValidator()
    {
        RuleFor(x => x.Reference).NotEmpty();
    }
}

public class VerifyPaymentCommandHandler(IPaymentService paymentService) : IRequestHandler<VerifyPaymentCommand, Result<PaymentResponse>>
{
    public async Task<Result<PaymentResponse>> Handle(VerifyPaymentCommand request, CancellationToken cancellationToken)
        => await paymentService.Verify(request.Reference, cancellationToken);
}
