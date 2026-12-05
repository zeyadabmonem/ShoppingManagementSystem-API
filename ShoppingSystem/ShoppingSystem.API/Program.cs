using Microsoft.EntityFrameworkCore;
using ShoppingSystem.DAL.Data;
using ShoppingSystem.BLL.Services;
using ShoppingSystem.BLL.Interfaces;
using ShoppingSystem.BLL;
using ShoppingSystem.API.Middleware;
using ShoppingSystem.DAL;
namespace ShoppingSystem.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // OpenAPI-Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Controllers
            builder.Services.AddControllers();   
            
            // Add DbContext
            builder.Services.AddDbContext<AppDbContext>
                (options => options.UseSqlServer
                (builder.Configuration.GetConnectionString
                ("DefaultConnection")));
           
            // Services
            builder.Services.AddBLLServices();
            builder.Services.AddDALLServices(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // SwaggerUI
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();
            
            app.MapControllers();

            app.Run();
        }
    }
}
