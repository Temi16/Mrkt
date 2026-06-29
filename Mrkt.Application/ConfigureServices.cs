using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Mrkt.Application.Abstractions;
using Mrkt.Application.Services;

namespace Mrkt.Application;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(ConfigureServices).Assembly;
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IKycService, KycService>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
