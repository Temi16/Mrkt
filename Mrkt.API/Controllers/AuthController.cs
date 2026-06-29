using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mrkt.Application.Actions.Auth;
using Mrkt.Contracts.Models.Auth;
using Mrkt.Domain.Enums;

namespace Mrkt.API.Controllers;

public class AuthController(IMediator mediator) : BaseController(mediator)
{
    /// <summary>Register a new user account (Buyer or Agent).</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterCommand(request.FirstName, request.LastName, request.Email, request.Phone, request.Password, request.Role);
        var result = await Mediator.Send(command, HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Authenticate and receive a JWT access token.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await Mediator.Send(new LoginCommand(request.Email, request.Password), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Exchange a refresh token for a new access token.</summary>
    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await Mediator.Send(new RefreshTokenCommand(request.RefreshToken), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Request a password reset email.</summary>
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await Mediator.Send(new ForgotPasswordCommand(request.Email), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Set a new password using a reset token.</summary>
    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await Mediator.Send(new ResetPasswordCommand(request.Email, request.Token, request.NewPassword), HttpContext.RequestAborted);
        return HandleResult(result);
    }

    /// <summary>Get the currently authenticated user's profile.</summary>
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new { UserId = CurrentUserId, Role = CurrentUserRole });
    }
}
