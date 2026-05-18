# Architecture

## Visão geral

O backend foi estruturado como core transacional .NET com um Agent Python externo:

- `Api`: borda HTTP, webhook do WhatsApp e endpoints internos para tools.
- `Application`: orquestração de casos de uso e portas de integração.
- `Domain`: modelo de negócio e regras centrais.
- `Infrastructure`: persistência, providers e integrações externas.
- `Agent.Contracts`: contratos compartilhados entre .NET e Python.
- `Workers`: processamento assíncrono e integração reativa.
- `SharedKernel`: primitivas e eventos compartilhados.

## Diagrama macro

```text
WhatsApp Cloud API
        |
        v
   ASP.NET Core API
        |
        v
ConversationSession / Workflow Engine / Domain Rules
        |
        +--> Agent HTTP Gateway --> Python Agent Service
        |                              |
        |                              v
        |                       Tool decisions
        |                              |
        +<-- Internal tool endpoints --+
        |
        +--> PostgreSQL / MinIO / RabbitMQ / WhatsApp integrations
```

## Princípios

- Domínio sem dependência de infraestrutura.
- Contratos externos definidos em portas da `Application` e DTOs em `Agent.Contracts`.
- Infraestrutura apenas implementa portas.
- Multi-tenant embutido nos aggregates e providers.
- Eventos prontos para integração com RabbitMQ.
- .NET concentra workflow, persistência e invariantes transacionais.
- Python concentra inteligência conversacional.
- Agent sem permissão para alterar registros críticos diretamente; ele só usa contratos e tools autorizadas.

## Modelo inicial

### Aggregates e entidades

- `Tenant`
- `Flow`
- `FlowVersion`
- `FlowStep`
- `FlowExecution`
- `Submission`
- `SubmissionField`
- `ConversationSession`
- `Attachment`
- `Payment`
- `PaymentValidation`
- `AgentInteraction`

### Value Objects

- `TenantId`
- `FlowId`
- `SubmissionId`
- `PhoneNumber`
- `Money`
- `PixTransactionId`

### Eventos iniciais

- `FlowExecutionStartedEvent`
- `FlowStepAnsweredEvent`
- `SubmissionCompletedEvent`
- `AttachmentReceivedEvent`
- `PaymentProofReceivedEvent`
- `PaymentValidationCompletedEvent`
- `AgentInteractionRequestedEvent`
- `AgentInteractionCompletedEvent`

## Fluxos principais da fase 1

### Gestão de tenant e flow

- criação de tenant,
- criação de flow com primeira versão draft,
- publicação de versão de flow.

### Conversa e submissão

- recebimento de webhook do WhatsApp,
- criação e consulta de sessão de conversa,
- start e avanço inicial de execução de flow,
- chamada HTTP inicial ao Agent Python,
- execução de tools internas protegidas por `X-Internal-Agent-Key`.

### Pagamentos

- registro de anexo,
- análise stub de comprovante,
- validação determinística básica de PIX.

## Infraestrutura

- PostgreSQL preparado via EF Core.
- Redis previsto para cache e state distribution.
- RabbitMQ previsto para evolução da integração assíncrona entre core .NET e Agent Python.
- MinIO previsto para storage de anexos.
- OpenTelemetry configurado de forma básica.
- Serilog configurado para saída em console.

## Débitos técnicos planejados

- migrations e bootstrap de banco,
- autenticação/autorização JWT,
- fila real para eventos,
- integração real com WhatsApp Cloud API,
- storage real em MinIO,
- OCR e antifraude mais robustos.
