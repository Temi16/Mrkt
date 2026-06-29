using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mrkt.Application.Actions.Kyc;
using Mrkt.Contracts.Models.Kyc;

namespace Mrkt.API.Controllers;

public class KycController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Submit a KYC document for verification.</summary>
    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitKycRequest request)
    {
        var command = new SubmitKycCommand(CurrentUserId, request.DocumentType, request.DocumentUrl, request.DocumentNumber);
        var result = await Mediator.Send(command, HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Get the current user's KYC verification status.</summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var result = await Mediator.Send(new GetKycStatusQuery(CurrentUserId), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>[Admin] List all pending KYC submissions.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await Mediator.Send(new GetPendingKycQuery(), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>[Admin] Get a specific KYC record by ID.</summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetKycStatusQuery(id), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>[Admin] Approve a KYC submission.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var result = await Mediator.Send(new ApproveKycCommand(id, CurrentUserId), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>[Admin] Reject a KYC submission with a reason.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectKycRequest request)
    {
        var result = await Mediator.Send(new RejectKycCommand(id, CurrentUserId, request.ReviewNote), HttpContext.RequestAborted);
        return HandleResult(result);
    }
}
