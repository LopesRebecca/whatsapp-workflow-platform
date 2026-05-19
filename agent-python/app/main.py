from fastapi import FastAPI

from app.api.routes import fields, health, intent, messages, payment_proof
from app.core.logging import configure_logging

configure_logging()

app = FastAPI(
    title="WhatsApp Workflow Agent",
    version="0.1.0",
    description="Python agent service for conversational intelligence and tool orchestration.",
)

app.include_router(health.router)
app.include_router(messages.router, prefix="/api/agent/messages", tags=["messages"])
app.include_router(intent.router, prefix="/api/agent/intent", tags=["intent"])
app.include_router(fields.router, prefix="/api/agent/fields", tags=["fields"])
app.include_router(payment_proof.router, prefix="/api/agent/payment-proof", tags=["payment-proof"])
