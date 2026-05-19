import re
from decimal import Decimal

from app.models.requests import FieldExtractionRequest
from app.models.responses import ExtractedField, FieldExtractionResponse


class FieldExtractor:
    async def extract(self, request: FieldExtractionRequest) -> FieldExtractionResponse:
        message = request.user_message.strip()
        fields: list[ExtractedField] = []

        email_match = re.search(r"[\w.\-+]+@[\w.\-]+\.\w+", message)
        if email_match:
            fields.append(ExtractedField(name="email", value=email_match.group(0), confidence=0.94))

        phone_match = re.search(r"(?:\+?55\s?)?(?:\(?\d{2}\)?\s?)?\d{4,5}[-\s]?\d{4}", message)
        if phone_match:
            fields.append(
                ExtractedField(
                    name="phoneNumber",
                    value=phone_match.group(0),
                    confidence=0.86,
                )
            )

        cpf_match = re.search(r"\b\d{3}\.?\d{3}\.?\d{3}-?\d{2}\b", message)
        if cpf_match:
            fields.append(ExtractedField(name="document", value=cpf_match.group(0), confidence=0.9))

        amount_match = re.search(r"(?:r\$\s*)?(\d{1,6}(?:[.,]\d{2})?)", message.lower())
        amount_terms = ["r$", "real", "reais", "valor"]
        if amount_match and any(term in message.lower() for term in amount_terms):
            amount = Decimal(amount_match.group(1).replace(",", "."))
            fields.append(ExtractedField(name="amount", value=str(amount), confidence=0.78))

        if request.current_step_key and message:
            field_name = request.current_step_key
            is_unknown_field = field_name not in request.known_fields
            is_not_extracted = all(item.name != field_name for item in fields)
            if is_unknown_field and is_not_extracted:
                fields.append(ExtractedField(name=field_name, value=message, confidence=0.62))

        missing = [
            field
            for field in request.expected_fields
            if field not in request.known_fields and all(item.name != field for item in fields)
        ]
        confidence = max((field.confidence for field in fields), default=0.0)
        return FieldExtractionResponse(
            extractedFields=fields,
            missingFields=missing,
            confidence=confidence,
        )
