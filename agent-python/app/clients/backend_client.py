from typing import Any

import httpx

from app.core.config import get_settings


class BackendClient:
    def __init__(self) -> None:
        settings = get_settings()
        self._base_url = settings.backend_internal_base_url.rstrip("/")
        self._headers = {"X-Internal-Agent-Key": settings.backend_internal_api_key}

    async def post_tool(self, tool_name: str, payload: dict[str, Any]) -> dict[str, Any]:
        url = f"{self._base_url}/internal/agent/tools/{tool_name}"
        async with httpx.AsyncClient(timeout=10) as client:
            response = await client.post(url, json=payload, headers=self._headers)
            response.raise_for_status()
            return response.json()

    async def get_submission_status(
        self, tenant_id: str, conversation_id: str
    ) -> dict[str, Any]:
        url = f"{self._base_url}/internal/agent/submissions/status"
        params = {"tenantId": tenant_id, "conversationId": conversation_id}
        async with httpx.AsyncClient(timeout=10) as client:
            response = await client.get(url, params=params, headers=self._headers)
            response.raise_for_status()
            return response.json()
