using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PactNet;
using PactNet.Verifier;
using PactTests.Shared;
using Xunit;

namespace Provider.PactTests;

/// <summary>
/// Provider-side verification: replays every interaction in the consumer's pact file
/// against the real Provider app, running on Kestrel on a random free port.
/// </summary>
public sealed class BasicApiProviderTests(ITestOutputHelper output) : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            services.AddSingleton<IStartupFilter, ProviderStateStartupFilter>()));

    [Fact]
    public void Provider_HonoursPactWithConsumer()
    {
        Assert.True(File.Exists(PactPaths.PactFile),
            $"Pact file not found at '{PactPaths.PactFile}'. Run the consumer tests first.");

        var providerUri = StartProvider();

        using var verifier = new PactVerifier(PactPaths.ProviderName, new PactVerifierConfig
        {
            Outputters = [new XunitOutput(output)],
            LogLevel = PactLogLevel.Information,
        });

        verifier
            .WithHttpEndpoint(providerUri)
            .WithFileSource(new FileInfo(PactPaths.PactFile))
            .WithProviderStateUrl(new Uri(providerUri, ProviderStateMiddleware.Path))
            .Verify();
    }

    private Uri StartProvider()
    {
        _factory.UseKestrel(port: 0);
        _factory.StartServer();

        var address = _factory.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!
            .Addresses.First();

        return new Uri(address);
    }

    public void Dispose() => _factory.Dispose();
}
