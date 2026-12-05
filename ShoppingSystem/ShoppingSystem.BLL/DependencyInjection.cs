using Microsoft.Extensions.DependencyInjection;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.BLL.Mapping;
using ShoppingSystem.BLL.Services;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace ShoppingSystem.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddAutoMapper(typeof(ProductProfile).Assembly);
            services.AddValidatorsFromAssembly(typeof(ProductProfile).Assembly);

            return services;
        }
    }
}
