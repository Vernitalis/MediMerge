namespace MediMerge.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MediMerge.Application.Interfaces;
using MediMerge.Infrastructure.Adapters;
using MediMerge.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string inMemoryDatabaseName = "MediMergeDb")
    {
        services.AddDbContext<MediMergeDbContext>(options => options.UseInMemoryDatabase(inMemoryDatabaseName));

        services.AddSingleton<ILabResultAdapter, LabAJsonAdapter>();
        services.AddSingleton<ILabResultAdapter, LabBTextAdapter>();
        services.AddSingleton<ILabAdapterFactory, LabAdapterFactory>();
        services.AddScoped<IMedicalResultRepository, MedicalResultRepository>();

        return services;
    }
}
