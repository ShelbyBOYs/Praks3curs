using AvtoCars.Application.Event;
using AvtoCars.Application.Handlers;
using AvtoCars.Application.Interfaces;
using AvtoCars.Application.Services;
using AvtoCars.domain;
using AvtoCars.Infrastructure.Persistence;
using AvtoCars.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

namespace AvtoCars.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<ICarRepository, CarRepository>();

            builder.Services.AddScoped<IAddCarService, AddCarServices>();
            builder.Services.AddScoped<ISellCarService, SellCarServices>();
            builder.Services.AddScoped(typeof(IEventPublisher<>), typeof(EventPublisher<>));

            builder.Services.AddScoped<IEventHandler<CarSoldEvent>,SendSMS>();
            builder.Services.AddScoped<IEventHandler<CarSoldEvent>,StatsHandler>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IGetCarService, GetCarService>();

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<AddCarRequestValidator>();

            builder.Services.AddMemoryCache();




            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            var app = builder.Build();

          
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
