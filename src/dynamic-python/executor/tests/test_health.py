"""GET /health — high-signal: contract for liveness and JSON shape."""

from fastapi.testclient import TestClient

from main import app


def test_health_returns_200_status_ok() -> None:
    with TestClient(app) as client:
        response = client.get("/health")
    assert response.status_code == 200
    assert response.json() == {"status": "ok"}
