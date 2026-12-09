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
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        var classicBooks = new ClassicBooksClient(options.Http ?? new HttpClient(), options.ClassicBooksUrl);

        app.MapGet("/BookOverflow/suggestion", async (string? email, CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrEmpty(email))
            {
                return Results.Json(new { message = "The email parameter is required" }, statusCode: StatusCodes.Status400BadRequest);
            }

            try
            {
                var book = await classicBooks.FetchRandomBookAsync(cancellationToken);
                await options.Publisher.PublishAsync(new SuggestionMessage(email, book));
                return Results.Json(book);
            }
            catch (Exception error)
            {
                return Results.Json(new { message = error.Message }, statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        return app;
    }
}
