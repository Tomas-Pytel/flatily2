using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Extensions;
using Flatily.Api.Common.Middleware;
using Flatily.Api.Infrastructure.Authentication;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Infrastructure.Persistence.Interceptors;
using Flatily.Api.Modules.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TimestampsInterceptor>();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) => options
    .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured."))
    .UseSnakeCaseNamingConvention()
    .AddInterceptors(serviceProvider.GetRequiredService<TimestampsInterceptor>()));

// Registers the service that writes errors as ProblemDetails (JSON).
builder.Services.AddProblemDetails();
builder.Services.AddSupabaseAuthentication();
builder.Services.AddCurrentMembership();
builder.Services.AddAppAuthorization();
builder.Services.AddGlobalRateLimiter();
builder.Services.AddAppHealthChecks();

builder.Services.AddIdentityModule();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Must be first: it catches exceptions from every middleware below it
// and returns 500 as ProblemDetails.
app.UseExceptionHandler();

// Adds a ProblemDetails body to error responses that have no body (e.g. 404).
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Reads the Bearer token and sets the user. Must run before the rate limiter,
// so the limiter can count requests per user.
app.UseAuthentication();

app.UseRateLimiter();

// Current organization and role from memberships. After the rate limiter,
// so rejected requests do not hit the database.
app.UseCurrentMembership();

app.UseAuthorization();

app.MapAppHealthChecks();

app.MapControllers();

app.Run();
