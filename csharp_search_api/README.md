# C# Search API Exercise

## Setup

```bash
cd SearchApi
dotnet run --urls http://0.0.0.0:5001
```

## Test

```bash
cd SearchApi.Tests
dotnet test
```

## Task

Implement ranking in `SearchApi/SearchService.cs`.

Endpoint:

```http
GET /search?q=confluent
```

Expected behavior:

- exact title match ranks highest
- partial title match ranks above tag/content matches
- tag match ranks above content match
- return top results with score, matched fields, and excerpt

## Suggested follow-up

Add query caching and discuss invalidation strategy.
