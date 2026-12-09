# .NET BookOverflow Demo (NUnit, Confluent.Kafka, WireMock.Net, Testcontainers)

A minimal ASP.NET Core (.NET 10) service, and a service test suite written with NUnit. It is the .NET port of the
BookOverflow demos. BookOverflow asks ClassicBooks for a book over HTTP, publishes the suggestion to Kafka as an Avro
message, and returns the book to the caller.

## What it does

`GET /BookOverflow/suggestion?email=...` returns a random book as JSON:

```
GET /BookOverflow/suggestion?email=test@deployagram.com
Accept: application/json
```

* It calls `GET /ClassicBooks/random` (the HTTP client), with `Accept: application/json`.
* It publishes `{ email, suggestion }` to `SuppliedSuggestionsTopic` as an Avro message. The schema is
  `schemas/dont_forget_message.avsc`, and the value is registered with the Confluent Schema Registry.
* It responds with the book (`200`). A missing `email` gets `400`.

## Tech

* .NET 10 SDK (pinned in `global.json`), ASP.NET Core minimal APIs
* Confluent.Kafka and Confluent.SchemaRegistry.Serdes.Avro, with the Avro value serializer
* NUnit for the tests
* WireMock.Net stubs ClassicBooks in the tests
* Testcontainers starts Kafka and a Schema Registry in Docker for the tests

## Project layout

```
src/BookOverflow/                         the application
    BookOverflow.csproj
    BookOverflowApp.cs                    the HTTP endpoint that suggests a book
    BookSuggestion.cs                     the suggestion the reader is given
    ClassicBooksClient.cs                 calls ClassicBooks for a random book
    Program.cs                            starts the application
    SuggestionPublisher.cs                publishes the suggestion to Kafka as Avro
schemas/dont_forget_message.avsc          the Avro schema of the message on the topic
tests/BookOverflow.Tests/
    BookOverflowEnvironment.cs            the names and addresses the tests use
    BookOverflowResourceTest.cs           the service test: call BookOverflow, check the response and the Kafka message
    BookOverflowTestServer.cs             runs BookOverflow in-process on a free port
    KafkaFixture.cs                       starts Kafka and the Schema Registry in Docker
    TestRun.cs                            holds the run's fixtures, started once and stopped at the end
```

## Run the application

The application needs a Kafka broker, a Schema Registry, and a ClassicBooks service to call.

```bash
dotnet run --project src/BookOverflow -- --urls http://127.0.0.1:8081
```

It reads `KAFKA_BROKERS` (default `localhost:9092`), `SCHEMA_REGISTRY_URL` (default `http://localhost:8081`) and
`CLASSIC_BOOKS_URL` (default `http://localhost:9050`).

## Run the tests

Docker must be running. The tests start Kafka and a Schema Registry in Docker, and stop them at the end.

```bash
dotnet build
dotnet test
```

If Testcontainers cannot find Docker (on macOS with Docker Desktop, for example), set `DOCKER_HOST` to the socket that
`docker context inspect` reports.
