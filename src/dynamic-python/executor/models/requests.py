from pydantic import BaseModel


class ExecuteRequest(BaseModel):
    """Inbound payload for code execution (models only in WO-2; no /execute yet)."""

    code: str
    timeout_seconds: int
