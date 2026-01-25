using IdentityPlatform.Application.Auth;
using IdentityPlatform.Application.Security;
using IdentityPlatform.Application.Tenants;
using IdentityPlatform.Application.Users;
using IdentityPlatform.Domain.Auth;
using IdentityPlatform.Domain.Tenants;
using IdentityPlatform.Infrastructure.Persistence;
using IdentityPlatform.Infrastructure.Security;
using IdentityPlatform.Infrastructure.Tenants;
using IdentityPlatform.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =======================
// CONFIGURAÇÕES
// =======================
var jwtConfig = builder.Configuration.GetSection("Jwt");

// =======================
// DATABASE
// =======================
builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer")));

// =======================
// REPOSITORIES
// =======================
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

// =======================
// SECURITY SERVICES
// =======================
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IRefreshTokenCache, RefreshTokenCache>();

// =======================
// HANDLERS
// =======================
builder.Services.AddScoped<RegisterUserHandler>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<RefreshTokenHandler>();

// =======================
// SWAGGER / OPENAPI
// =======================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =======================
// AUTHENTICATION (JWT)
// =======================
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtConfig["Issuer"],
            ValidAudience = jwtConfig["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtConfig["SecretKey"]!))
        };
    });

// =======================
// AUTHORIZATION
// =======================
builder.Services.AddAuthorization();

// =======================
// REDIS
// =======================
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    options.InstanceName = "identity-platform:";
});

var app = builder.Build();

// =======================
// MIDDLEWARE PIPELINE
// =======================
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

// =======================
// TENANTS
// =======================
app.MapPost("/tenants", async (
    string name,
    ITenantRepository repo) =>
{
    var tenant = new Tenant(name);
    await repo.AddAsync(tenant);

    return Results.Created($"/tenants/{tenant.Id}", tenant);
});

app.MapGet("/tenants", async (
    ITenantRepository repo) =>
{
    var tenants = await repo.GetAllAsync();
    return Results.Ok(tenants);
});

// =======================
// USERS
// =======================
app.MapPost("/users", async (
    RegisterUserCommand command,
    RegisterUserHandler handler) =>
{
    var userId = await handler.HandleAsync(command);
    return Results.Created($"/users/{userId}", new { userId });
});

// =======================
// AUTH
// =======================
app.MapPost("/auth/login", async (
    LoginCommand command,
    LoginHandler handler) =>
{
    var result = await handler.HandleAsync(command);
    return Results.Ok(result);
});

app.MapPost("/auth/refresh", async (
    RefreshTokenCommand command,
    RefreshTokenHandler handler) =>
{
    var result = await handler.HandleAsync(command);
    return Results.Ok(result);
});

// =======================
// SECURED TEST ENDPOINT
// =======================
app.MapGet("/secure", () =>
{
    return Results.Ok("Você está autenticado");
})
.RequireAuthorization();

app.Run();
