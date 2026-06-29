using FluentResults;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Payment;

namespace Mrkt.Application.Actions.Payment;

public record GetPaymentDetailQuery(Guid Id, Guid UserId) : IRequest<Result<PaymentResponse>>;

public class GetPaymentDetailQueryHandler(IPaymentService paymentService) : IRequestHandler<GetPaymentDetailQuery, Result<PaymentResponse>>
{
    public async Task<Result<PaymentResponse>> Handle(GetPaymentDetailQuery request, CancellationToken cancellationToken)
        => await paymentService.GetById(request.Id, request.UserId, cancellationToken);
}
