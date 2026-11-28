using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using PactTests.Shared;
using Provider;

namespace Provider.PactTests;

/// <summary>
/// Test-only endpoint the Pact verifier calls before each interaction to put the provider
/// into the state the consumer described (e.g. "an object with id 'tester' exists").
/// It is added via an <see cref="IStartupFilter"/> so the production app never exposes it.
/// </summary>
internal sealed class ProviderStateMiddleware(RequestDelegate next)
{
    public const string Path = "/provider-states";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context, IBasicObjectRepository repository)
    {
        if (!context.Request.Path.Equals(Path, StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var request = await JsonSerializer.DeserializeAsync<ProviderStateRequest>(
            context.Request.Body, JsonOptions, context.RequestAborted);

        if (request?.Action is null or "setup")
        {
            switch (request?.State)
            {
                case ProviderStates.ObjectExists:
                    repository.Upsert(new BasicObject("tester", 21));
                    break;
                case ProviderStates.ObjectDoesNotExist:
                    repository.Delete("missing");
                    break;
                default:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync($"Unknown provider state: '{request?.State}'");
                    return;
            }
        }

        context.Response.StatusCode = StatusCodes.Status200OK;
    }

    private sealed record ProviderStateRequest(string? State, string? Action);
}

internal sealed class ProviderStateStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.UseMiddleware<ProviderStateMiddleware>();
        next(app);
    };
}
