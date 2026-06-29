using FluentResults;
using Mrkt.Contracts.Models.Auth;

namespace Mrkt.Application.Abstractions;

public interface IAuthService
{
    Task<Result<AuthResponse>> Register(RegisterRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> Login(LoginRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> RefreshToken(string refreshToken, CancellationToken ct = default);
    Task<Result> ForgotPassword(string email, CancellationToken ct = default);
    Task<Result> ResetPassword(ResetPasswordRequest request, CancellationToken ct = default);
}
