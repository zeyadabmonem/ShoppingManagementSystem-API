using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShoppingSystem.DAL.Data;
using ShoppingSystem.DAL.Repositories.Implementations;
using ShoppingSystem.DAL.Repositories.Interfaces;
using ShoppingSystem.DAL.UnitOfWork.Implementations;
using ShoppingSystem.DAL.UnitOfWork.Interfaces;

namespace ShoppingSystem.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDALLServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork.Implementations.UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
