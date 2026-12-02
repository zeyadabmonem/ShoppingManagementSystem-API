using Microsoft.Extensions.DependencyInjection;
using ShoppingSystem.DAL.Repositories.Implementations;
using ShoppingSystem.DAL.Repositories.Interfaces;

namespace ShoppingSystem.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
