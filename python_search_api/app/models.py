from pydantic import BaseModel
from typing import List


class Document(BaseModel):
    id: str
    title: str
    content: str
    tags: List[str]


class SearchResult(BaseModel):
    id: str
    title: str
    score: int
    matched_fields: List[str]
    excerpt: str | None = None
