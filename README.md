# BasicPact — Consumer-Driven Contract Testing with Pact & .NET

[![CI](../../actions/workflows/ci.yml/badge.svg)](../../actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A small, self-contained example of **consumer-driven contract testing** using
[Pact](https://docs.pact.io/) ([PactNet 5](https://github.com/pact-foundation/pact-net)) and **.NET 10**.

It shows how a consumer and a provider can be tested **independently**, while still guaranteeing
they agree on the shape of the HTTP API between them, without spinning up both services
together for slow and brittle end-to-end tests.

## How it works

```mermaid
sequenceDiagram
    participant CT as Consumer tests
    participant Mock as Pact mock server
    participant File as pacts/Consumer-BasicApi.json
    participant PV as Pact verifier
    participant API as Provider (real app on Kestrel)

    Note over CT,Mock: 1. Consumer side
    CT->>Mock: BasicApiClient makes real HTTP calls
    Mock-->>CT: Responds as the consumer expects
    CT->>File: Interactions written to the pact (contract)

    Note over PV,API: 2. Provider side
    File->>PV: Load contract
    PV->>API: POST /provider-states (set up state)
    PV->>API: Replay each request
    API-->>PV: Real responses
    PV-->>PV: Compare against the contract
```

1. **Consumer tests** describe the requests the consumer makes and the responses it relies on.
   The real `BasicApiClient` is exercised against Pact's mock server, and the interactions are
   saved to [`pacts/Consumer-BasicApi.json`](pacts/Consumer-BasicApi.json).
2. **Provider tests** start the real Provider API on a random port, then replay every
   interaction from the pact file against it. Before each interaction, a test-only
   `/provider-states` endpoint seeds the data that interaction needs.

If the provider changes in a way that breaks the consumer (for example, renaming `number` to `count`),
the provider build fails:

```
has a matching body (FAILED)
    $ -> Actual map is missing the following keys: number
```

## Contract covered

| Interaction | Provider state | Request | Expected response |
|---|---|---|---|
| Existing object | `an object with id 'tester' exists` | `GET /basic/tester` | `200` `{ "id": <string>, "number": <integer> }` |
| Missing object | `no object with id 'missing' exists` | `GET /basic/missing` | `404` |

The consumer test for the existing object uses Pact **type matchers**, so the provider is
held to the *shape* of the response and not to hard-coded values.

## Project structure

```
src/
  Consumer/                 Typed HttpClient (BasicApiClient) that calls the API
  Provider/                 ASP.NET Core minimal API: GET /basic/{id}
tests/
  Consumer.PactTests/       Consumer contract tests → generate the pact file
  Provider.PactTests/       Provider verification + provider-state middleware
  Shared/                   Names, paths and provider states shared by both sides
pacts/                      Generated contract (committed so each side can run independently)
.github/workflows/ci.yml    Runs consumer tests, then provider verification
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# 1. Consumer tests: regenerate the contract
dotnet test --project tests/Consumer.PactTests

# 2. Provider verification: check the API honours the contract
dotnet test --project tests/Provider.PactTests

# Or run everything
dotnet test
```

To run the Provider API by itself:

```bash
dotnet run --project src/Provider
curl http://localhost:5080/basic/tester   # {"id":"tester","number":21}
```

## Tech

- .NET 10, ASP.NET Core minimal APIs
- PactNet 5 (Pact Specification v4, Rust core)
- xUnit v3 on Microsoft.Testing.Platform
- `WebApplicationFactory` hosting the provider on Kestrel for verification
- Central package management, nullable reference types, warnings treated as errors
- GitHub Actions CI

## Possible next steps

In a real multi-team setup, the pact file would be published to a
[Pact Broker / PactFlow](https://docs.pact.io/pact_broker) instead of being shared through the
repository, and `can-i-deploy` would gate releases.

## License

[MIT](LICENSE)
