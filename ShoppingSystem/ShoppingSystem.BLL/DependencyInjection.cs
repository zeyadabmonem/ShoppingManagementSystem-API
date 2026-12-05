using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.BLL.Mapping;
using ShoppingSystem.BLL.Services;
using ShoppingSystem.BLL.Validators.Products;
using ShoppingSystem.DAL.UnitOfWork.Implementations;
using ShoppingSystem.DAL.UnitOfWork.Interfaces;

namespace ShoppingSystem.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();

            services.AddAutoMapper(cfg => { }, typeof(ProductProfile).Assembly);

            services.AddValidatorsFromAssembly(typeof(CreateProductValidator).Assembly);

            return services;
        }
    }
}
