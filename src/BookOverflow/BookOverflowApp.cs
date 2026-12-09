namespace BookOverflow;

/// <summary>Where BookOverflow gets its ClassicBooks address, and the publisher it sends suggestions to.</summary>
public sealed class BookOverflowOptions
{
    public required Uri ClassicBooksUrl { get; init; }
    public required SuggestionPublisher Publisher { get; init; }
    public HttpClient? Http { get; init; }
}

/// <summary>The BookOverflow HTTP service: GET /BookOverflow/suggestion?email=... (see README).</summary>
public static class BookOverflowApp
{
    public static WebApplication Build(string[] args, BookOverflowOptions options)
    {
        throw new NotImplementedException("BookOverflow is not written yet.");
    }
}
