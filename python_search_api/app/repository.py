import json
from pathlib import Path
from app.models import Document

DATA_PATH = Path(__file__).resolve().parents[2] / "data" / "documents.json"


def load_documents() -> list[Document]:
    with open(DATA_PATH, "r", encoding="utf-8") as f:
        return [Document(**item) for item in json.load(f)]
