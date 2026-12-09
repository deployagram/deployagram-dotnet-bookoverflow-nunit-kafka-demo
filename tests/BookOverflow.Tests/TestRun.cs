using NUnit.Framework;

namespace BookOverflow.Tests;

/// <summary>Starts Kafka and the Schema Registry once for the test run, and stops them at the end.</summary>
[SetUpFixture]
public sealed class TestRun
{
    public static KafkaFixture Kafka { get; } = new KafkaFixture();

    [OneTimeSetUp]
    public Task StartAsync() => Kafka.InitializeAsync();

    [OneTimeTearDown]
    public Task StopAsync() => Kafka.DisposeAsync();
}
