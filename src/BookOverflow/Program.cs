using BookOverflow;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Avro.Generic;

var brokers = Environment.GetEnvironmentVariable("KAFKA_BROKERS") ?? "localhost:9092";
var schemaRegistryUrl = Environment.GetEnvironmentVariable("SCHEMA_REGISTRY_URL") ?? "http://localhost:8081";
var classicBooksUrl = new Uri(Environment.GetEnvironmentVariable("CLASSIC_BOOKS_URL") ?? "http://localhost:9050");

using var registry = new CachedSchemaRegistryClient(new SchemaRegistryConfig { Url = schemaRegistryUrl });
var producer = new ProducerBuilder<string, GenericRecord>(new ProducerConfig { BootstrapServers = brokers })
    .SetValueSerializer(new AvroSerializer<GenericRecord>(registry))
    .Build();

var app = BookOverflowApp.Build(args, new BookOverflowOptions
{
    ClassicBooksUrl = classicBooksUrl,
    Publisher = new SuggestionPublisher((topic, message) => producer.ProduceAsync(topic, message), "SuppliedSuggestionsTopic"),
});
app.Run();
