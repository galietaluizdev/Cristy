# CLAUDE.md — Cristy

@AGENTS.md

## Orquestração SDD

Spec Driven Development em 10 etapas. Os documentos ficam em `docs/demandas/<ID>/`.

O modelo principal (Opus) só orquestra: delega, confere o retorno e fala comigo. Quem produz os documentos e o código são os subagentes `sdd-*`, em Sonnet ou Haiku.

| Etapa | Documento | Subagente | Modelo | Persona | Lê |
|---|---|---|---|---|---|
| 01 | entendimento | `sdd-refinador` | Sonnet | `po` | história recebida |
| 02 | história rica | `sdd-refinador` | Sonnet | `po` | 01 e história recebida |
| 03 | critérios de aceite | `sdd-refinador` | Sonnet | `po` | 02 (01 só para rastrear decisões) |
| 04 | exploração do repositório | `sdd-explorador` | Haiku | `tech-lead` | 01, 03 |
| 05 | análise de impacto | `sdd-arquiteto` | Sonnet | `tech-lead` | 02, 03, 04 e código afetado |
| 06 | plano | `sdd-arquiteto` | Sonnet | `tech-lead` | 02 a 05 |
| 07 | execução (implementação) | `sdd-executor` | Sonnet | `aspnet-core` ou `react` | 03, 06 |
| 07 | execução (revisão do passo) | `sdd-arquiteto`, outro agente | Sonnet | `tech-lead` | 03, 06, diff, evidências |
| 08 | validação | `sdd-validador` | Sonnet | `qa` | 03, 06, 07, diff, evidências |
| 09 | review e testes | `sdd-revisor` | Sonnet | `qa` | diff, 03, 04, 08 |
| 10 | entrega | `sdd-entregador` | Sonnet | `tech-lead` | 02, 03, 06 a 09, diff |

As personas ficam em [`docs/personas/`](docs/personas/README.md); `aspnet-core` e `react` apoiam a implementação e `pm` só entra sob pedido.

Regras do orquestrador:

- Uma etapa por vez, na ordem, sempre neste ciclo: etapa → eu reviso → eu respondo → ajuste, se necessário → commit separado da etapa → próxima. Na 07, o ciclo vale para cada passo do plano, depois da revisão.
- Indicar a cada subagente a persona a ler. A persona não amplia permissões.
- Passar a cada subagente a raiz do projeto, o ID da demanda e a etapa. Não colar o conteúdo de outras etapas no pedido.
- O revisor da 09 nunca é o executor da 07: sempre um agente novo, sem retomar o anterior.
