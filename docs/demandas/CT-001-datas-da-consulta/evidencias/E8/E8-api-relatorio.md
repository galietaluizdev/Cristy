# E8 — evidências da API · CT-001

> 09/12/2026, 23h31 de Brasília (10/12, 02h31 UTC) · Persona: QA · Banco `Cristy_CT001` · Insumo para a etapa 08; não é o documento 08

## Falha bloqueante

**A API do repositório não sobe em `Development`**, o ambiente dos dois perfis do `launchSettings.json`. `Program.cs` registra `TimeProvider` como `Scoped` (alteração de E2), e o Kestrel, que é singleton, o consome: `Cannot consume scoped service 'System.TimeProvider' from singleton`. Resultado: **FALHOU** ([subida](E8-api-subida.txt)). Por isso não há Swagger nem teste pela tela com o código atual. Correção provável, não aplicada ao repositório: `AddSingleton(TimeProvider.System)`.

Para seguir sem alterar o código, os cenários HTTP abaixo rodaram com `ASPNETCORE_ENVIRONMENT=Production`, que não valida escopos. **Os resultados HTTP valem sob esse contorno** e convém repetir um recorte depois da correção.

## HTTP

Hoje 09/12/2026; amanhã 10/12/2026; limite 09/12/2021; véspera 08/12/2021 (equivalentes, decisão L1). "Mensagem do intervalo": `A data da consulta deve estar entre 09/12/2021 e hoje.` O estado de `Consultas` foi comparado por SQL antes e depois de cada gravação ou recusa. Detalhes: [HTTP](E8-api-http.txt), [banco](E8-api-banco.txt).

| Cenário | CA | Requisição | Esperado | Obtido | Resultado |
|---|---|---|---|---|---|
| H01 cadastro hoje | CA-01 | POST Cadastrar data 2026-12-09 | 200, consulta criada com a data | 200; banco: 2026-12-09, 1 linha nova, descricao 23 car. | Aprovado |
| H02 cadastro no limite | CA-01 | POST Cadastrar data 2021-12-09 | 200, consulta criada com a data | 200; banco: 2021-12-09, 1 linha nova, descricao 25 car. | Aprovado |
| H03 cadastro amanha | CA-05 (CA-02) | POST Cadastrar data 2026-12-10 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H04 cadastro vespera do limite | CA-05 (CA-03) | POST Cadastrar data 2021-12-08 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H05 edicao para amanha | CA-05 (CA-02) | PUT Atualizar id 4 data 2026-12-10 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H06 edicao para vespera | CA-05 (CA-03) | PUT Atualizar id 4 data 2021-12-08 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H07 massa de 10/03/2025 | CA-09 (preparo) | POST Cadastrar data 2025-03-10 | 200, consulta criada com a data | 200; banco: 2025-03-10, 1 linha nova, descricao 23 car. | Aprovado |
| H08 muda data e descricao | CA-09 | PUT Atualizar id 6 data 2025-03-12 | 200, gravada com a data e a descricao | 200; banco: 2025-03-12, 'Teste CT001 E8-api 2025 alterada' | Aprovado |
| H09 massa antiga | preparo CA-10/11 | POST Cadastrar data 2026-12-09 | 200, consulta criada com a data | 200; banco: 2026-12-09, 1 linha nova, descricao 25 car. | Aprovado |
| H10 massa futura | preparo CA-12..15 | POST Cadastrar data 2026-12-09 | 200, consulta criada com a data | 200; banco: 2026-12-09, 1 linha nova, descricao 25 car. | Aprovado |
| H11 antiga, so descricao | CA-10 | PUT Atualizar id 7 data 2020-03-10 | 200, gravada com a data e a descricao | 200; banco: 2020-03-10, 'Teste CT001 E8-api antiga editada' | Aprovado |
| H12 antiga, outra data antiga | CA-11 | PUT Atualizar id 7 data 2020-03-11 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H13 futura visivel em Obter e Listar | CA-12 (API) | GET Obter/8 e Listar | visivel com 2027-01-15 | 200/200; Obter 2027-01-15; Listar 2027-01-15 | Aprovado |
| H14 futura, so descricao | CA-14 | PUT Atualizar id 8 data 2027-01-15 | 400 com a mensagem do intervalo, nada gravado | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| H15 futura trocada para hoje | CA-15 | PUT Atualizar id 8 data 2026-12-09 | 200, gravada com a data e a descricao | 200; banco: 2026-12-09, 'Teste CT001 E8-api futura corrigida' | Aprovado |
| H16 formato da data de 01/12/2026 | CA-16 (so API) | GET Obter/1 e Listar | 2026-12-01 nas duas | Obter 2026-12-01; Listar 2026-12-01 | Aprovado |
| H17 descricao de 1125 caracteres | CA-18 | POST Cadastrar data 2026-12-09 | 200, consulta criada com a data | 200; banco: 2026-12-09, 1 linha nova, descricao 1125 car. | Aprovado |

### CA-20 (V01 a V14, cada um no cadastro `c` e na edição `e`)

Esperado em todos: 400 com a mensagem do intervalo e nada gravado.

| Cenário | `dataConsulta` enviada | Cadastro | Edição |
|---|---|---|---|
| V01 omitida | `omitida` | Aprovado | Aprovado |
| V02 string vazia | `""` | Aprovado | Aprovado |
| V03 null | `null` | Aprovado | Aprovado |
| V04 incompleta AAAA-MM | `"2026-12"` | Aprovado | Aprovado |
| V05 incompleta AAAA-MM- | `"2026-12-"` | Aprovado | Aprovado |
| V06 inexistente 30/02 | `"2026-02-30"` | Aprovado | Aprovado |
| V07 formato DD/MM/AAAA | `"09/12/2026"` | Aprovado | Aprovado |
| V08 numero | `20261209` | Aprovado | Aprovado |
| V09 booleano | `true` | Aprovado | Aprovado |
| V10 objeto vazio | `{}` | Aprovado | Aprovado |
| V11 objeto aninhado | `{"ano":2026,"mes":{"n":12,"dias":[9,10]},"descricao":"x"}` | Aprovado | Aprovado |
| V12 lista vazia | `[]` | Aprovado | Aprovado |
| V13 lista | `["2026-12-09"]` | Aprovado | Aprovado |
| V14 lista aninhada | `[[1,2],{"dataConsulta":"2026-12-09"}]` | Aprovado | Aprovado |

A data válida em `AAAA-MM-DD` continua aceita (H01, H02, H08, H15). Objetos e listas foram consumidos por inteiro: a resposta é a mensagem do intervalo, não erro de leitura do JSON.

A hora real da execução reproduz a situação do CA-07: em UTC já era 10/12, a API aceitou 09/12 (H01) e recusou 10/12 (H03, H05).

## Relógio simulado (datas literais)

Programa temporário fora do repositório, chamando `ConsultaAplicacao` da DLL compilada, com `TimeProvider` e repositórios falsos. Não passa por HTTP, conversor, EF nem banco. [Saída](E8-api-relogio.txt) · [fonte](E8-api-relogio-programa.txt). **20 casos, 0 falhas.**

| CA | Relógio | Casos | Esperado e obtido | Resultado |
|---|---|---|---|---|
| CA-01, 05, 09, 10, 11, 14, 15 | 08/12/2026, 12h | 11, cadastro e edição | Conforme os critérios, com 08/12/2021 como limite | Aprovado |
| CA-06 | 29/02/2028 | 4 | 28/02/2023 aceita; 27/02/2023 recusada | Aprovado |
| CA-07 | 09/12/2026 01h UTC (08/12, 22h) | 4 | 08/12 aceita; 09/12 recusada | Aprovado |
| CA-08 | 04/01/2027 | 1 | Só a descrição de consulta de 28/12/2026 é salva | Aprovado |

## Execução e esquema

| Item | Esperado | Obtido | Resultado |
|---|---|---|---|
| Subida em `Development` | API no ar | Exceção na montagem dos serviços | **FALHOU** |
| Fuso `America/Sao_Paulo` e `TimeProvider` | Resolvidos em execução | Resolvidos em `Production` (limite correto na mensagem) e no programa temporário | Aprovado em `Production` |
| Swagger, tipo nos dois pedidos | `string`/`date` | `string`/`date` | Só na cópia ajustada |
| `/openapi/v1.json`, tipo nos dois pedidos | `string`/`date` | Só `format: date`, **sem `type`** (a resposta mantém `string`) | Divergência, só na cópia ajustada |

Os dois documentos foram obtidos de uma cópia do back-end fora do repositório, com o registro trocado para `AddSingleton` ([esquema](E8-api-schema.txt)). A perda do `type` confirma a hipótese de E3; a revisão 7B recomendou aceitar, decisão do dono.

## Não verificado

- Nenhuma tela: CA-02 a 04, 13, 17, 19 e a parte de tela dos demais.
- Swagger e `/openapi/v1.json` no código do repositório (a API não sobe em `Development`).
- CA-06 a 08 com datas literais via HTTP.
- CA-12 e 16 só quanto ao que a API devolve, não à exibição.
- `Content-Type` malformado que a tela envia (os pedidos usaram `application/json`).
- O banco `Cristy` não foi consultado; a proteção foi o destino confirmado (sessões da API só em `Cristy_CT001`) e o SQL com o nome do banco de teste.

## Estado deixado

Em `Cristy_CT001` ficaram as consultas 4 a 9 ("Teste CT001 E8-api …"); as de id 1 a 3 não mudaram. Os dois `UPDATE` atingiram só as consultas 7 e 8. A consulta 8 terminou em 09/12/2026 (CA-15); para a tela do CA-13 será preciso outra massa futura. Nenhuma migration. Processos da API encerrados; porta 5219 livre. O log da API ([filtrado](E8-api-log.txt)) teve só o aviso de redirecionamento HTTPS.
