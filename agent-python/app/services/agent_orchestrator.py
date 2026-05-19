from app.models.requests import (
    FieldExtractionRequest,
    IntentClassificationRequest,
    ProcessMessageRequest,
)
from app.models.responses import ProcessMessageResponse
from app.services.field_extractor import FieldExtractor
from app.services.intent_classifier import IntentClassifier
from app.services.response_builder import ResponseBuilder
from app.services.tool_selector import ToolSelector


class AgentOrchestrator:
    def __init__(self) -> None:
        self._intent_classifier = IntentClassifier()
        self._field_extractor = FieldExtractor()
        self._tool_selector = ToolSelector()
        self._response_builder = ResponseBuilder()

    async def process(self, request: ProcessMessageRequest) -> ProcessMessageResponse:
        intent = await self._intent_classifier.classify(
            IntentClassificationRequest(
                tenantId=request.tenant_id,
                conversationId=request.conversation_id,
                userMessage=request.user_message,
                currentFlowId=request.current_flow_id,
                currentStepKey=request.current_step_key,
                currentStepType=request.current_step_type,
                knownFields=request.known_fields,
                conversationSummary=request.conversation_summary,
                locale=request.locale,
            )
        )
        fields = await self._field_extractor.extract(
            FieldExtractionRequest(
                userMessage=request.user_message,
                currentStepKey=request.current_step_key,
                currentStepType=request.current_step_type,
                knownFields=request.known_fields,
                locale=request.locale,
            )
        )
        tool_calls = self._tool_selector.select(request, intent, fields.extracted_fields)
        decision_type, message, requires_human_review = self._response_builder.build(
            intent,
            fields.extracted_fields,
            tool_calls,
        )
        return ProcessMessageResponse(
            decisionType=decision_type,
            responseMessage=message,
            intent=intent.intent,
            confidence=intent.confidence,
            extractedFields=fields.extracted_fields,
            toolCalls=tool_calls,
            requiresHumanReview=requires_human_review,
        )
