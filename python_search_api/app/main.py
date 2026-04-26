from fastapi import FastAPI, Query
from app.repository import load_documents
from app.search import search_documents

app = FastAPI(title="Search Ranking Interview API")
DOCUMENTS = load_documents()


@app.get("/search")
def search(q: str = Query(..., min_length=1), limit: int = 5):
    return search_documents(q, DOCUMENTS, limit)
