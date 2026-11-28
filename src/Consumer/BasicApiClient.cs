using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Consumer;

/// <summary>Typed HTTP client for the Basic API (the provider).</summary>
public sealed class BasicApiClient(HttpClient httpClient)
{
    /// <summary>
    /// Fetches a <see cref="BasicObject"/> by id.
    /// Returns <c>null</c> when the provider responds 404 Not Found.
    /// </summary>
    /// <exception cref="HttpRequestException">Any other non-success status code.</exception>
    public async Task<BasicObject?> GetBasicObjectAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/basic/{Uri.EscapeDataString(id)}");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BasicObject>(cancellationToken);
    }
}
