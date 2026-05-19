from fastapi import APIRouter, Depends

from app.core.security import validate_agent_api_key
from app.models.requests import IntentClassificationRequest
from app.models.responses import IntentClassificationResponse
from app.services.intent_classifier import IntentClassifier

router = APIRouter(dependencies=[Depends(validate_agent_api_key)])


@router.post("/classify", response_model=IntentClassificationResponse)
async def classify_intent(request: IntentClassificationRequest) -> IntentClassificationResponse:
    return await IntentClassifier().classify(request)
