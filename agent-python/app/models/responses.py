from datetime import date
from decimal import Decimal
from typing import Any

from pydantic import BaseModel, Field

from app.models.enums import DecisionType, IntentType
from app.models.tools import ToolCall


class HealthResponse(BaseModel):
    status: str


class IntentClassificationResponse(BaseModel):
    intent: IntentType
    confidence: float = Field(ge=0, le=1)
    reasoning: str | None = None


class ExtractedField(BaseModel):
    name: str
    value: Any
    confidence: float = Field(default=0.7, ge=0, le=1)


class FieldExtractionResponse(BaseModel):
    extracted_fields: list[ExtractedField] = Field(default_factory=list, alias="extractedFields")
    missing_fields: list[str] = Field(default_factory=list, alias="missingFields")
    confidence: float = Field(default=0.0, ge=0, le=1)

    model_config = {"populate_by_name": True}


class PaymentProofAnalysisResponse(BaseModel):
    amount: Decimal | None = None
    transaction_date: date | None = Field(default=None, alias="transactionDate")
    receiver_name: str | None = Field(default=None, alias="receiverName")
    pix_key: str | None = Field(default=None, alias="pixKey")
    end_to_end_id: str | None = Field(default=None, alias="endToEndId")
    confidence: float = Field(default=0.0, ge=0, le=1)
    warnings: list[str] = Field(default_factory=list)

    model_config = {"populate_by_name": True}


class ProcessMessageResponse(BaseModel):
    decision_type: DecisionType = Field(alias="decisionType")
    response_message: str = Field(alias="responseMessage")
    intent: IntentType
    confidence: float = Field(ge=0, le=1)
    extracted_fields: list[ExtractedField] = Field(default_factory=list, alias="extractedFields")
    tool_calls: list[ToolCall] = Field(default_factory=list, alias="toolCalls")
    requires_human_review: bool = Field(default=False, alias="requiresHumanReview")

    model_config = {"populate_by_name": True}
