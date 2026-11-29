using FluentValidation;
using IIS_API.Caching;
using IIS_API.DataAccess;
using IIS_API.DTOs.Predavac;
using IIS_API.HostedServices;
using IIS_API.Services;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// configure serilog - podesavanja se citaju iz appsettings (sekcija "Serilog")
builder.Services.AddSerilog((services, lc) =>
    lc.ReadFrom.Configuration(builder.Configuration)
);

// konfiguracija ef core
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidatorsFromAssemblyContaining<CreatePredavacValidator>();

builder.Services.Configure<KursAPISettings>(
    builder.Configuration.GetSection(KursAPISettings.SectionName)
);
builder.Services.AddHttpClient<IKursAPIClient, KursAPIClient>();

//nasi servisi
builder.Services.AddTransient<IDanService, DanService>();
builder.Services.AddTransient<IKonferencijaService, KonferencijaService>();
builder.Services.AddTransient<IPredavacService, PredavacService>();
builder.Services.AddTransient<IPredavanjeService, PredavanjeService>();
builder.Services.AddTransient<IPrijavaService, PrijavaService>();
builder.Services.AddTransient<IDrzavaService, DrzavaService>();
builder.Services.AddTransient<IValutaService, ValutaService>();

//background services
builder.Services.AddHostedService<PrijavaQueueConsumer>();

//add redis caching
builder.Services.AddSingleton<IConnectionMultiplexer>(
    ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!)
);
builder.Services.AddTransient<ICacheService, RedisCacheService>();

//add cors - dozvoljava frontend aplikaciji (iis-front, http://localhost:3000) da poziva ovaj API iz browser-a
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// UseCors je prvi da bi i odgovori sa greskom (iz UseExceptionHandler) imali CORS zaglavlja
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // JSON opis API-ja na /openapi/v1.json
    app.MapScalarApiReference();    // Scalar UI na /scalar
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature =
            context.Features.Get<IExceptionHandlerPathFeature>();

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";

        if (exceptionHandlerPathFeature?.Error is Exception ex)
        {
            await context.Response.WriteAsJsonAsync(new
            {
                message = ex.Message
            });
        }
    });
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
