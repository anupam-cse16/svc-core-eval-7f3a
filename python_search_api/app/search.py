from app.models import Document, SearchResult


def search_documents(query: str, documents: list[Document], limit: int = 5) -> list[SearchResult]:
    """
    TODO: Implement ranking logic.

    Expected ranking rules:
    - exact title match should rank highest
    - partial title match should rank above tag/content matches
    - tag match should rank above content match
    - content match should still be returned
    - include matched_fields and short excerpt when content matches
    """
    if not query or not query.strip():
        return []

    # Current implementation is intentionally naive.
    # Candidate should replace/improve this.
    q = query.lower().strip()
    results: list[SearchResult] = []

    for doc in documents:
        if q in doc.title.lower() or q in doc.content.lower() or any(q in tag.lower() for tag in doc.tags):
            results.append(
                SearchResult(
                    id=doc.id,
                    title=doc.title,
                    score=1,
                    matched_fields=["unknown"],
                    excerpt=None,
                )
            )

    return results[:limit]
