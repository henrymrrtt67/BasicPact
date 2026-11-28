using System.Net;
using PactNet;
using PactNet.Matchers;
using PactTests.Shared;
using Xunit;

namespace Consumer.PactTests;

/// <summary>
/// Consumer-side contract tests. Each test describes an interaction the consumer relies on,
/// exercises the real <see cref="BasicApiClient"/> against PactNet's mock provider, and
/// records the interaction in <c>pacts/Consumer-BasicApi.json</c>.
/// </summary>
public sealed class BasicApiConsumerTests
{
    private readonly IPactBuilderV4 _pact;

    public BasicApiConsumerTests(ITestOutputHelper output)
    {
        var config = new PactConfig
        {
            PactDir = PactPaths.PactDirectory,
            Outputters = [new XunitOutput(output)],
            LogLevel = PactLogLevel.Information,
        };

        _pact = Pact.V4(PactPaths.ConsumerName, PactPaths.ProviderName, config).WithHttpInteractions();
    }

    [Fact]
    public async Task GetBasicObject_WhenObjectExists_ReturnsObject()
    {
        _pact.UponReceiving("a request for an existing object")
                .Given(ProviderStates.ObjectExists)
                .WithRequest(HttpMethod.Get, "/basic/tester")
                .WithHeader("Accept", "application/json")
             .WillRespond()
                .WithStatus(HttpStatusCode.OK)
                .WithJsonBody(new
                {
                    id = Match.Type("tester"),
                    number = Match.Integer(21),
                });

        await _pact.VerifyAsync(async context =>
        {
            var client = CreateClient(context);

            var result = await client.GetBasicObjectAsync("tester", TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Equal("tester", result.Id);
            Assert.Equal(21, result.Number);
        });
    }

    [Fact]
    public async Task GetBasicObject_WhenObjectDoesNotExist_ReturnsNull()
    {
        _pact.UponReceiving("a request for an object that does not exist")
                .Given(ProviderStates.ObjectDoesNotExist)
                .WithRequest(HttpMethod.Get, "/basic/missing")
                .WithHeader("Accept", "application/json")
             .WillRespond()
                .WithStatus(HttpStatusCode.NotFound);

        await _pact.VerifyAsync(async context =>
        {
            var client = CreateClient(context);

            var result = await client.GetBasicObjectAsync("missing", TestContext.Current.CancellationToken);

            Assert.Null(result);
        });
    }

    private static BasicApiClient CreateClient(IConsumerContext context) =>
        new(new HttpClient { BaseAddress = context.MockServerUri });
}
