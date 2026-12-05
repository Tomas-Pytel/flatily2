using System.Net;
using System.Net.Http.Json;
using Flatily.Api.Common.Responses;
using Flatily.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Flatily.IntegrationTests.Responses
{
    // Errors from Ardalis Result must be ProblemDetails with a Slovak title (chapter 7.4).
    public class ResultMappingTests : IClassFixture<FlatilyApiFactory>
    {
        private readonly FlatilyApiFactory _factory;

        public ResultMappingTests(FlatilyApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task NotFound_ReturnsProblemDetailsWithSlovakTitleAndMessageInDetail()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            HttpResponseMessage response = await _factory.CreateClient()
                .GetAsync(TestEndpointsController.NotFoundPath, cancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(cancellationToken);
            Assert.NotNull(problem);
            Assert.Equal(404, problem.Status);
            Assert.Equal(ProblemTitles.NotFound, problem.Title);
            Assert.Equal(TestEndpointsController.NotFoundMessage, problem.Detail);
        }

        [Fact]
        public async Task Invalid_ReturnsValidationProblemWithErrorsPerField()
        {
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            HttpResponseMessage response = await _factory.CreateClient()
                .GetAsync(TestEndpointsController.InvalidPath, cancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

            ValidationProblemDetails? problem =
                await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(cancellationToken);
            Assert.NotNull(problem);
            Assert.Equal(ProblemTitles.BadRequest, problem.Title);
            Assert.Equal(new[] { "Názov je povinný." }, problem.Errors["name"]);
        }
    }
}
