# 05 — Análise de impacto e riscos · CT-001 Datas da consulta

> 08/12/2026 · Prioridade alta, prazo **01/01/2027** · Persona: Tech Lead

**Recorte:** regras R1–R16 ([02](02-historia-rica.md)), CA-01–CA-20 ([03](03-criterios-de-aceite.md)) e [exploração](04-exploracao-repositorio.md), conferidos no código afetado. Nada foi executado. Marcas: **C** constatado no código, **H** hipótese, **P** decisão proposta.

**Fatos posteriores ao 04:** o dono confirmou Brasília como referência de "hoje"; o banco local foi recriado com as duas migrations e está vazio (backup fora do repositório); o dono autorizou observar o comportamento atual na etapa 07, antes da alteração.

---

## Caminho da mudança

A regra pertence a `ConsultaAplicacao`; as telas a repetem para avisar antes do envio. Não mudam entidade, esquema, repositório, rotas nem formato de resposta, portanto **não há migration**. O controller já devolve o texto da exceção em 400 (C, `ConsultaController.cs:25,53`). Na API, a data atual deve vir de `TimeProvider` (nativo do .NET, registrado em `Program.cs`) convertido para `America/Sao_Paulo`, o que torna o fuso do servidor irrelevante e permite controlar o "hoje" na verificação (P). Na web, cadastro e edição devem compartilhar uma só função de limite e mensagens, sem biblioteca nova (P).

| Componente | Regra / critério | Evidência | Consequência | Grau |
|---|---|---|---|---|
| `ConsultaAplicacao.ValidacaoGeral` | R1, R2, R4, R8, R10; CA-01, 05–08 | `:114,120-123` compara só o ano e usa `DateTime.Now` | Nova regra e mensagem, com `dd/MM/yyyy` independente de cultura | C |
| `ConsultaAplicacao.AtualizarAsync` | R3; CA-10, 11, 14 | Valida em `:44` e só busca o registro em `:46` | Precisa da data gravada antes de validar e antes da atribuição em `:49` | C |
| DTOs de cadastro e edição | R16; CA-20 | `DateOnly` não anulável; `[ApiController]` | Texto inválido não chega à aplicação (ver risco 2) | H |
| `ConsultaNovo.jsx` | R7, R9, R11–R15; CA-02–04, 17–19 | `:25-32,60,95,98,181` | Validação de data, mensagem em estado, novo texto de ajuda | C |
| `ConsultaEditar.jsx` | R3, R9, R11–R15; CA-10–15, 19 | `:25-37,70,109-112,145` | Guardar a data original, avisar ao abrir, trocar a janela de 1 ano | C |
| `ConsultaDetalhada.jsx` | R6; CA-16 | `:70-72` sem `timeZone: "UTC"` | Um ajuste de exibição | C (efeito H) |
| `ConsultaAPI.js`, lista, exclusão | CA-12 | Envelope `:6-11,30-34`; `DefinirSituacaoAsync` não valida data | Sem mudança | C |

## Consistência e dependências

**Preservar:** descrição como hoje (inclusive 1000 caracteres ou mais no cadastro, e "Salvar" desabilitado com descrição vazia na edição); `required` de descrição, paciente e dentista; verificação de paciente, dentista e ID; exclusão sem validar data. Na edição, a exceção de R3 vale somente quando a data enviada é igual à gravada; data futura é recusada mesmo se igual. Não há controle de concorrência (a última gravação vence, C em `BaseRepositorio.cs:19-23`); a demanda não o agrava. Tela e API calculam "hoje" separadamente: relógio errado no computador ou virada da meia-noite com a tela aberta geram recusa **sem aviso**, pois erros da API só vão ao console (BK-04, fora do escopo).

API e web precisam ser publicadas juntas: a web nova sobre a API antiga teria datas de 2025 recusadas em silêncio.

## Riscos

| #   | Risco                                                                                                                                                                   | Impacto   | Mitigação                                                                         | Como verificar                |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------- | --------------------------------------------------------------------------------- | ----------------------------- |
| 1   | Apenas retirar o `async` de `isFormValid` passa a barrar descrição ≥ 1000, contrariando R7                                                                              | Alto      | Validar a data à parte, sem ativar as demais condições                            | CA-18 antes e depois          |
| 2   | `""`, `null` ou data incompleta geram o 400 automático em JSON, não o texto de R16 (H). Campo omitido vira `0001-01-01` e cai na regra                                  | Alto      | Conversor JSON só nos dois campos, entregando valor inválido à aplicação (P)      | CA-20 com as quatro formas    |
| 3   | Recursos nativos impedem as mensagens: `required` na data bloqueia o envio antes do código; "Salvar" desabilitado impede "tentar salvar"; `min`/`max` bloqueariam CA-10 | Alto      | Data fora do `required`, do `disabled` e sem `min`/`max`; manter os demais campos | CA-02–04, 10                  |
| 4   | Em 29/02, `setFullYear` do JavaScript resulta em 01/03, não 28/02                                                                                                       | Médio     | Tratar o caso na função da web; `AddYears` do .NET já atende                      | CA-06                         |
| 5   | Com outro campo obrigatório vazio, o envio não chega ao código e a mensagem de data pode não aparecer ao salvar                                                         | Médio     | Avaliar a data também no clique (P)                                               | CA-02–04 com formulário vazio |
| 6   | Campo de data controlado pode se comportar mal com preenchimento parcial (valor `""`)                                                                                   | Médio (H) | Observar no navegador                                                             | CA-04, 19                     |

## Dados de teste e verificação

A API nova recusa as datas de CA-10–15. A atual também recusa anos anteriores a 2026. Assim, 10/03/2020 **só entra por SQL**. O caminho proposto é cadastrar paciente, dentista e consultas fictícios pela API e ajustar a coluna `[Data Consulta]` da tabela `Consultas` (P). As datas de 2025 (CA-09) a API nova aceita.

Não há testes automatizados. Evidências: build e lint comparados ao estado anterior, Swagger e tela. Para CA-06–08, ver L2.

## Pontos do 04

| Ponto | Situação |
|---|---|
| L1, L6 | Resolvidos: "hoje" explícito de Brasília na API e nas telas; `InvariantGlobalization` não está ativo |
| L2 | Resolvido: banco vazio |
| L3, L4, L5 | Observar na 07: detalhe, descrição longa e formato `AAAA-MM-DD` |
| L7 | Resolvido: no cadastro, só o texto de ajuda (`:98`) e o `placeholder` (`:89`) |
| L8, L9 | Confirmados: sem aviso de erro da API; regras atuais de tela e API divergem |
| L10–L12 | Sem impacto; preservar ou deixar fora |

## Não verificado

Execução de qualquer fluxo; comportamento do navegador (riscos 3, 5 e 6) e do desserializador (risco 2); estado atual de build e lint; ambiente de publicação; `client.js` e `Consultas.jsx` não foram reabertos. A edição exibe a data no formato do navegador: CA-16 supõe navegador em `pt-BR`.

## Decisões do dono (08/12/2026)

Etapa **aprovada**. Não há decisões pendentes.

| Nº | Questão | Decisão |
|---|---|---|
| L1 | Onde preparar os dados antigos e futuros | Banco de teste separado (`ConnectionStrings__Default`), com as migrations existentes e `UPDATE` apenas nele. Criação do banco e SQL autorizados |
| L2 | Como provar CA-06 a CA-08 | Na API, programa temporário fora do repositório, com relógio e repositórios falsos; na tela, data simulada no console do navegador. Sem mudar o relógio do Windows. Limite aceito: não passa pelo HTTP nessas datas |
| L3 | Resposta da API para data vazia ou incompleta | Conversor JSON só nos dois campos de data, aprovado |
| L4 | Versão publicada | Não há versão em uso fora deste computador |
