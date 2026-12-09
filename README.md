# .NET BookOverflow Demo (NUnit, Confluent.Kafka, WireMock.Net, Testcontainers, Deployagram)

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
* Deployagram records the calls and the Kafka traffic, through the Collector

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
    BookOverflowRunFixture.cs             starts Deployagram, then Kafka and the Schema Registry, once for the run
    BookOverflowTestServer.cs             runs BookOverflow in-process on a free port
    DeployagramInstrumentation.cs         marks each test's end on the Collector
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

## Deployagram instrumentation

The tests use the `Deployagram.*` packages from the local feed in `nuget.config`. Each call is recorded to the Collector:

| Call | How it is recorded |
|---|---|
| AliceA → BookOverflow (the HTTP call) | The test records it (`Deployagram.Core` `Inbound`) |
| BookOverflow → ClassicBooks (the HTTP client) | `Deployagram.WireMock` records the WireMock.Net stub's calls |
| BookOverflow → Kafka (the produced message) | `Deployagram.ConfluentKafka` `RecordingProducer` reports each acknowledged record |

* `BookOverflowRunFixture` starts the Collector in Kafka runtime mode, then Kafka and the Schema Registry on a Docker
  network, and attaches the Collector to that network. If one Collector is already running, the run uses it, and it must
  be in runtime mode (otherwise the Kafka configuration is refused with HTTP 409).
* There is no Proxy, so the run does not start one.
* `.github/workflows/prod-release.yml` starts a Collector before the build, marks the test run complete (build ID
  `gha-dotnet-BookOverflow-nunit-wiremock-<run>-<timestamp>`), runs the contract query, flushes the run to Deployagram Cloud,
  runs the contract check, and then pretends to deploy.

## Run the tests

Docker must be running. The tests start Kafka and a Schema Registry in Docker, and stop them at the end. The Deployagram
licence files (`.deployagram` and `.env`) must be in this folder; git ignores both.

```bash
dotnet build
dotnet test
```

If Testcontainers cannot find Docker (on macOS with Docker Desktop, for example), set `DOCKER_HOST` to the socket that
`docker context inspect` reports.
