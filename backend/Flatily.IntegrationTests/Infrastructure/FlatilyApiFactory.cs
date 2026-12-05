using System.Net.Http.Headers;
using System.Reflection;
using Flatily.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Testcontainers.PostgreSql;

namespace Flatily.IntegrationTests.Infrastructure
{
    public class FlatilyApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

        public async ValueTask InitializeAsync()
        {
            await _postgres.StartAsync();

            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.MigrateAsync();
        }

        public HttpClient CreateClientFor(Guid userId, string? email = null)
        {
            var client = CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", TestTokens.Create(userId, email: email));
            return client;
        }

        public async Task SeedAsync(params object[] entities)
        {
            using var scope = Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.AddRange(entities);
            await dbContext.SaveChangesAsync();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                $"{_postgres.GetConnectionString()};Timezone=Europe/Bratislava");
            builder.UseSetting("Supabase:Url", TestTokens.SupabaseUrl);

            builder.ConfigureTestServices(services =>
            {
                // Adds TestEndpointsController. The API itself does not know the test assembly.
                services.AddControllers().ConfigureApplicationPartManager(manager =>
                {
                    Assembly testAssembly = typeof(TestEndpointsController).Assembly;

                    if (!manager.ApplicationParts.OfType<AssemblyPart>().Any(p => p.Assembly == testAssembly))
                    {
                        manager.ApplicationParts.Add(new AssemblyPart(testAssembly));
                    }
                });

                // A fixed configuration means the API never downloads metadata or JWKS.
                // All other checks (issuer, audience, lifetime, ES256) stay as in production.
                services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    var configuration = new OpenIdConnectConfiguration { Issuer = TestTokens.Issuer };
                    configuration.SigningKeys.Add(TestTokens.SigningKey);
                    options.Configuration = configuration;
                });
            });
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            await _postgres.DisposeAsync();
            GC.SuppressFinalize(this);
        }
    }
}
