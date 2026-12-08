# CLAUDE.md — Cristy

@AGENTS.md

## Orquestração SDD

Spec Driven Development em 10 etapas. Os documentos ficam em `docs/demandas/<ID>/`.

O modelo principal (Opus) só orquestra: delega, confere o retorno e fala comigo. Quem produz os documentos e o código são os subagentes `sdd-*`, em Sonnet ou Haiku.

| Etapa | Documento | Subagente | Modelo | Lê |
|---|---|---|---|---|
| 01–03 | entendimento, história rica, critérios de aceite | `sdd-refinador` | Sonnet | história recebida e etapas anteriores |
| 04 | exploração do repositório | `sdd-explorador` | Haiku | 01, 03 |
| 05–06 | análise de impacto, plano | `sdd-arquiteto` | Sonnet | 05: 02, 03, 04 · 06: 03, 05 |
| 07 | execução | `sdd-executor` | Sonnet | 03, 06 |
| 08 | validação | `sdd-validador` | Sonnet | 03, 06, 07, evidências |
| 09 | review e testes | `sdd-revisor` | Sonnet | 03, 06, 08, diff |
| 10 | entrega | `sdd-entregador` | Sonnet | 03, 07, 08, 09 |

Regras do orquestrador:

- Uma etapa por vez, na ordem. Parar e pedir meu OK depois da 03 e da 06, e sempre que houver decisão pendente.
- Passar a cada subagente a raiz do projeto, o ID da demanda e a etapa. Não colar o conteúdo de outras etapas no pedido.
- O revisor da 09 nunca é o executor da 07: sempre um agente novo, sem retomar o anterior.
