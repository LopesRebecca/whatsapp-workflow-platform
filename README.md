# WhatsApp Workflow Platform

Plataforma SaaS multi-tenant para criação de fluxos conversacionais transacionais via WhatsApp. O foco do produto é permitir automações genéricas para inscrição, pagamento, reserva, pré-cadastro, eventos, atendimento e coleta de dados. Trilha de moto é apenas o primeiro template; o core foi estruturado para ser reutilizável em vários segmentos.

## Visão do produto

- Core genérico de workflow conversacional com versionamento de fluxos.
- Multi-tenant desde a fundação.
- Camada de agent controlada por tools, sem alteração direta de dados críticos.
- Processamento assíncrono preparado para anexos, OCR, pagamentos e notificações.
- Foundation pronta para webhook do WhatsApp, validação PIX, storage de anexos e mensageria.

## Arquitetura

- `WhatsAppWorkflow.Domain`: entidades, enums, value objects e eventos de domínio.
- `WhatsAppWorkflow.Application`: contratos, comandos e handlers com MediatR.
- `WhatsAppWorkflow.Infrastructure`: EF Core, repositórios, providers e stubs de integrações.
- `WhatsAppWorkflow.Api`: API ASP.NET Core com endpoints iniciais.
- `WhatsAppWorkflow.Agent`: orquestração controlada do agent.
- `WhatsAppWorkflow.Workers`: workers para processamento assíncrono.
- `WhatsAppWorkflow.SharedKernel`: primitivas compartilhadas do domínio.

O desenho segue Clean Architecture:

- Domain não depende de Infrastructure.
- Application depende de Domain e SharedKernel.
- Infrastructure implementa contratos da Application.
- Api consome Application e Infrastructure.
- Agent fica isolado no monorepo e é injetado via Infrastructure.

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
- `src/WhatsAppWorkflow.Application`: comandos iniciais para tenants, flows, execuções, anexos e prova de pagamento.
- `src/WhatsAppWorkflow.Domain`: modelagem genérica para workflow engine, submissões, conversas e pagamentos.
- `src/WhatsAppWorkflow.Infrastructure`: PostgreSQL via EF Core, storage stub para MinIO, mensageria stub para RabbitMQ e sender stub para WhatsApp.
- `src/WhatsAppWorkflow.Agent`: classificação inicial de intenção com tools seguras.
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
- Adicionar contratos e filas reais para worker orchestration.
- Expandir o engine de fluxo com branching, retries e deadlines.
- Criar template inicial do caso de uso de trilha de moto sobre o core genérico.
