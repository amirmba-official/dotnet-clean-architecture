using System;
using Origin.Application.Interfaces;
using Origin.Infrastructure;
using Origin.Presentation.Services;

namespace Origin.Presentation.IoC;

public static class DependencyInjectionInitializer
{
    public static void Register(IServiceCollection services)
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        DependencyContainer.RegisterServices(services);

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // inject other services
        services.AddScoped<IJwtService, JwtService>();
    }
}
