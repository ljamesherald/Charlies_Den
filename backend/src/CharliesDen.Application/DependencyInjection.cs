using CharliesDen.Application.Catalog;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CharliesDen.Application;

public static class DependencyInjection
{
    /// <summary>Registers the Application layer's services. Called from Program.cs.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Finds every AbstractValidator<T> in this assembly and registers it as IValidator<T>.
        services.AddValidatorsFromAssemblyContaining<CreatePlantRequestValidator>();

        // Scoped = one instance per HTTP request, matching the DbContext's lifetime.
        services.AddScoped<ICatalogService, CatalogService>();

        return services;
    }
}
