namespace BookOverflow.Tests;

/// <summary>Settings shared by the tests: the topic the service publishes to, and the reader's email.</summary>
internal static class BookOverflowEnvironment
{
    public const string Topic = "SuppliedSuggestionsTopic";
    public const string Email = "test@deployagram.com";

    /// <summary>The caller, namespaced as DEMOS/AGENTS.md asks for BookOverflow's tests (AliceA).</summary>
    public const string Caller = "ORG_ctm_01m1q5r0gwedsnynkkgtwywrxj:AliceA";
    public const string CalleeName = "BookOverflow";
}
