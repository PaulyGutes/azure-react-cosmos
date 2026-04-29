"""Python Executor FastAPI entrypoint (WO-2). No execution, Snowflake, or state logic."""

from __future__ import annotations

from fastapi import FastAPI

from routers import health

app = FastAPI(
    title="Python Executor",
    version="0.1.0",
    description="Sandbox Python execution service (LLM Code Sandbox / ADR-003).",
)
app.include_router(health.router)
