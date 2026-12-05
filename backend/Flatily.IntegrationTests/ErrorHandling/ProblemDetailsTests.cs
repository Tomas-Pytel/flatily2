using System.Net;
using System.Net.Http.Json;
using Flatily.Api.Common.Responses;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Flatily.IntegrationTests.ErrorHandling
{
    // Errors without a body from the pipeline must still be ProblemDetails with a Slovak title (chapter 7.4).
    public class ProblemDetailsTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public ProblemDetailsTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        // An unknown URL must return 404 as ProblemDetails, not an empty body.
        [Fact]
        public async Task UnknownPath_ReturnsNotFoundAsProblemDetails()
        {
            HttpClient client = _factory.CreateClientFor(Guid.NewGuid());

            HttpResponseMessage response = await client.GetAsync("/api/v1/does-not-exist", TestContext.Current.CancellationToken);

            await AssertProblemAsync(response, HttpStatusCode.NotFound, ProblemTitles.NotFound);
        }

        // Without a token every URL returns 401 (fallback policy), so anonymous callers
        // cannot even find out which URLs exist.
        [Fact]
        public async Task NoToken_ReturnsUnauthorizedAsProblemDetails()
        {
            HttpClient client = _factory.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/api/v1/does-not-exist", TestContext.Current.CancellationToken);

            await AssertProblemAsync(response, HttpStatusCode.Unauthorized, ProblemTitles.Unauthorized);
        }

        // Signed in, but no role for the policy.
        [Fact]
        public async Task PolicyFails_ReturnsForbiddenAsProblemDetails()
        {
            HttpClient client = _factory.CreateClientFor(Guid.NewGuid());

            HttpResponseMessage response = await client.GetAsync(TestEndpointsController.AdminOnlyPath, TestContext.Current.CancellationToken);

            await AssertProblemAsync(response, HttpStatusCode.Forbidden, ProblemTitles.Forbidden);
        }

        // The exception message must not leak to the client.
        [Fact]
        public async Task UnhandledException_ReturnsInternalServerErrorAsProblemDetails()
        {
            HttpClient client = _factory.CreateClient();

            HttpResponseMessage response = await client.GetAsync(TestEndpointsController.ThrowsPath, TestContext.Current.CancellationToken);

            ProblemDetails problem = await AssertProblemAsync(
                response,
                HttpStatusCode.InternalServerError,
                ProblemTitles.InternalServerError);
            Assert.DoesNotContain("Test exception.", problem.Detail ?? string.Empty);
        }

        private static async Task<ProblemDetails> AssertProblemAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatus,
            string expectedTitle)
        {
            Assert.Equal(expectedStatus, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);
            Assert.NotNull(problem);
            Assert.Equal((int)expectedStatus, problem.Status);
            Assert.Equal(expectedTitle, problem.Title);

            return problem;
        }
    }
}
