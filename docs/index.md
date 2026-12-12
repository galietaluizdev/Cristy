---
tags:
  - cristy
  - revisao
---

# Revisão do Cristy

Página inicial para revisar a documentação e as regras do sistema.

> [!CAUTION]
> **Urgente:** prazo de **01/01/2027** ([BK-02](backlog.md#BK-02)). A nova regra da [RN-11 Data da consulta](regras.md#RN-11%20Data%20da%20consulta) está implementada, validada (etapa 08, com CA-06/07/08 aceitos como parciais pelo dono) e revisada (9.1); **concluída** em 12/12/2026. Hoje é 12/12/2026: faltam **20 dias**.

> [!IMPORTANT]
> O que a documentação descreve é o comportamento **atual**, não requisito. Toda regra está aberta a correção.

## Mapa dos documentos

```mermaid
flowchart TD
  Inicio["Início da revisão"]
  Regras["Regras atuais"]
  Produto["Produto e perguntas"]
  Backlog["Backlog"]
  Interface["Visual e usabilidade"]
  Arquitetura["Arquitetura"]
  Agentes["AGENTS.md"]

  Inicio --> Regras
  Regras --> Produto
  Produto --> Backlog
  Inicio -.->|"consulta"| Interface
  Inicio -.->|"consulta"| Arquitetura
  Inicio -.->|"processo"| Agentes
```

| Documento | Responde |
|---|---|
| [Regras atuais](regras.md) | O que o sistema aplica hoje e onde |
| [Produto](product.md) | Para onde vai e o que falta decidir |
| [Backlog](backlog.md) | O que está errado ou pendente |
| [Visual e usabilidade](ui.md) | Como são as telas |
| [Arquitetura](architecture.md) | Como é construído |
| [AGENTS.md](../AGENTS.md) | Como se trabalha no projeto |
| [Personas](personas/README.md) | Que perfil cada etapa SDD adota |
| [Prompts por etapa](prompts-CP-001-por-etapas.md) | Referência de como pedir cada etapa (exemplo de outro projeto) |
| [README](../README.md) | Como instalar e rodar |

## Ordem sugerida de leitura

1. [RN-11 Data da consulta](regras.md#RN-11%20Data%20da%20consulta), por causa do prazo.
2. [Regras atuais](regras.md#Painel), marcando as decisões.
3. [Perguntas em aberto](product.md#Perguntas%20em%20aberto).
4. [Backlog](backlog.md), para conferir fases e prioridades e agrupar o que é relacionado.
5. [Visual e usabilidade](ui.md) e [Arquitetura](architecture.md), quando precisar de contexto.

## Roteiro de fases

```mermaid
flowchart LR
  A["A: documentação base"] --> B["B: defeitos"] --> C["C: segurança"] --> D["D: IA"] --> E["Depois: aprimoramentos"]
```

| Fase | Itens | Atenção |
|---|---|---|
| [A](backlog.md#Fase%20A,%20documentação%20base) | BK-07, BK-31 | ✅ resolvidos; falta sua revisão |
| [B](backlog.md#Fase%20B,%20defeitos) | 21 defeitos e lacunas | 🟠 inclui BK-02, com prazo ⏰ |
| [C](backlog.md#Fase%20C,%20segurança) | BK-01, BK-05, BK-06 | 🔴 sem autenticação |
| [D](backlog.md#Fase%20D,%20IA) | BK-17, BK-18 | 🟡 planejado |
| [Depois](backlog.md#Depois,%20outros%20aprimoramentos) | 8 itens | 🟡 🟢 |

## Checklist de revisão

**Prazo**

- [x] Decidir a regra de data da consulta ([RN-11](regras.md#RN-11%20Data%20da%20consulta))
- [x] Pedir a correção do BK-02 antes de 01/01/2027
- [ ] Validar e entregar a correção ([CT-001](demandas/CT-001-datas-da-consulta/07-execucao.md))

**Regras**

- [ ] Revisar [Paciente](regras.md#Paciente), RN-01 a RN-04
- [ ] Revisar [Dentista](regras.md#Dentista), RN-05 a RN-10
- [ ] Revisar [Consulta](regras.md#Consulta), RN-11 a RN-18
- [ ] Revisar [Gerais](regras.md#Gerais), RN-19 a RN-31

**Produto e backlog**

- [ ] Responder as [perguntas em aberto](product.md#Perguntas%20em%20aberto)
- [ ] Conferir fases e prioridades do [backlog](backlog.md)
- [ ] Montar histórias, agrupando itens BK relacionados em uma demanda
- [x] Definir o padrão de ID das demandas (`CT-NNN-problema-a-resolver`)

**Documentos**

- [ ] Conferir [produto](product.md): visão, glossário e jornadas
- [ ] Conferir [visual e usabilidade](ui.md), inclusive as propostas
- [ ] Conferir [arquitetura](architecture.md)

> [!NOTE]
> Já decidido: o [critério de pronto](../AGENTS.md#Critério%20de%20pronto) está aprovado.
