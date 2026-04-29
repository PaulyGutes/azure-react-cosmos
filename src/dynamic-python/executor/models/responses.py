from pydantic import BaseModel


class ExecuteResponse(BaseModel):
    """Result of a sandboxed execution (reserved for later work orders)."""

    output: str
    success: bool
    error: str | None = None
    execution_duration_ms: int


class CheckpointResponse(BaseModel):
    """Checkpoint / persisted state handle (reserved for later work orders)."""

    state_path: str
    success: bool
    size_bytes: int
