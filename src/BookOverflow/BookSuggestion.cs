namespace BookOverflow;

/// <summary>A book, as ClassicBooks returns it, and as BookOverflow returns it to its caller.</summary>
public sealed record BookSuggestion(string Name, string Edition, string Format, IReadOnlyList<string> Authors);

/// <summary>The message published to Kafka: the reader's email, and the book. Matches schemas/dont_forget_message.avsc.</summary>
public sealed record SuggestionMessage(string Email, BookSuggestion Suggestion);
