import pytest

from app.models.enums import IntentType
from app.models.requests import IntentClassificationRequest
from app.services.intent_classifier import IntentClassifier


@pytest.mark.asyncio
async def test_classifies_payment_proof_message() -> None:
    classifier = IntentClassifier()

    result = await classifier.classify(
        IntentClassificationRequest(userMessage="Paguei via Pix, segue comprovante")
    )

    assert result.intent == IntentType.UPLOAD_PAYMENT_PROOF
    assert result.confidence >= 0.8


@pytest.mark.asyncio
async def test_classifies_current_step_answer_when_flow_is_active() -> None:
    classifier = IntentClassifier()

    result = await classifier.classify(
        IntentClassificationRequest(userMessage="Meu nome e Rebecca", currentFlowId="flow-1")
    )

    assert result.intent == IntentType.ANSWER_CURRENT_STEP
