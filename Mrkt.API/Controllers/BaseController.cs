using System.Security.Claims;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mrkt.Contracts.Models;

namespace Mrkt.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    protected readonly IMediator Mediator = mediator;

    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected string CurrentUserRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(BaseResponse<T>.CreateSuccess(result.Value));

        var firstError = result.Errors.FirstOrDefault();
        if (firstError is null)
            return StatusCode(500, BaseResponse.CreateFailure("An unknown error occurred."));

        var message = firstError.Message;

        if (message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            return NotFound(BaseResponse.CreateFailure(message));

        if (message.Contains("already exists", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("already have", StringComparison.OrdinalIgnoreCase))
            return Conflict(BaseResponse.CreateFailure(message));

        if (message.Contains("invalid", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("incorrect", StringComparison.OrdinalIgnoreCase))
            return BadRequest(BaseResponse.CreateFailure(message));

        return BadRequest(BaseResponse.CreateFailure(message));
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return Ok(BaseResponse.CreateSuccess());

        var message = result.Errors.FirstOrDefault()?.Message ?? "An error occurred.";
        return BadRequest(BaseResponse.CreateFailure(message));
    }
}
