# Architecture

## Visão geral

O backend foi estruturado como monorepo modular com Clean Architecture:

- `Api`: borda HTTP e webhook.
- `Application`: orquestração de casos de uso.
- `Domain`: modelo de negócio e regras centrais.
- `Infrastructure`: persistência, providers e integrações externas.
- `Agent`: inteligência controlada e separada.
- `Workers`: processamento assíncrono e integração reativa.
- `SharedKernel`: blocos compartilhados.

## Princípios

- Domínio sem dependência de infraestrutura.
- Contratos externos definidos em `Application`.
- Infraestrutura apenas implementa portas.
- Multi-tenant embutido nos aggregates e providers.
- Eventos prontos para integração com RabbitMQ.
- Agent sem permissão para alterar registros críticos diretamente.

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

## Fluxos principais da fase 1

### Gestão de tenant e flow

- criação de tenant,
- criação de flow com primeira versão draft,
- publicação de versão de flow.

### Conversa e submissão

- recebimento de webhook do WhatsApp,
- criação e consulta de sessão de conversa,
- start e avanço inicial de execução de flow.

### Pagamentos

- registro de anexo,
- análise stub de comprovante,
- validação determinística básica de PIX.

## Infraestrutura

- PostgreSQL preparado via EF Core.
- Redis previsto para cache e state distribution.
- RabbitMQ previsto para integração assíncrona.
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
