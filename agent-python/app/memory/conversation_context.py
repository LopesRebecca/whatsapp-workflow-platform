from typing import Any

from pydantic import BaseModel, Field


class ConversationContext(BaseModel):
    conversation_id: str = Field(alias="conversationId")
    tenant_id: str = Field(alias="tenantId")
    current_flow_id: str | None = Field(default=None, alias="currentFlowId")
    current_step_key: str | None = Field(default=None, alias="currentStepKey")
    known_fields: dict[str, Any] = Field(default_factory=dict, alias="knownFields")

    model_config = {"populate_by_name": True}
