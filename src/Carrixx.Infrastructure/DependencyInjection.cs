using Carrixx.Application.Common.Interfaces;
using Carrixx.Application.Common.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Carrixx.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }

}