import json
import logging
from typing import Any

from app.core.config import get_settings

logger = logging.getLogger(__name__)


class LlmClient:
    async def complete_json(
        self,
        system_prompt: str,
        user_prompt: str,
        fallback: dict[str, Any],
    ) -> dict[str, Any]:
        settings = get_settings()
        if not settings.openai_api_key:
            return fallback

        try:
            from openai import AsyncOpenAI

            client = AsyncOpenAI(api_key=settings.openai_api_key)
            response = await client.chat.completions.create(
                model=settings.agent_model,
                messages=[
                    {"role": "system", "content": system_prompt},
                    {"role": "user", "content": user_prompt},
                ],
                response_format={"type": "json_object"},
                temperature=0.1,
            )
            content = response.choices[0].message.content or "{}"
            return json.loads(content)
        except Exception as exc:  # pragma: no cover - defensive fallback
            logger.warning("llm_completion_failed", exc_info=exc)
            return fallback
