import logging

import httpx

from app.clients.backend_client import BackendClient
from app.models.tools import ToolCall, ToolResult

logger = logging.getLogger(__name__)


class ToolExecutor:
    def __init__(self, backend_client: BackendClient | None = None) -> None:
        self._backend_client = backend_client or BackendClient()

    async def execute(self, tool_call: ToolCall) -> ToolResult:
        try:
            data = await self._backend_client.post_tool(
                tool_call.name.value,
                tool_call.arguments,
            )
            return ToolResult(name=tool_call.name, success=True, data=data)
        except (httpx.HTTPError, RuntimeError) as exc:
            logger.info("tool_backend_not_ready", extra={"tool": tool_call.name.value})
            return ToolResult(
                name=tool_call.name,
                success=False,
                data={"stub": True, "arguments": tool_call.arguments},
                warning=f"Backend endpoint for {tool_call.name.value} is not ready: {exc}",
            )
