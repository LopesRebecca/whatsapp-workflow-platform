from fastapi import APIRouter, Depends

from app.core.security import validate_agent_api_key
from app.models.requests import ProcessMessageRequest
from app.models.responses import ProcessMessageResponse
from app.services.agent_orchestrator import AgentOrchestrator

router = APIRouter(dependencies=[Depends(validate_agent_api_key)])


@router.post("/process", response_model=ProcessMessageResponse)
async def process_message(request: ProcessMessageRequest) -> ProcessMessageResponse:
    return await AgentOrchestrator().process(request)
