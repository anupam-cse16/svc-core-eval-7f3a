# Python Search API Exercise

## Setup

```bash
python -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```

## Run tests

```bash
pytest
```

## Task

Implement ranking in `app/search.py`.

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
