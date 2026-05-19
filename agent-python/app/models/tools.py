from typing import Any

from pydantic import BaseModel, Field

from app.models.enums import ToolName


class ToolCall(BaseModel):
    name: ToolName
    arguments: dict[str, Any] = Field(default_factory=dict)


class ToolResult(BaseModel):
    name: ToolName
    success: bool
    data: dict[str, Any] = Field(default_factory=dict)
    warning: str | None = None
