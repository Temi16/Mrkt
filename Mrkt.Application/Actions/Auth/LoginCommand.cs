using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Auth;

namespace Mrkt.Application.Actions.Auth;

public record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler(IAuthService authService) : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        => await authService.Login(new LoginRequest(request.Email, request.Password), cancellationToken);
}
