# Search Ranking AI Coding Interview

This repository contains the same interview exercise in two implementations:

- `python_search_api`
- `csharp_search_api`

You can choose the implementation you are most comfortable with.

## Goal

You will work on a small existing search API and improve its document ranking behavior.

The goal is not to build a production search engine from scratch. The goal is to show how you approach a search-related problem, how you use AI tools, how you reason about relevance, and how you validate your changes.

You are welcome to use AI tools such as GitHub Copilot, ChatGPT, Claude, or similar assistants during the exercise.

## What You Need To Build

Implement or improve a search endpoint that ranks documents based on how relevant they are to a user query.

The API should search across a small in-memory document dataset.

Each document includes fields such as:

- `id`
- `title`
- `content`
- `tags`

## Expected Ranking Behavior

The search endpoint should return documents ordered by relevance.

Use a simple scoring model based on the following rules:

1. Exact title match should receive the highest score.
2. Partial title match should rank higher than tag or content matches.
3. Tag matches should rank higher than content-only matches.
4. Content matches should still be returned when relevant.
5. Results with no meaningful match should not be returned.

You are free to choose the exact numeric scoring values, but your scoring model should be deterministic and easy to explain.

## Expected Response Shape

Each search result should include:

- document id
- title
- score
- matched fields
- short excerpt from the content when applicable

Example response shape:

```json
[
  {
    "id": "doc-1",
    "title": "Elasticsearch Relevance Tuning",
    "score": 85,
    "matchedFields": ["title", "tags"],
    "excerpt": "...improve search relevance by tuning ranking signals..."
  }
]
```

Field names may vary slightly depending on the language implementation, but the returned information should be clear and consistent.

## Example Queries

Use these sample queries to validate your implementation.

### Query: `elasticsearch`

Expected behavior:

- Documents with `elasticsearch` in the title should rank highest.
- Documents with `elasticsearch` only in tags or content should rank lower.

### Query: `ranking`

Expected behavior:

- Documents about ranking or relevance should be returned.
- Title matches should rank above content-only matches.

### Query: `sales deck`

Expected behavior:

- Documents whose title or content mentions sales decks should be returned.
- If multiple documents match, stronger title/tag matches should rank higher.

### Query: `cache`

Expected behavior:

- Documents about caching should be returned.
- Content-only matches are valid, but should not outrank stronger title/tag matches.

### Query: `unknown query`

Expected behavior:

- If no document matches meaningfully, return an empty result set.

## Suggested Approach

You can approach the exercise however you prefer. A simple approach could be:

1. Read the README and inspect the existing code structure.
2. Identify where the search logic currently lives.
3. Define a clear scoring model.
4. Implement the ranking logic.
5. Return matched fields and score.
6. Add or update tests.
7. Manually validate a few example queries.
8. Be ready to explain your implementation and tradeoffs.

## AI Tool Usage

You are encouraged to use AI tools, but you should remain in control of the solution.

Good usage examples:

- Asking AI to explain part of the existing code.
- Asking AI to generate a helper function, then reviewing and adjusting it.
- Asking AI to suggest test cases.
- Asking AI to help refactor code after you already understand the approach.

Please be prepared to explain:

- what you asked the AI tool
- what output you accepted or rejected
- what you changed manually
- how you verified correctness

## Testing Expectations

Add or update tests for the ranking behavior.

At minimum, try to cover:

- exact title match ranks above partial/content matches
- tag match ranks above content-only match
- content-only match is still returned
- no-match query returns no results
- matched fields are correctly returned

Manual validation is also acceptable during the exercise, but automated tests are preferred when time allows.

## Edge Cases To Consider

You do not need to solve every edge case perfectly, but you should think about some of these:

- case-insensitive matching
- empty query
- multiple matching fields in the same document
- multiple documents with the same score
- query terms appearing in title and content
- no matching documents

## Optional Enhancements

If you finish the base exercise early, you can discuss or implement one of the following enhancements:

### 1. Query Caching

Add an in-memory cache for repeated queries.

Consider:

- cache key format
- cache invalidation when documents change
- freshness vs latency tradeoff

### 2. Fuzzy Matching

Support simple typo tolerance or token overlap.

Possible approaches:

- token overlap
- Jaccard similarity
- Levenshtein distance
- simple normalization rules

You do not need a perfect fuzzy search implementation. The goal is to explain the tradeoffs.

### 3. Embedding / Vector Search Evolution

Discuss how this system could evolve toward semantic search.

Consider:

- where embeddings would be generated
- where vectors would be stored
- how query embeddings would be computed
- how cosine similarity or vector distance would be used
- how lexical and semantic scores could be combined
- how to evaluate whether the new ranking is better

## Notes

This exercise intentionally uses a small local dataset and simplified scoring rules.

In a production system, search ranking could involve indexes, analyzers, vector embeddings, personalization, access control, caching, reranking, and quality evaluation. For this exercise, focus on building a clear, correct, and explainable solution.

