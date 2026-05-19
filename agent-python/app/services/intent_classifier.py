from app.clients.llm_client import LlmClient
from app.models.enums import IntentType
from app.models.requests import IntentClassificationRequest
from app.models.responses import IntentClassificationResponse
from app.prompts.intent_prompt import INTENT_PROMPT
from app.prompts.system_prompt import SYSTEM_PROMPT


class IntentClassifier:
    def __init__(self, llm_client: LlmClient | None = None) -> None:
        self._llm_client = llm_client or LlmClient()

    async def classify(
        self, request: IntentClassificationRequest
    ) -> IntentClassificationResponse:
        fallback = self._classify_with_rules(request.user_message, request.current_flow_id)
        prompt = (
            f"{INTENT_PROMPT}\n\n"
            f"Mensagem: {request.user_message}\n"
            f"Fluxo atual: {request.current_flow_id}\n"
            f"Etapa atual: {request.current_step_key}\n"
            f"Tipo da etapa: {request.current_step_type}\n"
            f"Campos conhecidos: {request.known_fields}\n"
            f"Resumo: {request.conversation_summary}"
        )
        data = await self._llm_client.complete_json(
            SYSTEM_PROMPT,
            prompt,
            fallback=fallback.model_dump(mode="json"),
        )
        return IntentClassificationResponse(
            intent=IntentType(data.get("intent", fallback.intent)),
            confidence=float(data.get("confidence", fallback.confidence)),
            reasoning=data.get("reasoning", fallback.reasoning),
        )

    def _classify_with_rules(
        self, message: str, current_flow_id: str | None
    ) -> IntentClassificationResponse:
        normalized = message.lower().strip()
        if any(term in normalized for term in ["comprovante", "pix", "paguei", "pagamento"]):
            return IntentClassificationResponse(
                intent=IntentType.UPLOAD_PAYMENT_PROOF,
                confidence=0.86,
                reasoning="Mensagem menciona comprovante, Pix ou pagamento.",
            )
        if any(term in normalized for term in ["status", "andamento", "situacao", "situação"]):
            return IntentClassificationResponse(
                intent=IntentType.ASK_STATUS,
                confidence=0.82,
                reasoning="Mensagem pergunta sobre andamento ou status.",
            )
        if any(term in normalized for term in ["cancelar", "desistir", "parar"]):
            return IntentClassificationResponse(
                intent=IntentType.CANCEL_FLOW,
                confidence=0.8,
                reasoning="Mensagem indica cancelamento.",
            )
        if any(term in normalized for term in ["humano", "atendente", "suporte"]):
            return IntentClassificationResponse(
                intent=IntentType.HUMAN_REVIEW,
                confidence=0.84,
                reasoning="Usuario pediu atendimento humano.",
            )
        if any(term in normalized for term in ["alterar", "corrigir", "mudar", "trocar"]):
            return IntentClassificationResponse(
                intent=IntentType.UPDATE_FIELD,
                confidence=0.72,
                reasoning="Mensagem sugere atualizacao de dados.",
            )
        if current_flow_id:
            return IntentClassificationResponse(
                intent=IntentType.ANSWER_CURRENT_STEP,
                confidence=0.68,
                reasoning="Existe fluxo ativo; mensagem tratada como resposta da etapa atual.",
            )
        if normalized:
            return IntentClassificationResponse(
                intent=IntentType.START_FLOW,
                confidence=0.58,
                reasoning="Sem fluxo ativo; mensagem pode iniciar um fluxo.",
            )
        return IntentClassificationResponse(
            intent=IntentType.UNKNOWN,
            confidence=0.2,
            reasoning="Mensagem vazia ou insuficiente.",
        )
