# WhatsApp Workflow Platform

Plataforma SaaS multi-tenant para criação de fluxos conversacionais transacionais via WhatsApp. O foco do produto é permitir automações genéricas para inscrição, pagamento, reserva, pré-cadastro, eventos, atendimento e coleta de dados. Trilha de moto é apenas o primeiro template; o core foi estruturado para ser reutilizável em vários segmentos.

## Visão do produto

- Core genérico de workflow conversacional com versionamento de fluxos.
- Multi-tenant desde a fundação.
- Agent Python externo controlado por tools, sem alteração direta de dados críticos.
- Processamento assíncrono preparado para anexos, OCR, pagamentos e notificações.
- Foundation pronta para webhook do WhatsApp, validação PIX, storage de anexos e mensageria.

## Arquitetura

- `WhatsAppWorkflow.Domain`: entidades, enums, value objects e eventos de domínio.
- `WhatsAppWorkflow.Application`: contratos, comandos e handlers com MediatR.
- `WhatsAppWorkflow.Agent.Contracts`: contratos HTTP compartilhados entre backend .NET e Agent Python.
- `WhatsAppWorkflow.Infrastructure`: EF Core, repositórios, providers e stubs de integrações.
- `WhatsAppWorkflow.Api`: API ASP.NET Core com endpoints iniciais.
- `WhatsAppWorkflow.Workers`: workers para processamento assíncrono.
- `WhatsAppWorkflow.SharedKernel`: primitivas compartilhadas do domínio.

O desenho segue Clean Architecture:

- Domain não depende de Infrastructure.
- Application depende de Domain e SharedKernel.
- Infrastructure implementa contratos da Application.
- Api consome Application e Infrastructure.
- O backend .NET permanece como core transacional.
- O Agent Python fica fora da solução e se comunica por contratos e tools HTTP.

## Responsabilidades por runtime

- .NET: tenant, sessão, workflow engine, submissões, pagamentos, regras de domínio, persistência, webhook do WhatsApp, tools internas e publicação de eventos.
- Python Agent: classificação de intenção, extração de campos, decisão conversacional e eventual orquestração de tools autorizadas.

## Fluxo conversacional

`WhatsApp -> .NET API -> ConversationSession -> Workflow Engine -> Agent Python quando necessário -> tools internas do backend -> resposta ao usuário`

Na fase atual a comunicação com o Agent é HTTP via `HttpClient`, com `Agent:BaseUrl` e `Agent:ApiKey`. A evolução planejada é adicionar RabbitMQ para solicitações e callbacks assíncronos sem transferir regras de domínio para o Agent.

## Como rodar localmente

### Pré-requisitos

- .NET 10 SDK
- Docker Desktop

### Subir dependências

```powershell
cd C:\Users\rebecca.lelis_trinks\Desktop\whatsapp-workflow-platform\infra
docker compose up -d postgres redis rabbitmq minio
```

### Rodar a API

```powershell
cd C:\Users\rebecca.lelis_trinks\Desktop\whatsapp-workflow-platform
dotnet run --project src\WhatsAppWorkflow.Api
```

### Rodar os workers

```powershell
cd C:\Users\rebecca.lelis_trinks\Desktop\whatsapp-workflow-platform
dotnet run --project src\WhatsAppWorkflow.Workers
```

### Rodar tudo pelo Compose

```powershell
cd C:\Users\rebecca.lelis_trinks\Desktop\whatsapp-workflow-platform\infra
docker compose up --build
```

### Build e testes

```powershell
cd C:\Users\rebecca.lelis_trinks\Desktop\whatsapp-workflow-platform
dotnet restore WhatsAppWorkflow.sln
dotnet build WhatsAppWorkflow.sln
dotnet test WhatsAppWorkflow.sln
```

## Módulos

- `src/WhatsAppWorkflow.Api`: health check, tenants, flows, webhook, submissions, conversations e preview de intent.
- `src/WhatsAppWorkflow.Application`: comandos iniciais para tenants, flows, execuções, anexos, prova de pagamento e gateway do Agent.
- `src/WhatsAppWorkflow.Agent.Contracts`: requests, responses, enums e tools compartilhadas com o Agent Python.
- `src/WhatsAppWorkflow.Domain`: modelagem genérica para workflow engine, submissões, conversas e pagamentos.
- `src/WhatsAppWorkflow.Infrastructure`: PostgreSQL via EF Core, `AgentHttpGateway`, storage stub para MinIO, mensageria stub para RabbitMQ e sender stub para WhatsApp.
- `src/WhatsAppWorkflow.Workers`: heartbeat workers preparados para OCR, pagamento e notificações.

## Roadmap MVP

- Persistência com migrations e bootstrap de banco.
- Entrada real do webhook do WhatsApp Cloud API.
- Execução completa de fluxo conversacional orientada por step.
- Upload real de anexos para MinIO.
- OCR e análise de comprovantes.
- Regras determinísticas de pagamento e antifraude PIX.
- Auth JWT, RBAC e tenant resolution robusta.
- Observabilidade completa com traces, métricas e dashboards.

## Próximos passos

- Implementar migrations EF Core e versionamento de schema.
- Introduzir autenticação e autorização multi-tenant.
- Adicionar filas RabbitMQ reais para interação assíncrona com o Agent Python.
- Expandir o engine de fluxo com branching, retries e deadlines.
- Criar template inicial do caso de uso de trilha de moto sobre o core genérico.
