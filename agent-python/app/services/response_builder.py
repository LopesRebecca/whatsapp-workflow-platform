from app.models.enums import DecisionType, IntentType
from app.models.responses import ExtractedField, IntentClassificationResponse
from app.models.tools import ToolCall


class ResponseBuilder:
    def build(
        self,
        intent: IntentClassificationResponse,
        extracted_fields: list[ExtractedField],
        tool_calls: list[ToolCall],
    ) -> tuple[DecisionType, str, bool]:
        if intent.intent == IntentType.HUMAN_REVIEW:
            return (
                DecisionType.REQUEST_HUMAN_REVIEW,
                "Vou encaminhar sua conversa para uma pessoa do atendimento.",
                True,
            )
        if intent.confidence < 0.45:
            return (
                DecisionType.ASK_CLARIFICATION,
                "Nao entendi com seguranca. Voce pode me explicar de outra forma?",
                False,
            )
        if intent.intent == IntentType.UPLOAD_PAYMENT_PROOF:
            return (
                DecisionType.RESPOND,
                "Recebi a informacao de pagamento. "
                "Vou fazer uma analise inicial e enviar para validacao.",
                False,
            )
        if tool_calls:
            return (
                DecisionType.CALL_TOOL,
                "Entendi. Vou seguir com a proxima acao do seu atendimento.",
                False,
            )
        if extracted_fields:
            return (
                DecisionType.RESPOND,
                "Recebi os dados enviados. Vou usar essas informacoes no atendimento.",
                False,
            )
        return (
            DecisionType.RESPOND,
            "Entendi. Como posso ajudar?",
            False,
        )
