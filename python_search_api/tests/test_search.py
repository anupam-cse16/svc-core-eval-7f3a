from app.models import Document
from app.search import search_documents


def test_search_returns_matching_documents():
    docs = [
        Document(id="1", title="Confluent Battlecard", content="Kafka positioning", tags=["competitive"]),
        Document(id="2", title="Other Doc", content="Nothing relevant", tags=[]),
    ]

    results = search_documents("confluent", docs)

    assert len(results) == 1
    assert results[0].id == "1"


def test_title_match_should_rank_above_content_match():
    docs = [
        Document(id="1", title="Generic Battlecard", content="Confluent mentioned many times. Confluent Confluent.", tags=[]),
        Document(id="2", title="Confluent Battlecard", content="Short content", tags=[]),
    ]

    results = search_documents("confluent", docs)

    # Candidate should make this pass.
    assert results[0].id == "2"


def test_tag_match_should_rank_above_content_match():
    docs = [
        Document(id="1", title="Generic Overview", content="This mentions confluent in content", tags=[]),
        Document(id="2", title="Partner Overview", content="Other content", tags=["confluent"]),
    ]

    results = search_documents("confluent", docs)

    # Candidate should make this pass.
    assert results[0].id == "2"
