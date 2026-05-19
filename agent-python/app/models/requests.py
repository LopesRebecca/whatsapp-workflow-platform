from typing import Any

from pydantic import BaseModel, Field


class AgentMessageContext(BaseModel):
    tenant_id: str = Field(alias="tenantId")
    conversation_id: str = Field(alias="conversationId")
    phone_number: str = Field(alias="phoneNumber")
    user_message: str = Field(alias="userMessage")
    current_flow_id: str | None = Field(default=None, alias="currentFlowId")
    current_step_key: str | None = Field(default=None, alias="currentStepKey")
    current_step_type: str | None = Field(default=None, alias="currentStepType")
    known_fields: dict[str, Any] = Field(default_factory=dict, alias="knownFields")
    conversation_summary: str | None = Field(default=None, alias="conversationSummary")
    locale: str = "pt-BR"

    model_config = {"populate_by_name": True}


class ProcessMessageRequest(AgentMessageContext):
    pass


class IntentClassificationRequest(BaseModel):
    tenant_id: str | None = Field(default=None, alias="tenantId")
    conversation_id: str | None = Field(default=None, alias="conversationId")
    user_message: str = Field(alias="userMessage")
    current_flow_id: str | None = Field(default=None, alias="currentFlowId")
    current_step_key: str | None = Field(default=None, alias="currentStepKey")
    current_step_type: str | None = Field(default=None, alias="currentStepType")
    known_fields: dict[str, Any] = Field(default_factory=dict, alias="knownFields")
    conversation_summary: str | None = Field(default=None, alias="conversationSummary")
    locale: str = "pt-BR"

    model_config = {"populate_by_name": True}


class FieldExtractionRequest(BaseModel):
    user_message: str = Field(alias="userMessage")
    current_step_key: str | None = Field(default=None, alias="currentStepKey")
    current_step_type: str | None = Field(default=None, alias="currentStepType")
    known_fields: dict[str, Any] = Field(default_factory=dict, alias="knownFields")
    expected_fields: list[str] = Field(default_factory=list, alias="expectedFields")
    locale: str = "pt-BR"

    model_config = {"populate_by_name": True}


class PaymentProofAnalysisRequest(BaseModel):
    tenant_id: str | None = Field(default=None, alias="tenantId")
    conversation_id: str | None = Field(default=None, alias="conversationId")
    attachment_url: str | None = Field(default=None, alias="attachmentUrl")
    extracted_text: str | None = Field(default=None, alias="extractedText")
    file_name: str | None = Field(default=None, alias="fileName")
    locale: str = "pt-BR"

    model_config = {"populate_by_name": True}
