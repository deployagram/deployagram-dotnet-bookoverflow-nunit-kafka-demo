using Deployagram.Kafka;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;
using Testcontainers.Kafka;

namespace BookOverflow.Tests;

/// <summary>
/// Starts a Kafka broker (KRaft) and a Confluent Schema Registry for the test run, on a Docker network of their own, and
/// creates the topic. The tests reach them on 127.0.0.1.
/// </summary>
public sealed class KafkaFixture : IKafkaBroker, IKafkaSchemaRegistry
{
    private const string BrokerAlias = "kafka";
    private const string BrokerNetworkAddress = "kafka:29092";
    private const string RegistryAlias = "schema-registry";
    private const int RegistryPort = 8081;

    private INetwork? _network;
    private KafkaContainer? _kafka;
    private IContainer? _registry;

    /// <summary>The broker as the test process uses it, for example 127.0.0.1:50123.</summary>
    public string BootstrapServers { get; private set; } = string.Empty;

    /// <summary>The Schema Registry as the test process uses it, for example http://127.0.0.1:50124.</summary>
    public string SchemaRegistryUrl { get; private set; } = string.Empty;

    /// <summary>The Docker network the broker and registry are on.</summary>
    public string NetworkName => _network?.Name ?? throw new InvalidOperationException("Kafka has not started.");

    /// <summary>The broker as containers on that network reach it.</summary>
    public string NetworkBrokerAddress => BrokerNetworkAddress;

    /// <summary>The Schema Registry as containers on that network reach it.</summary>
    public string NetworkSchemaRegistryUrl => $"http://{RegistryAlias}:{RegistryPort}";

    public async Task InitializeAsync()
    {
        _network = new NetworkBuilder().Build();
        await _network.CreateAsync();

        _kafka = new KafkaBuilder("confluentinc/cp-kafka:7.6.1")
            .WithKRaft()
            .WithNetwork(_network)
            .WithNetworkAliases(BrokerAlias)
            .WithListener(BrokerNetworkAddress)
            .Build();
        await _kafka.StartAsync();
        BootstrapServers = HostAddressOf(_kafka.GetBootstrapAddress());

        _registry = new ContainerBuilder()
            .WithImage("confluentinc/cp-schema-registry:7.6.1")
            .WithNetwork(_network)
            .WithNetworkAliases(RegistryAlias)
            .WithPortBinding(RegistryPort, true)
            .WithEnvironment("SCHEMA_REGISTRY_HOST_NAME", RegistryAlias)
            .WithEnvironment("SCHEMA_REGISTRY_LISTENERS", $"http://0.0.0.0:{RegistryPort}")
            .WithEnvironment("SCHEMA_REGISTRY_KAFKASTORE_BOOTSTRAP_SERVERS", "PLAINTEXT://" + BrokerNetworkAddress)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(RegistryPort).ForPath("/subjects")))
            .Build();
        await _registry.StartAsync();
        SchemaRegistryUrl = $"http://127.0.0.1:{_registry.GetMappedPublicPort(RegistryPort)}";

        using var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = BootstrapServers }).Build();
        await admin.CreateTopicsAsync(new[]
        {
            new TopicSpecification { Name = BookOverflowEnvironment.Topic, NumPartitions = 1, ReplicationFactor = 1 },
        });
    }

    public async Task DisposeAsync()
    {
        if (_registry != null)
        {
            await _registry.DisposeAsync();
        }
        if (_kafka != null)
        {
            await _kafka.DisposeAsync();
        }
        if (_network != null)
        {
            await _network.DisposeAsync();
        }
    }

    /// <summary>GetBootstrapAddress returns a URL-like "plaintext://host:port/"; the clients want "host:port".</summary>
    private static string HostAddressOf(string bootstrapAddress)
    {
        var uri = new Uri(bootstrapAddress);
        return $"{uri.Host}:{uri.Port}";
    }
}
