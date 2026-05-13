# Development Plan

## Fase 1

- Estruturar monorepo e solution.
- Definir módulos centrais.
- Modelar domínio inicial multi-tenant.
- Criar portas de aplicação.
- Implementar handlers iniciais.
- Disponibilizar API com health check e endpoints base.
- Preparar docker compose com dependências principais.
- Adicionar CI básico.
- Produzir documentação inicial.

## Fase 2

- Implementar migrations EF Core.
- Finalizar engine de execução de fluxo.
- Conectar webhook real do WhatsApp.
- Persistir anexos em MinIO.
- Introduzir filas reais no RabbitMQ.
- Orquestrar workers por eventos.

## Fase 3

- Implementar OCR e classificador de comprovantes.
- Ampliar validação PIX e antifraude.
- Criar templates de fluxo por vertical.
- Introduzir auth JWT e tenancy middleware.
- Expandir observabilidade.

## Fase 4

- Painel administrativo e gestão operacional.
- Estratégias comerciais multi-template.
- Auditoria detalhada.
- SLA, retries e dead-letter flows.
