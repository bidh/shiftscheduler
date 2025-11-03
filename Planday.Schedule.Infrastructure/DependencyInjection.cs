using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Planday.Schedule.Commands;
using Planday.Schedule.Infrastructure.Commands;
using Planday.Schedule.Infrastructure.Configurations;
using Planday.Schedule.Infrastructure.EmployeeIntegration;
using Planday.Schedule.Infrastructure.Providers;
using Planday.Schedule.Infrastructure.Providers.Interfaces;
using Planday.Schedule.Infrastructure.Queries;
using Planday.Schedule.Queries;

namespace Planday.Schedule.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConnectionStringProvider>(new ConnectionStringProvider(configuration.GetConnectionString("Database")));
        services.AddScoped<IGetAllShiftsQuery, GetAllShiftsQuery>();
        services.AddScoped<IGetShiftQueryById, GetShiftByIdQuery>();
        services.Decorate<IGetShiftQueryById, CachedGetShiftByIdQuery>();

        services.AddScoped<IOpenShiftCommand, OpenShiftCommand>();
        services.AddScoped<IAssignShiftCommand, AssignShiftCommand>();

        services.Configure<EmployeeApiOptions>(
                configuration.GetSection(EmployeeApiOptions.SectionName));

        services.AddHttpClient<IEmployeeApiClient, EmployeeApiClient>((sp, httpClient) =>
        {
            var options = sp.GetRequiredService<IOptions<EmployeeApiOptions>>().Value;
            httpClient.BaseAddress = new Uri(options.BaseUrl);
            httpClient.DefaultRequestHeaders.Add("Authorization", options.ApiKey);
            httpClient.Timeout = TimeSpan.FromSeconds(10);
        });

        services.Decorate<IEmployeeApiClient, CachedEmployeeApiClient>();

        services.AddDistributedMemoryCache();
        return services;
    }
}
