# 02 — História rica · CT-001 Datas da consulta

> 08/12/2026 · Prioridade alta, prazo **01/01/2027**

**Recorte:** [entendimento](01-entendimento.md) (E) e [história](CT001-datas-da-consulta.md) (H). RN são regras de H; D são decisões do dono. D1 a D6 estão em E; D7 a D11, de 08/12/2026, estão registradas aqui (R12 a R16).

---

## Problema, valor e usuário

O dentista precisa registrar e corrigir consultas com o dia em que o atendimento aconteceu e ver essa mesma data em todas as telas, para manter correto o histórico do paciente. Segundo H, as regras hoje divergem: a API aceita somente o ano vigente ou posterior, o cadastro aceita qualquer data e a edição aceita de um ano atrás até hoje. Por isso, a partir de 01/01/2027, a API passará a recusar a gravação de consultas de 2026.
## Escopo

**Dentro:** regra única da data no cadastro, na edição e na API; exibição da data; texto de ajuda; mensagem de data inválida. Abrange BK-02, BK-10 e, do BK-26, só o texto de ajuda.

**Fora:** agendamento; datas de nascimento; correção em massa; demais itens do BK-26; validação geral dos cadastros (BK-03); exibição geral de erros nas telas (BK-04).

## Fluxo

No cadastro, a consulta com data dentro do intervalo é salva. Fora dele, nada é criado, a tela explica o motivo e o envio direto à API também é recusado. Na edição, o dentista pode corrigir a descrição, a data ou ambas. A data salva aparece igual na lista, no detalhe e na edição.

## Regras confirmadas

| ID  | Regra                                                                                                            | Origem   |
| --- | ---------------------------------------------------------------------------------------------------------------- | -------- |
| R1  | Data cadastrada ou alterada fica entre o mesmo dia e mês de 5 anos atrás e hoje, com os extremos                 | RN01     |
| R2  | Em 29/02, o limite é 28/02 de 5 anos atrás, na tela e na API                                                     | H        |
| R3  | A data original com mais de 5 anos pode ser mantida na edição                                                    | RN02     |
| R4  | Data futura é erro, mesmo se já gravada                                                                          | RN03     |
| R5  | Cadastro, edição e API aplicam a mesma regra                                                                     | RN04     |
| R6  | Lista, detalhe e edição exibem a data informada                                                                  | RN05     |
| R7  | No cadastro, só a data inválida passa a barrar o envio; o limite de descrição (menos de 1000) continua como hoje | D1       |
| R8  | "Hoje" é o do horário de Brasília, na API e na tela                                                              | D2, D5   |
| R9  | Ajuda, igual no cadastro e na edição: "Informe uma data entre DD/MM/AAAA e hoje."                                | D3, RN04 |
| R10 | Recusa da API: "A data da consulta deve estar entre DD/MM/AAAA e hoje."                                          | D4       |
| R11 | Diante de data inválida, a tela mostra mensagem clara sobre o motivo                                             | D6       |
| R12 | Mensagem na tela por motivo: "A data da consulta não pode ser futura." ou "A data da consulta não pode ser anterior a DD/MM/AAAA." A recusa da API (R10) não muda | D7 |
| R13 | Data vazia ou incompleta: "Informe a data da consulta."                                                          | D8       |
| R14 | A mensagem aparece ao sair do campo de data e ao tentar salvar; na edição de consulta com data já inválida (ex.: futura gravada), assim que a tela abre. A data original com mais de 5 anos, sem alteração, é válida (R3) e não gera mensagem | D9, RN02 |
| R15 | Depois de corrigida a data, a mensagem desaparece quando o dentista sai do campo com uma data válida | D10 |
| R16 | Envio à API sem data ou com data incompleta é recusado: "A data da consulta deve estar entre DD/MM/AAAA e hoje." | D11 |

DD/MM/AAAA é a data limite calculada.

## Limites e exceções

A exceção ao intervalo é a consulta antiga: a data original permanece para permitir corrigir a descrição, mas uma nova data segue R1. A exceção não vale para datas futuras. Consultas futuras já gravadas continuam visíveis, sem exclusão nem alteração automática, e só são salvas com data dentro do intervalo. A mensagem de R11 limita-se ao campo de data. O texto "Insira data de nascimento do dentista" deixa de aparecer no cadastro da consulta (H, CA08).

## Não verificado

- O código não foi consultado e nada foi executado.
- A exibição de um dia antes no detalhe é hipótese não reproduzida (H).
- Hipótese: a exclusão de consulta não muda (E).
- Não se sabe se há consultas gravadas futuras ou com mais de 5 anos (E).
