using IIS_API.Caching;
using IIS_API.HostedServices;
using IIS_Backend.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StackExchange.Redis;



namespace IIS_Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //connect to database
            builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            //background services
            builder.Services.AddScoped<PretplatnaKartaService>();

            // Background services
            builder.Services.AddHostedService<RezervacijaQueueConsumer>();
            builder.Services.AddHostedService<PretplatnaKartaQueueConsumer>();


            //add redis caching
            builder.Services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!)
            );
            builder.Services.AddTransient<ICacheService, RedisCacheService>();
            builder.Services.AddHttpClient<IExchangeRateService, ExchangeRateService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            app.UseCors("AllowFrontend");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.UseSwagger();

                // Scalar API Reference
                app.MapScalarApiReference();

                // OpenAPI dokument
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
