# 06 — Plano de execução · CT-001 Datas da consulta

> 08/12/2026 · Prazo **01/01/2027** · Persona: Tech Lead · **Aprovado pelo dono em 08/12/2026**

## Escopo e limites

O plano cobre CA-01 a CA-20 ([03](03-criterios-de-aceite.md)) e as decisões do [05](05-analise-de-impacto.md): regra na `ConsultaAplicacao` com "hoje" de Brasília, conversor JSON nos dois campos de data, validação nas telas de cadastro e edição, exibição no detalhe e documentação. Não há migration, mudança de esquema, rota ou biblioteca. BK-03 e BK-04 continuam abertos: o `isFormValid` assíncrono do cadastro e os erros da API só no console não serão corrigidos.

**Valem em todos os passos:** o banco `Cristy` não é alterado; gravações e SQL vão ao banco de teste `Cristy_CT001`, via `ConnectionStrings__Default`, sem registrar a connection string. Dados fictícios, com nomes iniciados por "Teste CT001". O programa temporário fica fora do repositório. Nada é apagado sem perguntar. Cada passo tem implementação, revisão por outro agente (7B), aprovação do dono e um commit; a parada é ao fim de cada um.

## Passos

| Passo | Objetivo e critérios | Alteração e componentes | Depende |
|---|---|---|---|
| **E1** | Ponto de partida (base de CA-18) | Sem código: criar o banco de teste com as migrations existentes e registrar build, lint e comportamento atual na etapa 07 | — |
| **E2** | Regra na API: CA-01, 05–11, 14, 15 | `ConsultaAplicacao.cs` e `Program.cs` (`TimeProvider`). Intervalo de 5 anos até hoje em `America/Sao_Paulo`; na edição, conferir o ID e buscar o registro antes de validar; data gravada e não futura pode ser mantida | E1 |
| **E3** | Data vazia ou incompleta: CA-20 | **Novo:** conversor JSON em `Cristy.Aplicacao/Models/Consulta`, só nos campos dos dois DTOs de entrada; trata também `null` e entrega data inválida à regra | E2 |
| **E4** | Cadastro: CA-01–04, 06, 07, 17–19 | **Novo:** `src/pages/Consultas/dataConsulta.js` (hoje, limite, 29/02, mensagens). `ConsultaNovo.jsx`: validar ao sair do campo e ao clicar em salvar; data sem `required`, `min` ou `max`; novo texto de ajuda | E2 |
| **E5** | Edição: CA-02–04, 06–11, 13–15, 17, 19 | `ConsultaEditar.jsx`: usar a função de E4, guardar a data original, avisar ao abrir se futura; "Salvar" deixa de depender da data | E4 |
| **E6** | Mesma data nas telas: CA-12, 16 | `ConsultaDetalhada.jsx`: `timeZone: "UTC"` | E1 |
| **E7** | Documentos (critério de pronto) | `regras.md` (RN-11, RN-30, avisos de prazo), `backlog.md` (BK-02, BK-10, texto de ajuda), `product.md`, `architecture.md` (fluxo de edição), `ui.md`, `index.md` e `README.md` | E2–E6 |

A API vem antes das telas por ser a autoridade da regra e resolver sozinha o prazo. Entre E2 e E5, a edição fica mais restrita que a API e o cadastro pode ter recusa sem aviso (como hoje); é aceitável porque não há versão publicada. E4 cria a função que E5 reutiliza. São sete passos, e não seis, para que cada revisão trate de uma só responsabilidade.

## Validação e evidência

| Passo | Pelo agente                                                                                                                               | Depende de o dono olhar a tela                                                                                                                                        |
| ----- | ----------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| E1    | `dotnet build`, `lint`, `build` da web; `Obter` em `AAAA-MM-DD`; cadastro pela API com descrição ≥ 1000                                   | Data no detalhe contra a da lista; cadastro pela tela com descrição ≥ 1000                                                                                            |
| E2    | Build; HTTP no banco de teste (datas antigas e futuras por `UPDATE`); programa temporário com relógio e repositórios falsos para CA-06–08 | Nada                                                                                                                                                                  |
| E3    | Build; omitido, `""`, `null` e incompleta, em cadastro e edição; Swagger ainda indica `date`                                              | Nada                                                                                                                                                                  |
| E4    | `lint` e `build`                                                                                                                          | CA-01–04, 17, 19, inclusive com os outros campos vazios; CA-06 e 07 com data simulada no console; CA-18 comparado a E1; ano com mais de 4 dígitos aparece como futuro |
| E5    | `lint`, `build`; conferir no banco o que foi ou não gravado                                                                               | CA-02–04, 08–11, 13–15, 17, 19; CA-06 e 07 simulados; "Salvar" desabilitado com descrição vazia                                                                       |
| E6    | `lint`, `build`                                                                                                                           | CA-12 e 16, navegador em `pt-BR` e fuso de Brasília                                                                                                                   |
| E7    | Busca pela regra antiga e conferência dos links                                                                                           | Leitura dos documentos                                                                                                                                                |

Build e lint são sempre comparados com E1. Para a data simulada funcionar, a função da web deve obter o instante por `new Date()`; o formatador sozinho ignoraria a simulação.

## Riscos, bloqueios e dúvidas

O principal risco operacional é gravar no banco errado. Antes de qualquer escrita, o executor confirma o banco de destino; o SQL nomeia `Cristy_CT001`; e, na tela, o dono confere se aparecem os registros "Teste CT001" antes de salvar. Se o banco de teste não puder ser criado, a execução para em E1. No código, os pontos de atenção da revisão são: não ativar o limite de descrição no cadastro (CA-18); não validar a data depois de sobrescrever a gravada; e não deixar recurso nativo do formulário esconder as mensagens.

Os critérios usam 08/12/2026 como "hoje", mas a execução pode ocorrer depois (L1). Os passos de tela dependem da disponibilidade do dono, o que pesa no prazo; E2 e E3 não dependem dela.

**Decisões do dono (08/12/2026):**

| Nº | Questão | Decisão |
|---|---|---|
| L1 | Exemplos datados fora de 08/12 | No HTTP e na tela real, equivalentes (hoje, amanhã, limite e véspera); datas literais só com relógio simulado |
| L2 | Situação de BK-02 e BK-10 em E7 | "Em validação"; concluir somente na etapa 10 |
| L3 | Quem sobe API e web | O assistente, com a API apontada ao banco de teste; o dono confere as telas |

## Não verificado

Nada foi executado. Não se conferiu se `dotnet ef` está disponível, se as dependências da web estão instaladas, nem o efeito do conversor no Swagger. A criação do banco de teste e o SQL já estão autorizados; excluí-lo exigirá novo pedido.
