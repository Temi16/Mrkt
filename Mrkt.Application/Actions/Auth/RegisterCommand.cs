using FluentResults;
using FluentValidation;
using MediatR;
using Mrkt.Application.Abstractions;
using Mrkt.Contracts.Models.Auth;
using Mrkt.Domain.Enums;

namespace Mrkt.Application.Actions.Auth;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Password,
    UserRole Role
) : IRequest<Result<AuthResponse>>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).WithMessage("Password must be at least 8 characters.");
        RuleFor(x => x.Role).IsInEnum().Must(r => r != UserRole.Admin).WithMessage("Cannot self-register as Admin.");
    }
}

public class RegisterCommandHandler(IAuthService authService) : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        => await authService.Register(
            new RegisterRequest(request.FirstName, request.LastName, request.Email, request.Phone, request.Password, request.Role),
            cancellationToken);
}
