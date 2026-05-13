# Product Vision

## Objetivo

Construir uma plataforma SaaS genérica para fluxos conversacionais transacionais via WhatsApp. O produto deve resolver jornadas estruturadas de coleta de dados e validação operacional, sem se limitar a um único vertical.

## Problema

Muitas operações via WhatsApp ainda são conduzidas manualmente, com baixa rastreabilidade, baixa padronização e pouca automação. Isso gera gargalos em:

- inscrições e onboarding,
- pagamentos e validação de comprovantes,
- reservas e confirmação de presença,
- coleta de dados e pré-cadastros,
- atendimento operacional com handoff humano.

## Proposta

Entregar um core configurável de workflows conversacionais que permita:

- criação e versionamento de fluxos,
- execução multi-tenant,
- tratamento de anexos,
- orquestração com agent controlado por tools,
- serviços determinísticos para pagamento e validação.

## Direcionadores de produto

- Multi-tenant desde o primeiro commit.
- Template de negócio separado do core.
- Dados críticos sempre governados por regras determinísticas.
- Agent restrito a operações seguras e observáveis.
- Arquitetura preparada para mensageria e processamento assíncrono.

## Primeiros casos de uso

- Trilha de moto.
- Inscrições para eventos.
- Pré-cadastro com documentos.
- Pagamento com upload de comprovante PIX.
- Atendimento com handoff para operador humano.
