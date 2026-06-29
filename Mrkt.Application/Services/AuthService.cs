using FluentResults;
using Microsoft.EntityFrameworkCore;
using Mrkt.Application.Abstractions;
using Mrkt.Application.Mapping;
using Mrkt.Contracts.Models.Auth;
using Mrkt.Domain.Entities;
using Mrkt.Infrastructure.Data;
using Mrkt.Infrastructure.Services;
using RefreshTokenEntity = Mrkt.Domain.Entities.RefreshToken;

namespace Mrkt.Application.Services;

public class AuthService(AppDbContext db, IHashService hashService, ITokenService tokenService) : IAuthService
{
    public async Task<Result<AuthResponse>> Register(RegisterRequest request, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(u => u.Email == request.Email.ToLower(), ct))
            return Result.Fail<AuthResponse>("An account with this email already exists.");

        var user = User.Create(request.FirstName, request.LastName, request.Email, request.Phone,
            hashService.Hash(request.Password), request.Role);

        var refreshToken = RefreshTokenEntity.Create(user.Id, tokenService.GenerateRefreshToken());

        db.Users.Add(user);
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);

        return BuildAuthResponse(user, tokenService.GenerateAccessToken(user), refreshToken.Token);
    }

    public async Task<Result<AuthResponse>> Login(LoginRequest request, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower(), ct);

        if (user is null || !hashService.Verify(request.Password, user.PasswordHash))
            return Result.Fail<AuthResponse>("Invalid email or password.");

        if (!user.IsActive)
            return Result.Fail<AuthResponse>("Your account has been deactivated. Please contact support.");

        var refreshToken = RefreshTokenEntity.Create(user.Id, tokenService.GenerateRefreshToken());
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);

        return BuildAuthResponse(user, tokenService.GenerateAccessToken(user), refreshToken.Token);
    }

    public async Task<Result<AuthResponse>> RefreshToken(string refreshToken, CancellationToken ct = default)
    {
        var token = await db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == refreshToken && !r.IsRevoked, ct);

        if (token is null || token.IsExpired)
            return Result.Fail<AuthResponse>("Invalid or expired refresh token.");

        token.Revoke();

        var newToken = RefreshTokenEntity.Create(token.UserId, tokenService.GenerateRefreshToken());
        db.RefreshTokens.Add(newToken);
        await db.SaveChangesAsync(ct);

        return BuildAuthResponse(token.User, tokenService.GenerateAccessToken(token.User), newToken.Token);
    }

    public async Task<Result> ForgotPassword(string email, CancellationToken ct = default)
    {
        _ = await db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower(), ct);
        return Result.Ok();
    }

    public async Task<Result> ResetPassword(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower(), ct);
        if (user is null)
            return Result.Fail("User not found.");

        if (string.IsNullOrWhiteSpace(request.Token))
            return Result.Fail("Invalid reset token.");

        user.PasswordHash = hashService.Hash(request.NewPassword);
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    private static Result<AuthResponse> BuildAuthResponse(User user, string accessToken, string refreshToken) =>
        Result.Ok(new AuthResponse(accessToken, refreshToken, DateTime.UtcNow.AddMinutes(60), user.ToUserInfo()));
}
