using ECommerceAPI.Features.Customer.CreateCustomer;
using ECommerceAPI.Features.Order.CreateOrder;
using ECommerceAPI.Features.Order.UpdateOrderStatus;
using ECommerceAPI.Infrastructure.Persistence;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Infrastructure.Repositories;
using ECommerceAPI.Shared;
using ECommerceAPI.Shared.CustomMiddlewares;
using ECommerceAPI.Shared.Interfaces;
using ECommerceAPI.Shared.Interfaces.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ECommerceDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            }
            );
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddMediatR(typeof(Program).Assembly);
            builder.Services.AddScoped(typeof(GenericRepository<>));
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<ICustomerRepository , CustomerRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IProductRepository , ProductRepository>();
            builder.Services.AddValidatorsFromAssembly(typeof(CreateCustomerValidator).Assembly);
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            #region DataSeed
            using var scoope = app.Services.CreateScope();
            var ObjectFromDataSeeding = scoope.ServiceProvider.GetRequiredService<IDataSeeding>();
            ObjectFromDataSeeding.DataSeedAsync(); 
            #endregion

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
