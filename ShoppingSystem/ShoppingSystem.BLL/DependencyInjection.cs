using Microsoft.Extensions.DependencyInjection;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.BLL.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingSystem.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();

            return services;
        }
    }
}
