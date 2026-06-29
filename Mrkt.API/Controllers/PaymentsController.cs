using MediatR;
using Microsoft.AspNetCore.Mvc;
using Mrkt.Application.Actions.Payment;
using Mrkt.Contracts.Models.Payment;

namespace Mrkt.API.Controllers;

public class PaymentsController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Initiate a new payment and receive a payment link.</summary>
    [HttpPost("initiate")]
    public async Task<IActionResult> Initiate([FromBody] InitiatePaymentRequest request)
    {
        var command = new InitiatePaymentCommand(CurrentUserId, request.PropertyId, request.Amount, request.Description, request.Provider);
        var result = await Mediator.Send(command, HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Verify a payment by its reference and mark it as successful.</summary>
    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyPaymentRequest request)
    {
        var result = await Mediator.Send(new VerifyPaymentCommand(request.Reference), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Get the current user's payment history.</summary>
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var result = await Mediator.Send(new GetPaymentHistoryQuery(CurrentUserId), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Get a specific payment by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetPaymentDetailQuery(id, CurrentUserId), HttpContext.RequestAborted);
        return HandleResult(result);
    }
}
