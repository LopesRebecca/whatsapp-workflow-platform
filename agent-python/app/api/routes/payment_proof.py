from fastapi import APIRouter, Depends

from app.core.security import validate_agent_api_key
from app.models.requests import PaymentProofAnalysisRequest
from app.models.responses import PaymentProofAnalysisResponse
from app.services.payment_proof_analyzer import PaymentProofAnalyzer

router = APIRouter(dependencies=[Depends(validate_agent_api_key)])


@router.post("/analyze", response_model=PaymentProofAnalysisResponse)
async def analyze_payment_proof(
    request: PaymentProofAnalysisRequest,
) -> PaymentProofAnalysisResponse:
    return await PaymentProofAnalyzer().analyze(request)
