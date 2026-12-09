using NUnit.Framework;

namespace BookOverflow.Tests;

/// <summary>Starts Deployagram, then Kafka and the Schema Registry, once for the test run, and stops them at the end.</summary>
[SetUpFixture]
public sealed class TestRun
{
    public static BookOverflowRunFixture Run { get; } = new BookOverflowRunFixture();

    [OneTimeSetUp]
    public Task StartAsync() => Run.InitializeAsync();

    [OneTimeTearDown]
    public Task StopAsync() => Run.DisposeAsync();
}
