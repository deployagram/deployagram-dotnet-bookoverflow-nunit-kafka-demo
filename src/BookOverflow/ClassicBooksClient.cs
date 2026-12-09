using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BookOverflow;

/// <summary>Thrown when ClassicBooks does not return a book.</summary>
public sealed class ClassicBooksException(int status) : Exception($"ClassicBooks responded with HTTP {status}")
{
    public int Status { get; } = status;
}

/// <summary>GET /ClassicBooks/random: asks ClassicBooks for a book, as JSON.</summary>
public sealed class ClassicBooksClient(HttpClient http, Uri baseUrl)
{
    public async Task<BookSuggestion> FetchRandomBookAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(baseUrl, "/ClassicBooks/random"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new ClassicBooksException((int)response.StatusCode);
        }
        return await response.Content.ReadFromJsonAsync<BookSuggestion>(cancellationToken)
            ?? throw new ClassicBooksException((int)response.StatusCode);
    }
}
