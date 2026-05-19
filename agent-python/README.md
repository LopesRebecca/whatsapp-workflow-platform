# Agent Python

Servico FastAPI responsavel pela inteligencia conversacional da plataforma de workflows via WhatsApp.

## Responsabilidades

- Classificar intencoes de mensagens.
- Extrair campos de texto livre.
- Orquestrar decisoes simples de tools.
- Fazer analise inicial de comprovantes Pix em modo stub.
- Preparar chamadas internas para o backend .NET.

O Agent nao acessa banco, nao aprova pagamentos, nao altera status financeiro e nao executa regras criticas. Essas responsabilidades continuam no backend .NET.

## Como rodar localmente

```bash
cd agent-python
python -m venv .venv
.venv\Scripts\activate
pip install -e ".[dev]"
uvicorn app.main:app --reload --port 8000
```

Health check:

```bash
curl http://localhost:8000/health
```

## Variaveis de ambiente

Copie `.env.example` para `.env` e ajuste conforme necessario.

- `AGENT_API_KEY`: chave exigida no header `X-Agent-Api-Key`.
- `BACKEND_INTERNAL_BASE_URL`: URL interna do backend .NET.
- `BACKEND_INTERNAL_API_KEY`: chave enviada ao backend no header `X-Internal-Agent-Key`.
- `OPENAI_API_KEY`: chave da OpenAI, opcional no MVP.
- `AGENT_MODEL`: modelo usado pelo Agent quando LLM estiver habilitado.
- `ENVIRONMENT`: ambiente de execucao.

## Endpoints

- `GET /health`
- `POST /api/agent/messages/process`
- `POST /api/agent/intent/classify`
- `POST /api/agent/fields/extract`
- `POST /api/agent/payment-proof/analyze`

Todos os endpoints de `/api/agent/*` exigem o header:

```text
X-Agent-Api-Key: dev-agent-key
```

## Relacao com backend .NET

O backend .NET permanece dono de tenants, workflows, submissions, conversas, pagamentos, antifraude, persistencia, WhatsApp webhook e dashboard. O Agent apenas sugere decisoes, extrai dados e prepara chamadas de tools para endpoints internos do backend usando:

```text
X-Internal-Agent-Key: dev-internal-agent-key
```

Tools previstas no MVP:

- `StartFlow`
- `AdvanceFlow`
- `UpdateField`
- `GetSubmissionStatus`
- `RequestHumanReview`

Se os endpoints internos ainda nao existirem, o executor retorna um stub explicito.
