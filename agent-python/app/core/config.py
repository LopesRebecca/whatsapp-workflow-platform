from functools import lru_cache

from dotenv import load_dotenv
from pydantic import Field
from pydantic_settings import BaseSettings, SettingsConfigDict

load_dotenv()


class Settings(BaseSettings):
    agent_api_key: str = Field(default="dev-agent-key", alias="AGENT_API_KEY")
    backend_internal_base_url: str = Field(
        default="http://localhost:8080", alias="BACKEND_INTERNAL_BASE_URL"
    )
    backend_internal_api_key: str = Field(
        default="dev-internal-agent-key", alias="BACKEND_INTERNAL_API_KEY"
    )
    openai_api_key: str | None = Field(default=None, alias="OPENAI_API_KEY")
    agent_model: str = Field(default="gpt-4.1-mini", alias="AGENT_MODEL")
    environment: str = Field(default="Development", alias="ENVIRONMENT")

    model_config = SettingsConfigDict(env_file=".env", extra="ignore")


@lru_cache
def get_settings() -> Settings:
    return Settings()
