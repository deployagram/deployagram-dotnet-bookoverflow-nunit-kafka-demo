using Avro.Generic;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Microsoft.AspNetCore.Builder;

namespace BookOverflow.Tests;

/// <summary>Runs BookOverflow in-process on a free local port, for the tests to call over HTTP.</summary>
internal sealed class BookOverflowTestServer : IAsyncDisposable
{
    private readonly WebApplication _app;
    private readonly IProducer<string, GenericRecord> _producer;

    private BookOverflowTestServer(WebApplication app, IProducer<string, GenericRecord> producer, string url)
    {
        _app = app;
        _producer = producer;
        Url = url;
    }

    public string Url { get; }

    public static async Task<BookOverflowTestServer> StartAsync(Uri classicBooksUrl)
    {
        var kafka = TestRun.Kafka;
        var registry = new CachedSchemaRegistryClient(new SchemaRegistryConfig { Url = kafka.SchemaRegistryUrl });
        var producer = new ProducerBuilder<string, GenericRecord>(new ProducerConfig { BootstrapServers = kafka.BootstrapServers })
            .SetValueSerializer(new AvroSerializer<GenericRecord>(registry))
            .Build();

        var app = BookOverflowApp.Build(new[] { "--urls", "http://127.0.0.1:0" }, new BookOverflowOptions
        {
            ClassicBooksUrl = classicBooksUrl,
            Publisher = new SuggestionPublisher((topic, message) => producer.ProduceAsync(topic, message), BookOverflowEnvironment.Topic),
        });
        await app.StartAsync();
        return new BookOverflowTestServer(app, producer, app.Urls.First().TrimEnd('/') + "/");
    }

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        _producer.Dispose();
    }
}
