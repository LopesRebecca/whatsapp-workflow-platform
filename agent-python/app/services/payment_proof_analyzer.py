import re
from datetime import date
from decimal import Decimal

from app.models.requests import PaymentProofAnalysisRequest
from app.models.responses import PaymentProofAnalysisResponse


class PaymentProofAnalyzer:
    async def analyze(
        self, request: PaymentProofAnalysisRequest
    ) -> PaymentProofAnalysisResponse:
        text = request.extracted_text or ""
        warnings = [
            "OCR real ainda nao implementado; analise preliminar baseada em texto recebido."
        ]
        if request.attachment_url and not text:
            warnings.append("Anexo recebido, mas sem texto extraido para analise.")

        amount = self._extract_amount(text)
        transaction_date = self._extract_date(text)
        receiver_name = self._extract_receiver(text)
        pix_key = self._extract_pix_key(text)
        end_to_end_id = self._extract_end_to_end_id(text)
        present = [amount, transaction_date, receiver_name, pix_key, end_to_end_id]
        confidence = min(0.85, 0.15 + 0.14 * sum(value is not None for value in present))

        return PaymentProofAnalysisResponse(
            amount=amount,
            transactionDate=transaction_date,
            receiverName=receiver_name,
            pixKey=pix_key,
            endToEndId=end_to_end_id,
            confidence=confidence,
            warnings=warnings,
        )

    def _extract_amount(self, text: str) -> Decimal | None:
        match = re.search(r"(?:r\$\s*)?(\d{1,9}(?:[.,]\d{2}))", text.lower())
        return Decimal(match.group(1).replace(",", ".")) if match else None

    def _extract_date(self, text: str) -> date | None:
        match = re.search(r"\b(\d{2})/(\d{2})/(\d{4})\b", text)
        if not match:
            return None
        day, month, year = map(int, match.groups())
        try:
            return date(year, month, day)
        except ValueError:
            return None

    def _extract_receiver(self, text: str) -> str | None:
        match = re.search(
            r"(?:recebedor|favorecido|destinatario|destinatário):?\s*([A-Za-zÀ-ÿ\s]{3,80})",
            text,
            re.IGNORECASE,
        )
        return match.group(1).strip() if match else None

    def _extract_pix_key(self, text: str) -> str | None:
        match = re.search(r"(?:chave pix|pix):?\s*([^\n\r]{5,120})", text, re.IGNORECASE)
        return match.group(1).strip() if match else None

    def _extract_end_to_end_id(self, text: str) -> str | None:
        match = re.search(r"\b(E\d{20,40}|[A-Z0-9]{25,40})\b", text)
        return match.group(1) if match else None
