import pytest

from app.models.requests import FieldExtractionRequest
from app.services.field_extractor import FieldExtractor


@pytest.mark.asyncio
async def test_extracts_email_and_document() -> None:
    extractor = FieldExtractor()

    result = await extractor.extract(
        FieldExtractionRequest(
            userMessage="Meu email e teste@example.com e CPF 123.456.789-00"
        )
    )

    names = {field.name for field in result.extracted_fields}
    assert "email" in names
    assert "document" in names


@pytest.mark.asyncio
async def test_extracts_current_step_value() -> None:
    extractor = FieldExtractor()

    result = await extractor.extract(
        FieldExtractionRequest(userMessage="Rebecca Lopes", currentStepKey="fullName")
    )

    assert result.extracted_fields[0].name == "fullName"
