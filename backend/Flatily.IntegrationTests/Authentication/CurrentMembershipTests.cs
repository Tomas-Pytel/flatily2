using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Flatily.Api.Common.Responses;
using Flatily.Api.Modules.Identity.Models;
using Flatily.Api.Modules.Organizations.Models;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Flatily.IntegrationTests.Authentication
{
    // There is no endpoint yet, so the tests call an unknown URL:
    // 404 = the request went through, 403 = the middleware stopped it, 401 = token rejected.
    public class CurrentMembershipTests : IClassFixture<FlatilyApiFactory>
    {
        private const string AnyPath = "/api/v1/does-not-exist";

        private readonly FlatilyApiFactory _factory;

        public CurrentMembershipTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task DeactivatedMembership_ReturnsForbiddenAsProblemDetails()
        {
            Guid userId = await SeedUserAsync(MembershipStatus.Deactivated);

            HttpResponseMessage response = await _factory.CreateClientFor(userId)
                .GetAsync(AnyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            // Same title as every 403, the reason is in detail.
            ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            Assert.NotNull(problem);
            Assert.Equal(ProblemTitles.Forbidden, problem.Title);
            Assert.Equal("Váš prístup bol deaktivovaný.", problem.Detail);
        }

        [Fact]
        public async Task ActiveMembership_PassesThrough()
        {
            var userId = await SeedUserAsync(MembershipStatus.Active);

            var response = await _factory.CreateClientFor(userId)
                .GetAsync(AnyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // Deactivated in one organization, active in another: the active one is used.
        [Fact]
        public async Task DeactivatedAndActiveMembership_PassesThrough()
        {
            var userId = await SeedUserAsync(MembershipStatus.Deactivated, MembershipStatus.Active);

            var response = await _factory.CreateClientFor(userId)
                .GetAsync(AnyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // Signed in, but not a member anywhere yet (e.g. just signed up).
        [Fact]
        public async Task NoMembership_PassesThrough()
        {
            var userId = await SeedUserAsync();

            var response = await _factory.CreateClientFor(userId)
                .GetAsync(AnyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // A deactivated user gets 403 only with a valid token.
        // 401 here means the API rejected the token and treated the request as anonymous.
        [Theory]
        [InlineData("wrong-issuer")]
        [InlineData("wrong-audience")]
        [InlineData("expired")]
        [InlineData("wrong-key")]
        public async Task InvalidToken_ReturnsUnauthorized(string invalidPart)
        {
            var userId = await SeedUserAsync(MembershipStatus.Deactivated);

            var token = invalidPart switch
            {
                "wrong-issuer" => TestTokens.Create(userId, issuer: "https://other.supabase.co/auth/v1"),
                "wrong-audience" => TestTokens.Create(userId, audience: "anon"),
                "expired" => TestTokens.Create(userId, expires: DateTime.UtcNow.AddMinutes(-5)),
                "wrong-key" => TestTokens.Create(
                    userId,
                    signingKey: new ECDsaSecurityKey(ECDsa.Create(ECCurve.NamedCurves.nistP256)) { KeyId = "test-key" }),
                _ => throw new ArgumentOutOfRangeException(nameof(invalidPart)),
            };

            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync(AnyPath, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        private async Task<Guid> SeedUserAsync(params string[] membershipStatuses)
        {
            var user = new User(Guid.NewGuid(), $"{Guid.NewGuid()}@test.sk");
            var entities = new List<object> { user };

            foreach (var status in membershipStatuses)
            {
                var organization = new Organization { Name = "Test" };
                entities.Add(organization);
                entities.Add(new Membership
                {
                    OrganizationId = organization.Id,
                    UserId = user.Id,
                    Role = MembershipRole.Manager,
                    Status = status,
                    DeactivatedAt = status == MembershipStatus.Deactivated ? DateTimeOffset.UtcNow : null,
                });
            }

            await _factory.SeedAsync(entities.ToArray());

            return user.Id;
        }
    }
}
