using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Auth;

namespace Mrkt.Application.Actions.Auth;

public record RefreshTokenCommand(string RefreshToken) : IRequest<Result<AuthResponse>>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class RefreshTokenCommandHandler(IAuthService authService) : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        => await authService.RefreshToken(request.RefreshToken, cancellationToken);
}
