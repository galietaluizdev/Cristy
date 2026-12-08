# CT001 — Corrigir as datas da consulta

> História para implementação no sistema (Cristy) · Prioridade: alta, prazo 01/01/2027

---

## Descrição

Esta história estabelece uma única regra para a data da consulta no cadastro, na edição e na API, e determina que a mesma data seja exibida em todas as telas. Abrange os itens BK-02, BK-10 e, do BK-26, somente o texto de ajuda da data.

**Situação atual**

| Onde | Comportamento |
|---|---|
| API | Aceita somente o ano vigente ou posterior |
| Cadastro | Aceita qualquer data |
| Edição | Aceita de um ano atrás até hoje |
| Detalhe | Pode exibir um dia antes (hipótese lida no código, ainda não reproduzida) |

> [!IMPORTANT]
> A partir de 01/01/2027, a API passará a recusar a gravação de consultas de 2026.

---

## História

Como dentista, quero registrar e corrigir consultas com a data em que o atendimento aconteceu, e ver essa mesma data em todas as telas, para manter o histórico do paciente correto, inclusive depois da virada do ano.

**Prioridade:** alta. A entrega deve estar concluída antes de 01/01/2027.

---

## Regras de negócio

### RN01 — Intervalo permitido para a data

A data informada no cadastro, ou alterada na edição, deve estar entre o mesmo dia e mês de 5 anos atrás e o dia de hoje, incluídos os dois extremos. Em 08/12/2026, a data 08/12/2021 é aceita e a data 07/12/2021 é recusada. A virada do ano não altera essa regra.

### RN02 — Correção de consultas antigas

É permitido corrigir a descrição e a data de uma consulta antiga. A data original pode ser mantida sem alteração, ainda que já tenha mais de 5 anos, para que a descrição possa ser corrigida. Caso a data seja alterada, a nova data deve atender à RN01.

### RN03 — Datas futuras

A data futura constitui erro. As consultas futuras já gravadas não são apagadas nem alteradas automaticamente e permanecem visíveis. Para salvar uma edição dessas consultas, é obrigatório informar uma data até hoje, conforme a RN01. A permissão de manter a data original (RN02) não se aplica a datas futuras.

### RN04 — Uniformidade entre cadastro, edição e API

O cadastro, a edição e a API aplicam a mesma regra. O cadastro e a edição exibem o mesmo texto de ajuda, informando que a data pode ir de 5 anos atrás até hoje.

### RN05 — Exibição da data

A lista, o detalhe e a edição exibem exatamente a data informada.

---

## Critérios de aceitação

Os exemplos consideram que hoje é 08/12/2026, salvo quando outra data for indicada.

### CA01 — Cadastro dentro do intervalo

- **Dado** que o usuário está no cadastro de consulta
- **Quando** cadastrar uma consulta com a data 08/12/2026 e outra com a data 08/12/2021
- **Então** as duas consultas são salvas

### CA02 — Cadastro fora do intervalo

- **Dado** que o usuário está no cadastro de consulta
- **Quando** informar a data 09/12/2026 ou 07/12/2021
- **Então** não é possível salvar e nenhuma consulta é criada
- **E** o envio dessas datas diretamente à API também é recusado

### CA03 — Edição da descrição após a virada do ano

- **Dado** que hoje é 04/01/2027 e existe uma consulta de 28/12/2026
- **Quando** o usuário alterar somente a descrição
- **Então** a alteração é salva e a data é mantida

### CA04 — Correção de data e descrição

- **Dado** que existe uma consulta de 10/03/2025
- **Quando** o usuário alterar a data para 12/03/2025 e também a descrição
- **Então** as duas alterações são salvas

### CA05 — Descrição de consulta com mais de 5 anos

- **Dado** que existe uma consulta já gravada com a data 10/03/2020
- **Quando** o usuário alterar somente a descrição
- **Então** a alteração é salva e a data é mantida

### CA06 — Alteração de data para fora do intervalo

- **Dado** que existe uma consulta já gravada com a data 10/03/2020
- **Quando** o usuário mudar a data para 11/03/2020
- **Então** não é possível salvar e a consulta permanece como estava
- **E** a API também recusa essa mudança

### CA07 — Consulta futura já gravada

- **Dado** que existe uma consulta já gravada com a data 15/01/2027
- **Quando** o usuário abrir a lista e o detalhe
- **Então** a consulta permanece visível com essa data
- **Quando** o usuário editar somente a descrição
- **Então** não é possível salvar, nem pela tela nem pela API
- **Quando** o usuário informar a data 08/12/2026
- **Então** é possível salvar

### CA08 — Texto de ajuda da data

- **Dado** que o usuário está no cadastro ou na edição de consulta
- **Quando** visualizar o campo de data
- **Então** as duas telas exibem o mesmo texto de ajuda, com o limite de 5 anos atrás até hoje
- **E** o texto "Insira data de nascimento do dentista" não aparece mais no cadastro da consulta

### CA09 — Mesma data em todas as telas

- **Dado** um computador no horário de Brasília
- **Quando** o usuário cadastrar uma consulta com a data 01/12/2026
- **Então** a lista, o detalhe e a edição exibem 01/12/2026

---

## Fora do escopo

Agendamento de consultas (agenda, horário, lembretes ou status de consulta marcada), datas de nascimento de paciente e dentista, correção em massa de consultas já gravadas e os demais textos e atributos do BK-26.

Não inclui a correção geral da validação dos cadastros (BK-03) nem a exibição das mensagens de erro nas telas (BK-04).

---

## Definições de implementação

- **Pontos a alterar:** `ConsultaAplicacao.cs` (regra de data da API, usada no cadastro e na edição), `ConsultaNovo.jsx` e `ConsultaEditar.jsx` (regra e texto de ajuda) e `ConsultaDetalhada.jsx` (exibição da data).
- **Edição na API:** comparar a data recebida com a data gravada para aplicar a RN02.
- **Validação do cadastro:** a validação própria da tela não funciona atualmente (BK-03). Garantir que a data inválida de fato impeça o envio.
- **Ano bissexto:** quando hoje for 29/02, considerar como limite o dia 28/02 de 5 anos atrás, na tela e na API.
- **Dados de teste:** para os critérios CA05 a CA07, preparar as consultas em um banco de teste, sem alterar dados reais.
