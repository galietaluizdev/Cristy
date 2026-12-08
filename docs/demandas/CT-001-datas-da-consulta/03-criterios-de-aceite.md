# 03 — Critérios de aceite · CT-001 Datas da consulta

> 08/12/2026 · Prioridade alta, prazo **01/01/2027** · **Aprovado pelo dono em 08/12/2026**

**Recorte:** regras (R1 a R16), fluxo e limites da [história rica](02-historia-rica.md).

---

## Lógica do aceite

A demanda é aceita quando o dentista consegue registrar e corrigir consultas com o dia do atendimento, entende por que uma data foi recusada e vê a mesma data em todas as telas. Salvo indicação, hoje é **08/12/2026** no horário de Brasília e o limite é **08/12/2021**. "Nada é gravado" significa que nenhuma consulta é criada ou alterada.

## Cadastro, edição e API

| ID | Condição e ação | Resultado observável | Regra |
|---|---|---|---|
| CA-01 | Cadastrar com 08/12/2026 ou 08/12/2021, pela tela ou pela API | A consulta é criada, sem mensagem de erro | R1, R5 |
| CA-02 | No cadastro ou na edição, informar 09/12/2026, sair do campo e tentar salvar | Nos dois momentos: "A data da consulta não pode ser futura." Nada é gravado | R4, R7, R12, R14 |
| CA-03 | No cadastro ou na edição, informar 07/12/2021 (diferente da original), sair do campo e tentar salvar | Nos dois momentos: "A data da consulta não pode ser anterior a 08/12/2021." Nada é gravado | R1, R12, R14 |
| CA-04 | No cadastro ou na edição, deixar a data vazia ou incompleta, sair do campo e tentar salvar | Nos dois momentos: "Informe a data da consulta." Nada é gravado | R13, R14 |
| CA-05 | Enviar direto à API, no cadastro ou na edição, 09/12/2026 ou 07/12/2021 (diferente da original) | Recusa: "A data da consulta deve estar entre 08/12/2021 e hoje." Nada é gravado | R5, R10 |
| CA-06 | Em 29/02/2028, informar 28/02/2023 e 27/02/2023, na tela e na API | 28/02/2023 é aceita; 27/02/2023 é recusada | R2 |
| CA-07 | Às 22h de 08/12/2026 em Brasília (já 09/12 em UTC), informar 08/12 e 09/12, na tela e na API | 08/12 é aceita; 09/12 é recusada como futura | R8 |
| CA-08 | Em 04/01/2027, editar só a descrição de consulta de 28/12/2026 | A alteração é salva | R1, R5 |
| CA-09 | Em consulta de 10/03/2025, mudar a data para 12/03/2025 e a descrição | Ambas são salvas | R1, R5 |
| CA-19 | No cadastro ou na edição, com mensagem de data exibida, informar uma data válida e sair do campo | A mensagem desaparece | R15 |
| CA-20 | Enviar direto à API, no cadastro ou na edição, sem data ou com data incompleta | Recusa: "A data da consulta deve estar entre 08/12/2021 e hoje." Nada é gravado | R16 |

## Consultas já gravadas

| ID | Condição e ação | Resultado observável | Regra |
|---|---|---|---|
| CA-10 | Abrir a edição de consulta de 10/03/2020 e mudar só a descrição, pela tela ou pela API | Nenhuma mensagem de data; a descrição é salva e a data permanece | R3, R14 |
| CA-11 | Na mesma consulta, mudar a data para 11/03/2020, pela tela ou pela API | Recusa conforme CA-03 (tela) ou CA-05 (API) | R3, R5 |
| CA-12 | Ver na lista e no detalhe uma consulta gravada com 15/01/2027 | Continua visível, com a data inalterada | R4, Limites |
| CA-13 | Abrir a edição dessa consulta | A mensagem de data futura aparece de imediato | R12, R14 |
| CA-14 | Nela, mudar só a descrição, pela tela ou pela API | Recusa conforme CA-02 (tela) ou CA-05 (API) | R4, R5 |
| CA-15 | Nela, trocar a data para 08/12/2026 e salvar | A consulta é salva com a nova data | R4 |

## Exibição e preservação

| ID | Condição e ação | Resultado observável | Regra |
|---|---|---|---|
| CA-16 | Ver consulta de 01/12/2026 na lista, no detalhe e na edição | As três telas mostram 01/12/2026 | R6 |
| CA-17 | Abrir o cadastro e a edição | Ambos mostram "Informe uma data entre 08/12/2021 e hoje."; o cadastro não mostra "Insira data de nascimento do dentista" | R9, Limites |
| CA-18 | Cadastrar com data válida e descrição de 1000 caracteres ou mais | O comportamento é o mesmo de antes da demanda | R7 |

## Cobertura

Estão cobertos os dois extremos do intervalo e o primeiro dia fora de cada um, o ano bissexto, a virada do dia em Brasília e a virada do ano que motiva o prazo. Os três motivos de erro na tela têm critério próprio, e a recusa da API mantém texto único. As consultas antigas e futuras exigem massa em banco de teste, sem alterar dados reais; CA-06 a CA-08 exigem controlar a data atual. Agendamento, datas de nascimento, correção em massa e os itens BK-03 e BK-04 ficam fora.

## Dúvidas abertas

Nenhuma pendência.

## Não verificado

- Código e testes não foram consultados; nada foi executado.
- O comportamento atual para descrição de 1000 caracteres ou mais (CA-18) precisa ser observado antes da alteração.
- A exclusão de consulta permanece como hipótese de não mudança, sem critério.
