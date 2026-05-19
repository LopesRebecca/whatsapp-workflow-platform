from fastapi import Header, HTTPException, status

from app.core.config import get_settings


async def validate_agent_api_key(
    x_agent_api_key: str | None = Header(default=None, alias="X-Agent-Api-Key"),
) -> None:
    settings = get_settings()
    if not x_agent_api_key or x_agent_api_key != settings.agent_api_key:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Invalid or missing agent API key.",
        )
