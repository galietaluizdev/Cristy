# 01 — Entendimento · CT-001 Datas da consulta

> 08/12/2026 · Prioridade alta, prazo **01/01/2027** · BK-02, BK-10 e, do BK-26, só o texto de ajuda da data

**Recorte:** [história](CT001-datas-da-consulta.md) (H) e decisões do dono (D); o código não foi consultado.

---

## Problema e valor

O dentista precisa registrar e corrigir consultas com o dia do atendimento e ver essa mesma data em todas as telas, para manter correto o histórico do paciente. Hoje as regras divergem entre API, cadastro e edição. A partir de 01/01/2027, a API passa a recusar a gravação de consultas de 2026.

## Regras e fluxo

No cadastro ou ao alterar a data, ela deve estar entre o mesmo dia e mês de 5 anos atrás e hoje, com os extremos (RN01). Na edição, a data original com mais de 5 anos pode ser mantida para corrigir a descrição (RN02). Data futura é erro: as consultas já gravadas continuam visíveis, sem alteração automática, e só são salvas com data dentro do intervalo (RN03). Cadastro, edição e API aplicam a mesma regra, com o mesmo texto de ajuda (RN04). Lista, detalhe e edição exibem a data informada (RN05). Em 29/02, o limite é 28/02 de 5 anos atrás, na tela e na API.

## Critérios da história

Salvo indicação, hoje é 08/12/2026.

| CA | Resultado esperado |
|---|---|
| 01 | Cadastro salva 08/12/2026 e 08/12/2021 |
| 02 | Tela e API recusam 09/12/2026 e 07/12/2021; nada é criado |
| 03 | Em 04/01/2027, consulta de 28/12/2026 permite mudar só a descrição |
| 04 | Consulta de 10/03/2025 aceita a data 12/03/2025 e nova descrição |
| 05 | Consulta de 10/03/2020 permite mudar só a descrição |
| 06 | Tela e API recusam mudá-la para 11/03/2020 |
| 07 | Consulta de 15/01/2027 aparece na lista e no detalhe; mudar só a descrição é recusado (tela e API); com 08/12/2026, salva |
| 08 | Cadastro e edição têm o mesmo texto de ajuda; some "Insira data de nascimento do dentista" |
| 09 | No horário de Brasília, 01/12/2026 aparece igual na lista, no detalhe e na edição |

CA05 a CA07 usam banco de teste, sem alterar dados reais.

## Fatos e hipóteses

| Fato sobre a situação atual | Fonte |
|---|---|
| A API aceita só o ano vigente ou posterior | H |
| O cadastro aceita qualquer data, e sua validação própria não funciona | H |
| A edição aceita de um ano atrás até hoje | H |

- **Hipótese:** o detalhe pode exibir um dia antes (H; não reproduzido).
- **Hipótese:** a exclusão de consulta não muda, pois H não a menciona.

## Decisões do dono (08/12/2026)

| ID  | Decisão                                                                                                                                                 |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| D1  | No cadastro, apenas a data inválida passa a barrar o envio. O limite de descrição (menos de 1000) continua como hoje e fica para a demanda de validação |
| D2  | "Hoje", na API, é o do horário de Brasília                                                                                                              |
| D3  | Texto de ajuda: "Informe uma data entre DD/MM/AAAA e hoje."                                                                                             |
| D4  | Recusa da API: "A data da consulta deve estar entre DD/MM/AAAA e hoje."                                                                                 |
| D5  | A tela também usa o "hoje" do horário de Brasília (era a lacuna L1)                                                                                     |
| D6  | Diante de data inválida, a tela mostra uma mensagem clara sobre por que a data é inválida (era a lacuna L2)                                             |

Em D3 e D4, DD/MM/AAAA é a data limite calculada.

## Fora do escopo

Agendamento; datas de nascimento de paciente e dentista; correção em massa; demais itens do BK-26; validação geral dos cadastros (BK-03); exibição das mensagens de erro nas telas (BK-04). A mensagem do campo de data (D6) faz parte desta demanda.

## Lacunas e decisões necessárias

D1 a D4 encerram as pendências anteriores (P1 a P4); D5 e D6 encerram as lacunas L1 e L2. Os detalhes que D6 deixava em aberto foram respondidos e estão registrados na etapa 02.

## Não verificado

- Nada foi executado; a situação atual vem da história.
- Não se sabe se há consultas gravadas futuras ou com mais de 5 anos.
