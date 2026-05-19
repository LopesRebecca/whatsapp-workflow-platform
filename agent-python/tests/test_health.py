from fastapi.testclient import TestClient

from app.main import app


def test_health_returns_ok() -> None:
    client = TestClient(app)

    response = client.get("/health")

    assert response.status_code == 200
    assert response.json() == {"status": "OK"}


def test_agent_api_key_is_required() -> None:
    client = TestClient(app)

    response = client.post("/api/agent/intent/classify", json={"userMessage": "oi"})

    assert response.status_code == 401
