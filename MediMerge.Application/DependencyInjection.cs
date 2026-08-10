namespace MediMerge.Application;

using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MediMerge.Application.Interfaces;
using MediMerge.Application.ProcessingPipeline;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Interfaces;
using MediMerge.Domain.RulesEngine;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddSingleton(_ => MedicalValidationRules.Default);
        services.AddSingleton(_ => MedicalSeverityRules.Default);

        services.AddScoped(serviceProvider =>
            ResultProcessor.CreateDefault(
                serviceProvider.GetRequiredService<ILabAdapterFactory>(),
                serviceProvider.GetRequiredService<IMedicalResultRepository>(),
                serviceProvider.GetRequiredService<IMedicalRule<MedicalResult>>(),
                serviceProvider.GetRequiredService<IMedicalSeverityRule<MedicalResult>>()));

        return services;
    }
}
