using FluentResults;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Payment;

namespace Mrkt.Application.Actions.Payment;

public record GetPaymentHistoryQuery(Guid UserId) : IRequest<Result<List<PaymentResponse>>>;

public class GetPaymentHistoryQueryHandler(IPaymentService paymentService) : IRequestHandler<GetPaymentHistoryQuery, Result<List<PaymentResponse>>>
{
    public async Task<Result<List<PaymentResponse>>> Handle(GetPaymentHistoryQuery request, CancellationToken cancellationToken)
        => await paymentService.GetHistory(request.UserId, cancellationToken);
}
