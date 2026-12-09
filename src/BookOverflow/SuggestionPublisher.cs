using Avro;
using Avro.Generic;
using Confluent.Kafka;

namespace BookOverflow;

/// <summary>The produce call the publisher makes: a producer's ProduceAsync, possibly wrapped by a recorder.</summary>
public delegate Task ProduceFunc(string topic, Message<string, GenericRecord> message);

/// <summary>
/// Publishes suggestions to Kafka as Avro. The value is a GenericRecord written with schemas/dont_forget_message.avsc. The producer
/// must be built with the Avro value serializer (see Program.cs).
/// </summary>
public sealed class SuggestionPublisher(ProduceFunc produce, string topic)
{
    private static readonly RecordSchema MessageSchema = (RecordSchema)Schema.Parse(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schemas", "dont_forget_message.avsc")));

    public async Task PublishAsync(SuggestionMessage message)
    {
        var suggestion = new GenericRecord((RecordSchema)MessageSchema.Fields.Single(f => f.Name == "suggestion").Schema);
        suggestion.Add("name", message.Suggestion.Name);
        suggestion.Add("edition", message.Suggestion.Edition);
        suggestion.Add("format", message.Suggestion.Format);
        suggestion.Add("authors", message.Suggestion.Authors.Cast<object>().ToArray());

        var value = new GenericRecord(MessageSchema);
        value.Add("email", message.Email);
        value.Add("suggestion", suggestion);

        await produce(topic, new Message<string, GenericRecord> { Key = message.Email, Value = value });
    }
}
