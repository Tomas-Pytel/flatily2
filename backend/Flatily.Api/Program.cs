using Flatily.Api.Common.Authorization;
using Flatily.Api.Common.Extensions;
using Flatily.Api.Common.Middleware;
using Flatily.Api.Common.Responses;
using Flatily.Api.Infrastructure.Authentication;
using Flatily.Api.Infrastructure.Persistence;
using Flatily.Api.Infrastructure.Persistence.Interceptors;
using Flatily.Api.Modules.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<TimestampsInterceptor>();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) => options
    .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured."))
    .UseSnakeCaseNamingConvention()
    .AddInterceptors(serviceProvider.GetRequiredService<TimestampsInterceptor>()));

// Registers the service that writes errors as ProblemDetails (JSON).
// 500 from UseExceptionHandler gets a Slovak title. Other statuses set their title where they are created.
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
{
    if (context.ProblemDetails.Status == StatusCodes.Status500InternalServerError)
    {
        context.ProblemDetails.Title = ProblemTitles.InternalServerError;
    }
});
builder.Services.AddAppForwardedHeaders();
builder.Services.AddAppCors();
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

// Reads X-Forwarded-For and X-Forwarded-Proto from the hosting proxy.
// Must run before HTTPS redirection and the rate limiter, so they see the real scheme and client IP.
app.UseForwardedHeaders();

// Adds a ProblemDetails body with a Slovak title to error responses that have no body
// (e.g. 401 without a token, 403 from a policy, 404 for an unknown URL).
app.UseStatusCodePages(async statusCodeContext =>
{
    HttpContext httpContext = statusCodeContext.HttpContext;
    IProblemDetailsService problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();

    await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
    {
        HttpContext = httpContext,
        ProblemDetails = new ProblemDetails
        {
            Status = httpContext.Response.StatusCode,
            Title = ProblemTitles.For(httpContext.Response.StatusCode),
        },
    });
});

// API documentation only in development: /openapi/v1.json and the Scalar UI on /scalar.
// AllowAnonymous, because the fallback policy would require a token
// and the web generates its types from the document without one.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

// Lets the web call the API from the browser. Before the HTTPS redirect, because a preflight must not be
// redirected, and before the rate limiter and authentication, so their errors have the CORS headers too.
app.UseCors();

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
