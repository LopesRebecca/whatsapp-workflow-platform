from fastapi import APIRouter, Depends

from app.core.security import validate_agent_api_key
from app.models.requests import FieldExtractionRequest
from app.models.responses import FieldExtractionResponse
from app.services.field_extractor import FieldExtractor

router = APIRouter(dependencies=[Depends(validate_agent_api_key)])


@router.post("/extract", response_model=FieldExtractionResponse)
async def extract_fields(request: FieldExtractionRequest) -> FieldExtractionResponse:
    return await FieldExtractor().extract(request)
