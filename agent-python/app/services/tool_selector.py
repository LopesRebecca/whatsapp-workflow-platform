from app.models.enums import IntentType, ToolName
from app.models.requests import ProcessMessageRequest
from app.models.responses import ExtractedField, IntentClassificationResponse
from app.models.tools import ToolCall


class ToolSelector:
    def select(
        self,
        request: ProcessMessageRequest,
        intent: IntentClassificationResponse,
        extracted_fields: list[ExtractedField],
    ) -> list[ToolCall]:
        base_args = {
            "tenantId": request.tenant_id,
            "conversationId": request.conversation_id,
            "phoneNumber": request.phone_number,
        }
        if intent.intent == IntentType.START_FLOW:
            return [
                ToolCall(
                    name=ToolName.START_FLOW,
                    arguments={**base_args, "message": request.user_message},
                )
            ]
        if intent.intent == IntentType.ANSWER_CURRENT_STEP:
            return [
                ToolCall(
                    name=ToolName.ADVANCE_FLOW,
                    arguments={
                        **base_args,
                        "fields": [field.model_dump() for field in extracted_fields],
                    },
                )
            ]
        if intent.intent == IntentType.UPDATE_FIELD:
            return [
                ToolCall(
                    name=ToolName.UPDATE_FIELD,
                    arguments={
                        **base_args,
                        "fields": [field.model_dump() for field in extracted_fields],
                    },
                )
            ]
        if intent.intent == IntentType.ASK_STATUS:
            return [ToolCall(name=ToolName.GET_SUBMISSION_STATUS, arguments=base_args)]
        if intent.intent == IntentType.HUMAN_REVIEW:
            return [
                ToolCall(
                    name=ToolName.REQUEST_HUMAN_REVIEW,
                    arguments={**base_args, "reason": "User requested human review."},
                )
            ]
        return []
