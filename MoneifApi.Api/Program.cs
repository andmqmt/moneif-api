using Microsoft.EntityFrameworkCore;
using MoneifApi.Application.Interfaces;
using MoneifApi.Application.Services;
using MoneifApi.Infrastructure.Data;
using MoneifApi.Infrastructure.Repositories;
using MoneifApi.Api.Middleware;
using Microsoft.OpenApi.Models;
using MoneifApi.Infrastructure.Services;
using StackExchange.Redis;
using AspNetCoreRateLimit;
using Serilog;
using FluentValidation;
using MoneifApi.Application.Validators;
using MoneifApi.Api.Hubs;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/moneif-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add Serilog
builder.Host.UseSerilog();

// Configuração do banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=localhost;Database=moneif_db;Username=moneif;Password=Moneif#2025";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Redis Cache
try
{
    var redisConnection = builder.Configuration.GetConnectionString("Redis");
    if (!string.IsNullOrEmpty(redisConnection))
    {
        builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
            ConnectionMultiplexer.Connect(redisConnection));
        builder.Services.AddScoped<ICacheService, RedisCacheService>();
    }
    else
    {
        // Fallback to in-memory cache if Redis is not configured
        builder.Services.AddMemoryCache();
        builder.Services.AddScoped<ICacheService, RedisCacheService>();
    }
}
catch
{
    // Graceful fallback if Redis connection fails
    builder.Services.AddMemoryCache();
    builder.Services.AddScoped<ICacheService, RedisCacheService>();
}

// RabbitMQ
builder.Services.AddSingleton<IRabbitMQService, RabbitMQService>();

// Rate Limiting
builder.Services.AddOptions();
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddInMemoryRateLimiting();

// Registro dos serviços
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ISettingsRepository, SettingsRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();

// Validators will be added when implemented
// builder.Services.AddValidatorsFromAssemblyContaining<CreateTransactionDtoValidator>();

// SignalR for real-time notifications
builder.Services.AddSignalR();

// Configuração dos controllers
builder.Services.AddControllers();

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Moneif API",
        Version = "v1",
        Description = "API para gestão financeira com autenticação por código de convite"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Código de convite no formato: Bearer {código}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configuração do CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configuração do pipeline de requisições
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Rate limiting
app.UseIpRateLimiting();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Moneif API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

// Serilog request logging
app.UseSerilogRequestLogging();

app.UseMiddleware<InviteCodeAuthenticationMiddleware>();

app.MapControllers();

// SignalR Hub
app.MapHub<NotificationHub>("/notificationHub");

// Database creation disabled temporarily due to EF version conflicts
// You can create the database manually with PostgreSQL
Log.Information("Database auto-creation disabled. Please create 'moneif_db' database manually.");

Log.Information("Moneif API iniciada com sucesso!");

app.Run();
