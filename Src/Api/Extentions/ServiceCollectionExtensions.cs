using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Api.Middlewares;
using SharedKernel.Api.Services;
using SharedKernel.App.Abstractions.Services;
using SharedKernel.App.Abstractions.Services.AuditLog;
using SharedKernel.App.Abstractions.Services.Auth;
using SharedKernel.App.Abstractions.Services.Events;
using SharedKernel.App.Events.Publishers;
using SharedKernel.App.Services.AuditLog;
using SharedKernel.App.Services.Auth;
using SharedKernel.App.Services.Senders;

namespace SharedKernel.Api.Extentions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedKernel(this IServiceCollection services)
    {
        services.AddMemoryCache();

        #region Middlewares

        services.AddTransient<ErrorHandlingMiddleware>();

        #endregion

        #region DI

        services.AddScoped<IToken, TokenService>();
        services.AddScoped<IEmailing, EmailingService>();
        services.AddScoped<ICrudPublisher, CrudPublisher>();
        services.AddScoped<IAuditLog, AuditLogService>();
        services.AddScoped<IUserSessionService, UserSessionService>();
        services.AddScoped<IRefreshToken, RefreshTokenService>();

        #endregion

        return services;
    }
}