# 07 — Execução · CT-001 Datas da consulta

## Execução — E1: ponto de partida

> 08/12/2026 · Passagem 7A · Passo do [plano](06-plan.md) sem alteração de código · Base de comparação para CA-18

### O que mudou

- Criado o banco de teste `Cristy_CT001` com as duas migrations existentes (`20261101051042_Initial` e `20261101161832_ValidacaoCRO`).
- Gravados nele, pela API, um paciente, um dentista e duas consultas fictícias.
- Nenhum arquivo de código foi alterado. No repositório, entraram apenas este registro e os arquivos `E1-*` em `evidencias/`. Os builds regeraram saídas locais (`bin/`, `obj/`, `dist/`).
- A API foi iniciada temporariamente em `http://localhost:5219` e encerrada; não ficou processo escutando na porta.

### Massa deixada no banco de teste

| Registro | Id | Conteúdo |
|---|---|---|
| Paciente | 1 | "Teste CT001 Paciente" |
| Dentista | 1 | "Teste CT001 Dentista" (CRO `CT001-CRO`) |
| Consulta de referência | 1 | **01/12/2026**, descrição "Teste CT001 consulta de referencia" |
| Consulta de descrição longa | 2 | 02/12/2026, descrição com 1000 caracteres |

### Comandos e resultados

A conexão com o banco de teste foi definida em `ConnectionStrings__Default`, apenas no ambiente do processo, sem registro em arquivo.

| Comando ou ação | Resultado | Evidência |
|---|---|---|
| `dotnet build "- Cristy Back.slnx" --no-incremental` | Êxito, **0 erros, 14 avisos** (8 NU1902/NU1903, 5 CS8632, 1 CS0108) | [build](evidencias/E1/E1-dotnet-build.txt) |
| `npm run lint` | Saída 0, **9 avisos** | [lint](evidencias/E1/E1-web-lint.txt) |
| `npm run build` | Êxito, 432 módulos | [build web](evidencias/E1/E1-web-build.txt) |
| `dotnet ef dbcontext info --startup-project ../Cristy.API --no-build`, antes de criar | Destino `Cristy_CT001` | [destino](evidencias/E1/E1-ef-destino.txt) |
| `dotnet ef database update --startup-project ../Cristy.API --no-build` | `Done`, saída 0 | [update](evidencias/E1/E1-ef-database-update.txt), [esquema](evidencias/E1/E1-banco-teste-esquema.txt) |
| Sessões SQL do processo da API, antes de gravar | Somente `Cristy_CT001` | [destino da API](evidencias/E1/E1-api-destino.txt) |
| Cadastro de paciente, dentista e consulta pela API | HTTP 200 | [HTTP](evidencias/E1/E1-api-http.txt) |
| `GET /Consulta/Obter/{1,2}` e `Listar` | `"dataConsulta":"2026-12-01"` e `"2026-12-02"`: formato **`AAAA-MM-DD`**, sem hora | [HTTP](evidencias/E1/E1-api-http.txt) |
| `POST /Consulta/Cadastrar` com descrição de **1000 caracteres** | **Aceito** (HTTP 200); gravados os 1000 caracteres | [HTTP](evidencias/E1/E1-api-http.txt), [dados](evidencias/E1/E1-banco-teste-dados.txt) |
| Contagem de linhas e data de modificação das tabelas de `Cristy`, antes e depois | Idênticas (tabelas de cadastro com 0 linhas) | [antes](evidencias/E1/E1-banco-principal-antes.txt), [depois](evidencias/E1/E1-banco-principal-depois.txt) |

### A conferir pelo dono (tela)

A API deve ser iniciada apontando para `Cristy_CT001`. Antes de salvar qualquer coisa, confirmar que aparecem os registros "Teste CT001"; o banco `Cristy` está sem cadastros.

| Nº | Observação | Anotar | Situação |
|---|---|---|---|
| T1 | Consulta de referência: data na lista e no detalhe | As duas datas exibidas. Pela leitura do código, espera-se 01/12/2026 na lista e 30/11/2026 no detalhe (não observado) | A conferir pelo dono |
| T2 | Cadastro pela tela com data de hoje e descrição de 1000 caracteres ou mais | Se salva, volta à lista ou mostra algo. Pela leitura do código, `isFormValid` é assíncrono e não deve barrar (não observado) | A conferir pelo dono |

Para gerar o texto de T2, no console do navegador: `copy("Teste CT001 " + "x".repeat(1000))`.

### Critérios cobertos

Nenhum CA é dado como atendido. E1 fornece a base de **CA-18** pela API; a parte de tela depende de T2.

### Desvios

Nenhum em relação ao plano. Além do previsto, foi criada a consulta 2 (descrição longa), exigida pela própria observação de E1.

### Limitações

- A solução não tem projeto de testes e a web não tem script de teste; a validação de E1 se limita a build, lint, HTTP e SQL.
- Os pedidos HTTP usaram `Content-Type: application/json`. A tela envia `application/json:charset=UTF-8` (`services/client.js`), o que não foi reproduzido; T2 cobre esse caminho.
- Nenhuma tela foi aberta.

**Situação:** E1 segue para a revisão 7B. T1 e T2 permanecem pendentes.

---

## Revisão — E1: ponto de partida

> 08/12/2026 · Passagem 7B · Persona: Tech Lead · Nada foi executado nesta revisão além de leitura e Git de leitura

| Arquivos | Propósito | Conferência |
|---|---|---|
| `07-execucao.md` | Registro do passo | Números compatíveis com as evidências |
| `E1-dotnet-build`, `E1-web-lint`, `E1-web-build` | Base de comparação | Confirmado |
| `E1-ef-*`, `E1-banco-teste-*` | Banco de teste | Confirmado; **A1** em `E1-ef-destino.txt` |
| `E1-api-*` | Destino e comportamento da API | Confirmado |
| `E1-banco-principal-*` | Preservação de `Cristy` | Antes e depois idênticos |
| `docs/backlog.md` | Alheio ao passo | Sem diferença ao ignorar o fim de linha; deixar fora do commit |

**Intenção e mudança.** O [plano](06-plan.md) previa, sem código, criar o banco de teste e registrar build, lint e o comportamento atual. O `git status` mostra somente o registro, as onze evidências e o `backlog.md`; não há código alterado. A consulta adicional de descrição longa atende à própria validação de E1. A parte do agente foi cumprida; a do dono, não.

**Evidência.** Confirmam-se 0 erros e 14 avisos no build (8 NU, 5 CS8632, 1 CS0108), 9 avisos de lint, 432 módulos, as duas migrations em `Cristy_CT001`, HTTP 200, datas em `AAAA-MM-DD` e descrição de 1000 caracteres gravada. As evidências de SQL e de destino da API trazem resultados sem as consultas que os geraram. A igualdade em `Cristy` sustenta que as contagens não mudaram; a coluna "modificada", se vier de `sys.tables` (hipótese), só registra mudança de esquema.

**Achados**

- **A1 (corrigir antes do commit):** a linha `Data source` de `E1-ef-destino.txt` expõe o nome do servidor SQL, que inclui o nome da máquina e do dono. Basta substituir o valor por `<omitido>`; o nome do banco, que é a prova, permanece. O mesmo nome já está versionado nos dois `appsettings*.json`.
- Não foram encontrados senha, connection string ou usuário do Windows nas evidências. E-mails e telefones são fictícios. Há caminhos locais do projeto, sem pasta de usuário.
- Nenhum arquivo é grande: o maior tem cerca de 8 KB.

**Pendências:** T1 (data na lista e no detalhe) e T2 (cadastro pela tela com descrição de 1000 caracteres ou mais) **não foram observadas**. As expectativas registradas vêm de leitura de código.

**Recomendação: corrigir.** Redigir A1 e então registrar o commit de E1. O avanço a E2 é tecnicamente seguro mesmo com T1 e T2 abertas, pois E2 não altera as telas; T2 deve ocorrer antes de E4, e T1 antes de E6. A decisão é do dono.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Autoriza redigir o servidor em `E1-ef-destino.txt`? | Sim |
| L2 | T1 e T2 agora ou depois de E2? | Agora, com o código ainda intacto |
| L3 | O nome do servidor nos `appsettings*.json` deve ser tratado? | Fora da CT-001; registrar no backlog |
| L4 | As tabelas de `Cristy` datam de 08/12, 02:29, antes das evidências de E1 e sem cadastros. Isso era esperado? | Confirmar; não há registro da origem no 07 |

### Ajustes após a revisão do E1

- Achado A1 corrigido: o nome do servidor foi omitido em `evidencias/E1/E1-ef-destino.txt`.
- A data das tabelas do banco `Cristy` (08/12/2026) é esperada: ele foi apagado e recriado a pedido do dono, antes do E1.

### Observação de tela — E1 (rodada 01, 08/12/2026)

Conduzida pela sessão principal com o Playwright MCP, no horário de Brasília, com a API no banco de teste `Cristy_CT001`. Relatório: [rodada 01](evidencias/navegacao/2026-12-08-rodada-01/relatorio.md).

| ID | Observado | Situação |
|---|---|---|
| T1 | Lista **01/12/2026**; detalhe **30/11/2026** | BK-10 reproduzido; deixa de ser hipótese |
| T2 | Cadastro pela tela com 1018 caracteres: 1 `POST` com 200, volta à lista, gravado inteiro no banco | Linha de base do CA-18 confirmada também pela tela |

O cabeçalho `Content-Type` malformado enviado pela tela foi aceito pela API. O banco `Cristy` continua com zero registros. T1 e T2 deixam de estar pendentes.

---

## Execução — E2: regra da data na API

> 08/12/2026 · Passagem 7A · Persona de apoio: ASP.NET Core · Passo do [plano](06-plan.md)

Por instrução do dono, a etapa 07 se limita a implementar e conferir a aderência ao plano. **O comportamento não foi exercitado**: a validação fica para a etapa 08; review, testes e navegação, para a 09.

### O que mudou

| Arquivo | Alteração |
|---|---|
| `Cristy.Aplicacao/ConsultaAplicacao.cs` | A regra do ano vigente deu lugar a `ValidarData`: "hoje" obtido de `TimeProvider` em `America/Sao_Paulo`, limite de 5 anos (`AddYears(-5)`) e mensagem única com `dd/MM/yyyy` em cultura invariante |
| `Cristy.Aplicacao/ConsultaAplicacao.cs` | Na edição: confere o ID (`ValidarId`, que substitui `ValidarAtualizar`), busca o registro e valida com a data gravada, antes de sobrescrevê-la |
| `Cristy.API/Program.cs` | Registro de `TimeProvider.System`, como `Scoped`, conforme a convenção do projeto |

Data futura é recusada mesmo se igual à gravada; data anterior ao limite só é aceita quando igual à gravada. As validações de paciente, dentista e descrição não mudaram. Não há migration, rota nem mudança de contrato de dados.

**Efeito colateral do reordenamento:** na edição, um ID inexistente com outro campo inválido passa a responder "Consulta não encontrado", e não mais o erro do campo.

### Critérios

O código trata a parte de API de CA-01, 05–11, 14 e 15. **Nenhum é dado como atendido.** CA-20 depende de E3.

### Comandos e resultados

| Comando | Resultado | Evidência |
|---|---|---|
| `dotnet build "./- Cristy Back.slnx" --no-incremental` | Êxito, **0 erros, 14 avisos**; mesmos arquivos, linhas e códigos de E1 | [build](evidencias/E2/E2-dotnet-build.txt) |

As mensagens do compilador saíram em inglês e, em E1, parte delas em português; a comparação foi por arquivo, linha e código.

### Desvios

A verificação prevista no plano para E2 (HTTP no banco de teste e programa temporário) foi adiada para a etapa 08, por instrução do dono. Não houve teste antes do código.

### Pendente para a etapa 08

- Subida da API: resolução de `TimeProvider` na injeção de dependência e do fuso `America/Sao_Paulo` em execução.
- HTTP em `Cristy_CT001`, cadastro e edição: CA-01, 05, 09–11, 14 e 15, com datas antigas e futuras preparadas por `UPDATE`.
- Programa temporário fora do repositório, com relógio e repositórios falsos: CA-06 a 08.

**Situação:** E2 segue para a revisão 7B.

---

## Revisão — E2: regra da data na API

> 08/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do [plano](06-plan.md), dos [critérios](03-criterios-de-aceite.md) e dos registros de build

Por instrução do dono, esta revisão confere apenas a aderência ao plano. Nada foi executado.

| Arquivo | Propósito da mudança |
|---|---|
| `Cristy.Aplicacao/ConsultaAplicacao.cs` | Nova regra de data e nova ordem na edição |
| `Cristy.API/Program.cs` | Fornecer o relógio (`TimeProvider.System`) à aplicação |
| `07-execucao.md` e `evidencias/E2/E2-dotnet-build.txt` | Registro da 7A |

**Intenção e mudança.** O código corresponde ao previsto para E2. A regra do ano vigente foi substituída pelo intervalo de 5 anos até hoje em `America/Sao_Paulo`; a edição confere o ID, busca o registro e só então valida, antes de sobrescrever a data gravada. Trocar `ValidarAtualizar` por `ValidarId` e tirar o `static` de `ValidacaoGeral` decorrem disso. Não há mudança fora do passo: paciente, dentista, descrição, DTOs, rotas, esquema e web permanecem iguais. `docs/backlog.md` aparece no `git status`, mas sem diferença de conteúdo.

| Ponto conferido (leitura do código) | Resultado |
|---|---|
| Data futura | `data > hoje` recusa sempre, inclusive se igual à gravada (CA-14) |
| Manter a data original | Só dispensa o limite inferior; no cadastro não há data gravada (CA-05, 10, 11) |
| 29/02 | `AddYears(-5)` leva 29/02/2028 a 28/02/2023: aceita 28/02 e recusa 27/02 (CA-06) |
| Virada do dia | "Hoje" vem do instante UTC convertido para Brasília (CA-07) |
| Mensagem | Texto igual ao do CA-05, com `dd/MM/yyyy` em `InvariantCulture` |

**Evidência.** O [build de E2](evidencias/E2/E2-dotnet-build.txt) registra 0 erros e 14 avisos; os arquivos, linhas e códigos coincidem com os de [E1](evidencias/E1/E1-dotnet-build.txt). Isso prova só a compilação. Os comportamentos da tabela são conclusões de leitura, e **nenhum CA está validado**. A verificação que o plano previa para E2 foi adiada para a etapa 08, com a lista de pendências da 7A, que está adequada. Continuam sem prova a resolução do fuso e a injeção do relógio em execução.

**Observações, sem correção pedida.** Na edição, o ID passa a ser avaliado antes dos campos: além do caso já registrado na 7A (ID inexistente), um ID zero ou negativo com data inválida agora responde "ID invalido". A exceção compara apenas valores: uma data omitida só passaria na edição se o registro já tivesse a data mínima (01/01/0001), que a regra não permite criar pela aplicação.

**Recomendação: avançar.** O passo adere ao plano e não há achado que exija correção. A recomendação não equivale a validação: um defeito de execução só aparecerá na etapa 08, ainda antes da entrega.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Aceitar a mudança de precedência das mensagens na edição? | Sim; decorre de buscar o registro antes de validar |
| L2 | Aprovar o commit de E2 com os dois arquivos de código, o `07-execucao.md` e a evidência, sem o `backlog.md`? | Sim |

---

## Execução — E3: data vazia ou incompleta

> 08/12/2026 · Passagem 7A · Persona de apoio: ASP.NET Core · Passo do [plano](06-plan.md)

Por instrução do dono, o passo se limita a implementar, compilar e conferir a aderência ao plano. **O comportamento não foi exercitado.**

### O que mudou

| Arquivo | Alteração |
|---|---|
| `Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs` (novo) | Conversor JSON de `DateOnly`: aceita texto `AAAA-MM-DD`; qualquer outro valor, inclusive `null`, vira `DateOnly.MinValue` |
| `Models/Consulta/Requisicao/ConsultaCadastrarDTO.cs` | `[JsonConverter]` somente em `DataConsulta` |
| `Models/Consulta/Requisicao/ConsultaAtualizarDTO.cs` | `[JsonConverter]` somente em `DataConsulta` |

| Entrada (leitura do código) | Caminho até a regra de E2 |
|---|---|
| Campo omitido | O conversor não é chamado; o valor padrão já é `DateOnly.MinValue` |
| `null` | `HandleNull` leva ao conversor, que devolve `MinValue` |
| `""`, texto incompleto ou inválido | Falha na leitura exata; devolve `MinValue` |
| Número, booleano, objeto ou lista | Mesmo destino; o valor é consumido por inteiro |

`MinValue` é anterior ao limite, e `ValidarData` responde com "A data da consulta deve estar entre DD/MM/AAAA e hoje.". `ConsultaAplicacao`, controller, DTOs de resposta, rotas, esquema e web não mudaram.

A ordem das validações permanece: no cadastro, paciente ou dentista inexistente é informado antes da data; na edição, ID inválido ou inexistente também.

### Critérios

O código trata **CA-20**. **Não é dado como atendido.**

### Comandos e resultados

| Comando | Resultado | Evidência |
|---|---|---|
| `dotnet build "./- Cristy Back.slnx" --no-incremental` | Êxito, **0 erros, 14 avisos**; mesmos arquivos, linhas e códigos de E1 | [build](evidencias/E3/E3-dotnet-build.txt) |

### Desvios

As verificações previstas no plano para E3 (HTTP nas quatro formas e Swagger) foram adiadas para a etapa 08, por instrução do dono. Não houve teste antes do código.

### Pendente para a etapa 08

- HTTP em `Cristy_CT001`, cadastro e edição: campo omitido, `""`, `null` e data incompleta; conferir a mensagem e que nada foi gravado.
- Data válida em `AAAA-MM-DD` continua aceita.
- Swagger (`/swagger`) ainda indica `dataConsulta` como `date` nos dois pedidos.
- `/openapi/v1.json` (`MapOpenApi`): conferir o mesmo campo. **Hipótese não verificada:** com conversor próprio, esse gerador pode deixar de informar o tipo.
- Permanecem as pendências de E2.

**Situação:** E3 segue para a revisão 7B.

---

## Revisão — E3: data vazia ou incompleta

> 08/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do [plano](06-plan.md), do CA-20 e dos registros de build

Por instrução do dono, esta revisão confere apenas a aderência ao plano. Nada foi executado.

| Arquivo | Propósito da mudança |
|---|---|
| `Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs` (novo) | Levar data ausente ou ilegível até a regra de E2 |
| `ConsultaCadastrarDTO.cs` e `ConsultaAtualizarDTO.cs` | Aplicar o conversor a `DataConsulta` |
| `07-execucao.md` e `evidencias/E3/E3-dotnet-build.txt` | Registro da 7A |

**Intenção e mudança.** O código corresponde ao previsto para E3. O conversor está somente nos dois campos de entrada, sem registro global; DTOs de resposta, aplicação, controller e web não mudaram. `docs/backlog.md` ficou fora da revisão (só quebra de linha).

| Entrada (leitura do código) | Resultado |
|---|---|
| Omitida | Fica no padrão de `DateOnly`, igual a `MinValue` |
| `null` | `HandleNull` entrega o token ao `Read`, que devolve `MinValue` |
| `""`, incompleta ou inexistente (30/02) | `TryParseExact` falha; `MinValue` |
| Número ou booleano | Token único; `MinValue` |
| Objeto ou lista | `TrySkip` avança até o fechamento; `MinValue` |
| Data válida `AAAA-MM-DD` | Aceita; é o formato do campo `date` da web |

O `Write` usa o mesmo `yyyy-MM-dd` com `InvariantCulture`. Pelos usos encontrados, ele não participa das respostas, que têm DTOs próprios. O retorno de `TrySkip` é ignorado; isso depende de o serializador carregar o valor inteiro antes de chamar o conversor, premissa do framework a confirmar na etapa 08 com objeto e lista.

**Evidência.** O [build de E3](evidencias/E3/E3-dotnet-build.txt) registra 0 erros e 14 avisos, nos mesmos arquivos, linhas e códigos de [E1](evidencias/E1/E1-dotnet-build.txt). Isso prova só a compilação. A tabela é conclusão de leitura e **o CA-20 não está validado**. As pendências listadas pela 7A são adequadas; convém incluir objeto e lista.

**Observações, sem correção pedida.** A mensagem do CA-20 só aparece se o restante do pedido for válido: JSON malformado continua com a resposta automática, e a ordem das validações segue a descrita na 7A. Permanece a ressalva da revisão de E2: na edição, um registro gravado com 01/01/0001 (só possível fora da aplicação) aceitaria data omitida. A perda do tipo em `/openapi/v1.json` continua hipótese; o plano cita o Swagger.

**Recomendação: avançar.** O passo adere ao plano e não há achado que exija correção. A recomendação não equivale a validação.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Se a etapa 08 mostrar que `/openapi/v1.json` perdeu o tipo `date`, mas o Swagger não, aceitar? | Sim; a web não consome esse documento e ele só é exposto em desenvolvimento |
| L2 | Aprovar o commit de E3 com os três arquivos de código, o `07-execucao.md` e a evidência, sem o `backlog.md`? | Sim |

---

## Execução — E4: data no cadastro

> 08/12/2026 · Passagem 7A · Persona de apoio: React · Passo do [plano](06-plan.md)

Por instrução do dono, o passo se limita a implementar, rodar lint e build e conferir a aderência ao plano. **Nenhuma tela foi aberta e o comportamento não foi exercitado.**

### O que mudou

| Arquivo (em `- Cristy web/src/pages/Consultas`) | Alteração |
|---|---|
| `dataConsulta.js` (novo) | "Hoje" de Brasília a partir de `new Date()`, limite de 5 anos com o caso de 29/02, texto de ajuda e mensagens de erro |
| `ConsultaNovo/ConsultaNovo.jsx` | Valida a data ao sair do campo, ao clicar em "Salvar" e antes do envio; mensagem abaixo do campo; data sem `required`, `min` ou `max`; novo texto de ajuda |

| Situação (leitura do código) | Texto exibido |
|---|---|
| Ajuda, sempre | "Informe uma data entre DD/MM/AAAA e hoje." |
| Vazia ou incompleta | "Informe a data da consulta." |
| Posterior a hoje, inclusive ano com mais de 4 dígitos | "A data da consulta não pode ser futura." |
| Anterior ao limite | "A data da consulta não pode ser anterior a DD/MM/AAAA." |

A mensagem só é reavaliada ao sair do campo ou ao tentar salvar (CA-19). O `isFormValid` assíncrono, a regra de descrição, os `required` dos outros campos, os `console.log` existentes e o tratamento de erro da API não mudaram (CA-18, BK-03, BK-04). A exceção da data original não está na função: pertence a E5.

### Critérios

O código trata a parte de cadastro, na tela, de CA-01–04, 06, 07, 17 e 19, e preserva CA-18. **Nenhum é dado como atendido.**

### Comandos e resultados

| Comando (em `- Cristy web`) | Resultado | Comparação com E1 | Evidência |
|---|---|---|---|
| `npm run lint` | Saída 0, **9 avisos** | Mesmos arquivos e mensagens; em `ConsultaNovo.jsx`, um aviso passou da linha 53 para a 55 | [lint](evidencias/E4/E4-web-lint.txt) |
| `npm run build` | Êxito, **433 módulos** | Um módulo a mais (`dataConsulta.js`) | [build](evidencias/E4/E4-web-build.txt) |

### Desvios

Nenhum em relação à alteração prevista. Não houve teste antes do código. Além do texto do plano, a data é avaliada também no clique (risco 5 do [05](05-analise-de-impacto.md)) e o campo recebeu `aria-invalid`, `aria-describedby` e `role="alert"` na mensagem.

### Pendente para as etapas 08 e 09 (tela, API em `Cristy_CT001`)

Datas reais equivalentes a hoje, amanhã, limite e véspera do limite (decisão L1 do plano).

- CA-01: cadastrar com hoje e com o limite.
- CA-02 a 04: mensagem ao sair do campo e ao salvar, com nenhum `POST`; repetir com os outros campos vazios.
- CA-04: data parcialmente preenchida. O navegador pode somar o próprio aviso à mensagem (hipótese).
- CA-06 e 07: data simulada no console, substituindo `Date`; a ajuda só se atualiza quando a tela é redesenhada.
- CA-17 e 19: texto de ajuda e desaparecimento da mensagem.
- CA-18: descrição com 1000 caracteres ou mais, comparada à observação T2 de E1.
- Ano com mais de 4 dígitos aparece como futuro.
- **Hipótese a observar:** ao clicar em "Salvar" com o foco ainda no campo de data, a mensagem que surge ou some desloca o botão e o primeiro clique pode se perder.

**Situação:** E4 segue para a revisão 7B.

---

## Revisão — E4: data no cadastro

> 08/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do [plano](06-plan.md), dos [critérios](03-criterios-de-aceite.md) e dos registros de lint e build

Por instrução do dono, esta revisão confere a aderência ao plano e aos critérios. Nada foi executado.

| Arquivo | Propósito da mudança |
|---|---|
| `src/pages/Consultas/dataConsulta.js` (novo) | "Hoje", limite, ajuda e mensagens |
| `ConsultaNovo/ConsultaNovo.jsx` | Validar a data e exibir a mensagem |
| `07-execucao.md` e `evidencias/E4/E4-web-*.txt` | Registro da 7A |

**Intenção e mudança.** O código corresponde ao previsto para E4. Os acréscimos (avaliação no clique e atributos de acessibilidade) estão declarados e ligados ao passo. `docs/backlog.md` fica fora: ignorando o fim de linha, não há diferença.

| Ponto de atenção (leitura do código) | Resultado |
|---|---|
| Limite de descrição (CA-18) | Não ativado: `isFormValid` segue assíncrono e inalterado |
| Recursos nativos | Data sem `required`, `min` ou `max`; envio inválido é barrado antes do `POST` |
| Textos (CA-02–04, 17) | Idênticos aos critérios, com data em `DD/MM/AAAA` |
| "Hoje" (CA-07) | `new Date()` formatado em `America/Sao_Paulo` |
| 29/02 (CA-06) | Limite em 28/02, como na API |
| Mensagem some (CA-19) | Reavaliada ao sair do campo |
| Uso em E5 | Reutilizável, mas falta receber a data original |

**Evidência.** O [lint](evidencias/E4/E4-web-lint.txt) mantém os 9 avisos de [E1](evidencias/E1/E1-web-lint.txt), com um deslocado da linha 53 para a 55. O [build](evidencias/E4/E4-web-build.txt) conclui com 433 módulos. Isso não prova comportamento: a tabela é conclusão de leitura e **nenhum CA está validado**. A conferência de tela prevista no plano fica para as etapas 08 e 09.

**Riscos e observações, sem correção pedida.**

- Data parcialmente digitada pode acionar o aviso nativo do navegador mesmo sem `required`, possivelmente sobre a mensagem (hipótese). `noValidate` não é recomendado: liberaria o envio com os outros campos vazios.
- A data continua em `isFormValid`, usado no `disabled` de "Salvar". Hoje não tem efeito; ao corrigir BK-03, o botão desabilitado impediria o "tentar salvar" do CA-04.
- O deslocamento de botões apontado pela 7A pode atingir também "Cancelar", quando o foco está na data (hipótese).
- Em E5, `obterErroData` precisará de um parâmetro opcional que dispense somente o limite inferior; a recusa de data futura deve permanecer. Isso inclui `dataConsulta.js` no E5, não listado no plano.

**Recomendação: avançar.** O passo adere ao plano e não há achado que exija correção. A recomendação não equivale a validação.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | E5 pode alterar `dataConsulta.js` para receber a data original? | Sim; mantém a regra em um só lugar |
| L2 | Registrar no BK-03, em E7, o cuidado com o `disabled` e a data? | Sim, apenas a anotação |
| L3 | Aprovar o commit de E4 com os dois arquivos de código, o `07-execucao.md` e as duas evidências, sem o `backlog.md`? | Sim |

---

## Execução — E5: data na edição

> 08/12/2026 · Passagem 7A · Persona de apoio: React · Passo do [plano](06-plan.md)

Por instrução do dono, o passo se limita a implementar, rodar lint e build e conferir a aderência ao plano. **Nenhuma tela foi aberta, nada foi gravado em banco e o comportamento não foi exercitado.**

### O que mudou

| Arquivo (em `- Cristy web/src/pages/Consultas`) | Alteração |
|---|---|
| `dataConsulta.js` | `obterErroData` recebe a data original, opcional; se mantida, dispensa só o limite inferior. Data futura continua sendo erro |
| `ConsultaEditar/ConsultaEditar.jsx` | Guarda a data original; valida ao abrir, ao sair do campo, ao clicar em "Salvar" e antes do envio; mensagem abaixo do campo; data sem `required`; novo texto de ajuda; "Salvar" depende só da descrição (e de não estar salvando) |

Saíram da tela a regra antiga de 1 ano e o texto "Pode ser de até 1 ano atrás". O estado inicial da data passou de `new Date()` para texto vazio, formato que a função recebe. O cadastro chama a função sem data original, e `ConsultaNovo.jsx` não mudou.

| Situação (leitura do código) | Resultado esperado | CA |
|---|---|---|
| Abrir com data futura gravada | "A data da consulta não pode ser futura." | 13 |
| Abrir com data de mais de 5 anos | Sem mensagem; pode salvar mantendo a data | 10 |
| Trocar por outra data anterior ao limite | "A data da consulta não pode ser anterior a DD/MM/AAAA." | 03, 11 |
| Manter data futura e salvar | Mensagem e nenhum `PUT` | 14 |
| Vazia ou incompleta | "Informe a data da consulta." | 04 |

### Critérios

O código trata a parte de edição, na tela, de CA-02–04, 06–11, 13–15, 17 e 19. **Nenhum é dado como atendido.**

### Comandos e resultados

| Comando (em `- Cristy web`) | Resultado | Comparação com E1 | Evidência |
|---|---|---|---|
| `npm run lint` | Saída 0, **9 avisos** | Mesmos arquivos e mensagens; linhas deslocadas em `ConsultaEditar.jsx` (48 para 47) e, desde E4, em `ConsultaNovo.jsx` (53 para 55) | [lint](evidencias/E5/E5-web-lint.txt) |
| `npm run build` | Êxito, **433 módulos** | Um a mais que E1 (`dataConsulta.js`, de E4); igual a E4 | [build](evidencias/E5/E5-web-build.txt) |

### Desvios

- `dataConsulta.js`, não listado no plano para E5, foi alterado com autorização do dono.
- A conferência no banco do que foi ou não gravado, prevista no plano, foi adiada para as etapas 08 e 09. Não houve teste antes do código.
- Como no E4, a data é avaliada também no clique, e o campo recebeu `aria-invalid`, `aria-describedby` e `role="alert"` na mensagem.

Os `console.log`/`console.error`, os avisos de lint existentes e o erro da API só no console não mudaram (BK-04).

### Pendente para as etapas 08 e 09 (tela, API em `Cristy_CT001`)

Datas antigas e futuras preparadas por `UPDATE`; datas reais equivalentes às dos critérios (decisão L1 do plano).

- CA-02 a 04: mensagem ao sair do campo e ao salvar, sem requisição de gravação; incluir data parcialmente preenchida.
- CA-06 e 07: data simulada no console.
- CA-08 a 11 e 13 a 15, conferindo no banco o que foi ou não gravado.
- CA-10: voltar à data original depois de trocá-la faz a mensagem sumir.
- CA-17 e 19: texto de ajuda e desaparecimento da mensagem.
- "Salvar" desabilitado com descrição vazia ou só com espaços, e habilitado com data inválida.
- **Hipóteses a observar:** o aviso nativo do navegador pode se somar à mensagem na data incompleta; a mensagem que surge ou some pode deslocar os botões e perder o primeiro clique; se a carga da consulta falhar (já sem aviso hoje), sair do campo vazio mostrará "Informe a data da consulta.".

**Situação:** E5 segue para a revisão 7B.

---

## Revisão — E5: data na edição

> 08/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do código afetado, do [plano](06-plan.md), dos [critérios](03-criterios-de-aceite.md) e dos registros de lint e build

| Arquivo | Propósito da mudança |
|---|---|
| `src/pages/Consultas/dataConsulta.js` | Receber a data original e dispensar o limite inferior quando mantida |
| `ConsultaEditar/ConsultaEditar.jsx` | Aplicar a regra nova, exibir a mensagem e soltar "Salvar" da data |
| `07-execucao.md` e `evidencias/E5/E5-web-*.txt` | Registro da 7A |

**Intenção e mudança.** O código corresponde ao previsto para E5: usa a função de E4, guarda a data original, avisa ao abrir quando ela é futura e retira a data da condição de "Salvar". A alteração de `dataConsulta.js` foi autorizada pelo dono. Os acréscimos (avaliação no clique e atributos de acessibilidade) repetem o E4 e estão declarados. `docs/backlog.md` fica fora: não há diferença de conteúdo.

| Ponto de atenção (leitura do código) | Resultado |
|---|---|
| Data original mantida | Dispensa só o limite inferior; vazio é avaliado antes |
| Data futura | Sempre erro, inclusive se original; aparece ao abrir (CA-13, 14) |
| Mudar e voltar à original | Volta a ser aceita, pois a comparação é por valor, como na API; a mensagem anterior some ao sair do campo ou clicar em "Salvar" |
| "Salvar" | Desabilitado só ao salvar ou com descrição vazia ou em branco |
| Envio com data inválida | Barrado antes do `PUT` |
| Textos (CA-02–04, 13, 17) | Idênticos aos critérios, com data em `DD/MM/AAAA` |
| Recursos nativos | Data sem `required`, `min` ou `max`; a descrição mantém o `required` anterior |
| Cadastro (E4) | `ConsultaNovo.jsx` intacto; sem o segundo argumento, o limite inferior continua valendo |

**Evidência.** O [lint](evidencias/E5/E5-web-lint.txt) mantém os 9 avisos de [E1](evidencias/E1/E1-web-lint.txt), nos mesmos arquivos e mensagens, com as linhas deslocadas que a 7A aponta. O [build](evidencias/E5/E5-web-build.txt) conclui com 433 módulos e saída 0. Isso não prova comportamento: a tabela é conclusão de leitura e **nenhum CA está validado**. A tela e a conferência no banco, previstas no plano, ficam para as etapas 08 e 09.

**Riscos e validações pendentes.** A lista da 7A é adequada. Na edição o campo já vem preenchido; por isso, convém incluir o caso de apagar só o dia, o mês ou o ano da data carregada e confirmar "Informe a data da consulta." sem que o campo restaure o valor anterior (hipótese a observar). Com descrição vazia, o clique em "Salvar" não ocorre, e a mensagem de data depende da saída do campo; isso decorre do botão desabilitado previsto no plano.

**Recomendação: avançar.** O passo adere ao plano e aos critérios na leitura do código, e não há achado que exija correção. A recomendação não equivale a validação: um defeito de execução só aparecerá nas etapas 08 e 09. A decisão é do dono.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Aprovar o commit de E5 com os dois arquivos de código, o `07-execucao.md` e as duas evidências, sem o `backlog.md`? | Sim |

---

## Execução — E6: mesma data nas telas

> 09/12/2026 · Passagem 7A · Persona de apoio: React · Passo do [plano](06-plan.md)

Por instrução do dono, o passo se limita a implementar, rodar lint e build e conferir a aderência ao plano. **Nenhuma tela foi aberta e o comportamento não foi exercitado.**

### O que mudou

| Arquivo (em `- Cristy web/src/pages/Consultas`) | Alteração |
|---|---|
| `ConsultaDetalhada/ConsultaDetalhada.jsx` | A data é formatada em `pt-BR` com `timeZone: "UTC"`, como já faz a lista (`Consultas.jsx`) |

São três linhas acrescentadas. Lista, edição, cadastro, serviços e API não mudaram.

| Tela (leitura do código) | Como a data chega à exibição |
|---|---|
| Lista | `toLocaleDateString` com `timeZone: "UTC"`, sem alteração |
| Detalhe | Agora igual à lista; corrige a causa do dia anterior observado em T1 (BK-10) |
| Edição | Texto `AAAA-MM-DD` direto no campo `date`; o formato visível segue o navegador |

### Critérios

O código trata a exibição de CA-12 e CA-16. **Nenhum é dado como atendido.**

### Comandos e resultados

| Comando (em `- Cristy web`) | Resultado | Comparação com E1 | Evidência |
|---|---|---|---|
| `npm run lint` | Saída 0, **9 avisos** | Mesmos arquivos e mensagens; as linhas deslocadas em `ConsultaEditar.jsx` e `ConsultaNovo.jsx` vêm de E4 e E5; em `ConsultaDetalhada.jsx`, nada mudou | [lint](evidencias/E6/E6-web-lint.txt) |
| `npm run build` | Êxito, saída 0, **433 módulos** | Um a mais que E1 (`dataConsulta.js`, de E4); igual a E5 | [build](evidencias/E6/E6-web-build.txt) |

### Desvios

Nenhum em relação à alteração prevista. Não houve teste antes do código. A conferência de tela do plano fica para as etapas 08 e 09.

### Pendente para as etapas 08 e 09 (tela, API em `Cristy_CT001`, navegador em `pt-BR` e fuso de Brasília)

- CA-16: consulta de 01/12/2026 (massa de E1) mostra 01/12/2026 na lista, no detalhe e na edição; comparar com T1 de E1, em que o detalhe mostrava 30/11/2026.
- CA-12: consulta com 15/01/2027, preparada por `UPDATE`, aparece na lista e no detalhe com a data inalterada.

**Situação:** E6 segue para a revisão 7B.

---

## Revisão — E6: mesma data nas telas

> 09/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do código de exibição, do [plano](06-plan.md), dos [critérios](03-criterios-de-aceite.md) e dos registros de lint e build

| Arquivo | Propósito da mudança |
|---|---|
| `ConsultaDetalhada/ConsultaDetalhada.jsx` | Formatar a data da consulta em UTC |
| `07-execucao.md` e `evidencias/E6/E6-web-*.txt` | Registro da 7A |

**Intenção e mudança.** O plano previa para E6 uma única alteração, `timeZone: "UTC"` no detalhe, e o diff contém somente isso, em três linhas. A formatação fica igual à de `Consultas.jsx`, com o mesmo local `pt-BR` e a mesma opção. Como a API devolve a data como `AAAA-MM-DD` ([registro de E1](evidencias/E1/E1-api-http.txt)), `new Date` a interpreta como meia-noite UTC, e formatar em UTC preserva o dia. A mudança trata a causa observada em T1 de E1 (detalhe em 30/11 e lista em 01/12), descrita no BK-10, sem filtrar datas futuras nem mexer em outras telas, serviços ou API.

**Evidência.** O [lint](evidencias/E6/E6-web-lint.txt) termina com saída 0 e 9 avisos, com os mesmos arquivos e mensagens de [E1](evidencias/E1/E1-web-lint.txt); os dois de `ConsultaDetalhada.jsx` seguem nas linhas 13 e 33. O [build](evidencias/E6/E6-web-build.txt) conclui com 433 módulos e saída 0. Esses registros mostram que nada novo apareceu na verificação estática, não que a tela exibe o dia certo. **CA-12 e CA-16 continuam não validados.** Na edição, a leitura indica que o texto vai direto ao campo `date`, sem conversão de fuso; também falta observar.

**Riscos e validações pendentes.** A lista da 7A cobre os dois critérios. A validação precisa ocorrer em fuso negativo, como o de Brasília: em UTC ou em fuso positivo, o código antigo também mostraria o dia correto, e o teste não detectaria uma regressão. No CA-16, o formato visível do campo de edição depende do idioma do navegador, o que reforça usá-lo em `pt-BR`. A situação do BK-10 permanece "Aberto" até E7, conforme a decisão L2 do plano.

**Recomendação: avançar.** O passo adere ao plano e, na leitura do código, aos critérios CA-12 e CA-16, sem desvio nem achado que exija correção. A recomendação não equivale a validação, que fica para as etapas 08 e 09. O `docs/backlog.md` aparece como modificado, mas o diff não mostra alteração de conteúdo, apenas o aviso de fim de linha; não pertence a este passo. A decisão é do dono.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Aprovar o commit de E6 com `ConsultaDetalhada.jsx`, `07-execucao.md` e as duas evidências, sem o `backlog.md`? | Sim |

---

## Execução — E7: documentos

> 09/12/2026 · Passagem 7A · Passo do [plano](06-plan.md), só documentação

Os documentos passaram a descrever o que o código faz hoje, conferido por leitura antes da escrita. **O comportamento descrito não foi validado** (etapas 08 e 09), e os textos dizem isso.

### O que mudou

| Arquivo | Alteração |
|---|---|
| `docs/regras.md` | RN-11 reescrita (regra, camadas, mensagens nas telas); RN-27 e RN-30 ajustadas; aviso de prazo e data de releitura |
| `docs/backlog.md` | BK-02 e BK-10 em "Em validação"; BK-26 sem o texto de ajuda; anotação no BK-03 (autorizada pelo dono); aviso de prazo e ressalva sobre o BK-10 reproduzido |
| `docs/product.md` | Aviso de prazo, linha da data, nota sobre a checagem das telas e pergunta 3 marcada como respondida |
| `docs/architecture.md` | Formato e intervalo de `dataConsulta` no contrato; fluxos de cadastro e edição |
| `docs/ui.md` | Campo de data, data no detalhe, retorno de erro e pendências |
| `docs/index.md` | Aviso de prazo; no checklist, decisão e pedido marcados e novo item de validação |
| `README.md` | Aviso de prazo |

Nas linhas de evidência dos trechos editados, os números de linha foram atualizados para o código atual.

### Critérios

E7 não atende nenhum CA; trata o item de documentação do critério de pronto.

### Comandos e resultados

| Verificação | Resultado | Evidência |
|---|---|---|
| Busca pela regra antiga nos sete documentos | 3 ocorrências, todas legítimas: a situação do BK-02, o "defeito original" no BK-02 (passado) e a data de leitura em `regras.md`. Nenhuma descreve a regra antiga como vigente | [busca](evidencias/E7/E7-busca.txt) |
| Conferência dos links locais (arquivo e título da seção) | **236 conferidos, 0 quebrados**; links externos não conferidos | [links](evidencias/E7/E7-links.txt) |

Não há código neste passo, por isso não houve build nem lint. A conferência usou um script temporário fora do repositório.

### Desvios

- Além do plano, com autorização do dono, a anotação no BK-03.
- `docs/index.md`: o checklist do dono foi marcado em dois itens (regra decidida e correção pedida).
- A busca encontra só os termos listados no arquivo de evidência; não substitui a leitura dos documentos pelo dono.

### Pendências

- Referências de arquivo e linha em trechos sem relação com a regra (RN-12 a RN-14, RN-17, RN-20, RN-24 e RN-26; BK-06, BK-15, BK-18, BK-22 e BK-27) podem estar deslocadas pelo código da demanda. Não foram alteradas.
- `docs/personas/aspnet-core.md` usa a data da consulta como exemplo de pergunta em aberto. Está fora da lista do plano e não foi alterado.
- BK-02 e BK-10 só são concluídos na etapa 10 (decisão L2 do plano).

**Situação:** E7 segue para a revisão 7B.

**Ajuste pós-revisão (09/12/2026, achado A1):** o aviso de `backlog.md` passou a citar também a parte do BK-03 observada na T2 do E1.

---

## Revisão — E7: documentos

> 09/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do código citado, do [plano](06-plan.md) e dos registros da 7A

| Arquivos | Propósito |
|---|---|
| `docs/regras.md`, `docs/backlog.md`, `docs/product.md` | Regra de data nova, situação de BK-02 e BK-10, prazo; anotação no BK-03 |
| `docs/architecture.md`, `docs/ui.md` | Contrato, fluxos de cadastro e edição, telas |
| `docs/index.md`, `README.md` | Aviso de prazo e checklist |
| `07-execucao.md`, `evidencias/E7/E7-*.txt` | Registro da 7A |

**Intenção e mudança.** Os sete documentos do plano foram atualizados e o diff se mantém no assunto da demanda. A anotação no BK-03 está autorizada, e o fluxo de cadastro em `architecture.md` acompanha o de edição. Conferem com o código o intervalo, a mensagem da API, o conversor, o `TimeProvider`, os textos das telas, a condição de "Salvar", a formatação em UTC e as linhas citadas na RN-11, RN-27, RN-30, BK-02, BK-03, BK-10 e BK-26. BK-02 e BK-10 estão "Em validação", e nenhum trecho declara a mudança validada.

**Evidência.** A [busca](evidencias/E7/E7-busca.txt) lista três ocorrências legítimas. O [registro de links](evidencias/E7/E7-links.txt) informa 236 conferidos e nenhum quebrado, mas traz só o resumo, sem o script; não foi refeito. Não houve build, lint nem execução.

**Desvios e pendências.**

- **A1:** o aviso em `backlog.md` diz que a única exceção à leitura estática é o BK-10. A T2 de E1 também observou o cadastro aceitar 1018 caracteres pela tela, o que confirma em execução parte do BK-03 (limite de descrição inoperante).
- A lista de referências deslocadas da 7A omite a RN-16 (`ConsultaDetalhada.jsx:100-111`). As demais, como RN-12 e RN-14, de fato não apontam mais para as linhas certas.
- `index.md`: os dois itens marcados correspondem a fatos (critérios aprovados e correção pedida), mas o checklist é de revisão do dono.
- `personas/aspnet-core.md` ainda aponta a regra de data como pergunta em aberto, agora respondida.

**Recomendação: corrigir.** O ajuste é pequeno: reescrever a frase de A1, citando a observação do BK-03. Feito isso, o passo pode avançar sem nova revisão ampla. As referências deslocadas e a persona podem ficar para a etapa 10. A recomendação não equivale a validação, que cabe às etapas 08 e 09; a decisão é do dono.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Corrigir A1 antes do commit? | Sim, só essa frase |
| L2 | Manter as duas marcas em `index.md`? | Sim, se o dono confirmar |
| L3 | Referências deslocadas e `aspnet-core.md`? | Tratar na etapa 10 |
| L4 | Após A1, aprovar o commit de E7 com os sete documentos, o `07-execucao.md` e as duas evidências? | Sim |

---

## Execução — E2 (correção): registro do TimeProvider

> 09/12/2026, 23h45 de Brasília · Passagem 7A · Persona de apoio: ASP.NET Core · Passo do [plano](06-plan.md) · Testes autorizados pelo dono

### Necessidade

A API do repositório não subia em `Development`, o ambiente dos dois perfis do `launchSettings.json`. A correção não é um ajuste só para testar: sem ela o produto não inicia nesse ambiente, e não há Swagger nem tela com o código da demanda. Por isso ela permanece.

`TimeProvider.System` estava registrado como `Scoped` (alteração do E2). O Kestrel, que é singleton, também pede um `TimeProvider` ao contêiner, e um singleton não pode consumir um serviço `Scoped`. Em `Development`, o contêiner valida isso ao ser montado e a API encerra com `Cannot consume scoped service 'System.TimeProvider' from singleton`. Em `Production` não há essa validação, o que permitiu os testes HTTP do [relatório do E8](evidencias/E8/E8-api-relatorio.md) sob contorno.

### Como passou

- `dotnet build` não detecta: a falha só ocorre ao montar os serviços, em execução.
- A 07 não subia a API: a verificação prevista no plano para E2 foi adiada para a etapa 08, por instrução do dono, e a 7B conferiu só leitura e build, deixando a injeção do relógio como não provada.

### O que mudou

| Arquivo | Alteração |
|---|---|
| `Cristy.API/Program.cs` | `AddScoped(_ => TimeProvider.System)` passou a `AddSingleton(TimeProvider.System)`; comentário mantido |

Nenhuma outra linha de código mudou. Não há migration, mudança de contrato nem de regra.

### Comandos e resultados

| Comando ou verificação | Resultado | Evidência |
|---|---|---|
| `dotnet build "./- Cristy Back.slnx" --no-incremental`, antes | 0 erros, 14 avisos | [build antes](evidencias/E2/E2c-dotnet-build-antes.txt) |
| `dotnet run --no-build --launch-profile http`, antes | **Falhou**: API não sobe (falha reproduzida) | [subida antes](evidencias/E2/E2c-api-subida-antes.txt) |
| Mesmo build, depois | 0 erros, 14 avisos, nos mesmos arquivos, linhas e códigos | [build](evidencias/E2/E2c-dotnet-build.txt) |
| Mesma subida, depois | No ar em `Development`; só o aviso de redirecionamento HTTPS | [subida](evidencias/E2/E2c-api-subida.txt) |
| `/swagger/index.html`, `/swagger/v1/swagger.json`, `/openapi/v1.json` | 200 nos três | [esquema](evidencias/E2/E2c-api-schema.txt) |

A API usou `ConnectionStrings__Default` derivada da configuração local, trocando só o nome do banco. Antes da primeira escrita, as sessões SQL do processo estavam apenas em `Cristy_CT001`. Hoje 09/12/2026 (já 10/12 em UTC); limite 09/12/2021. Detalhes: [HTTP](evidencias/E2/E2c-api-http.txt) e [banco](evidencias/E2/E2c-api-banco.txt).

| Caso | `dataConsulta` | Obtido | Resultado |
|---|---|---|---|
| Listar | — | 200 | Aprovado |
| Cadastro, data válida | 2026-12-09 | 200; uma linha nova (id 10) | Aprovado |
| Cadastro, amanhã | 2026-12-10 | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| Cadastro, véspera do limite | 2021-12-08 | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| Cadastro, data vazia | `""` | 400 com a mensagem do intervalo; banco inalterado | Aprovado |
| Edição do id 10, data vazia | `""` | 400 com a mensagem do intervalo; banco inalterado | Aprovado |

A mensagem foi "A data da consulta deve estar entre 09/12/2021 e hoje.". O recorte toca CA-01, 05, 07 (pela hora real) e 20, sem dá-los como atendidos: a validação é da etapa 08.

No Swagger, `dataConsulta` segue `string`/`date`. Em `/openapi/v1.json`, os dois pedidos trazem só `format: date`, sem `type`. Isso confirma, agora no código do repositório, a hipótese levantada no E3; não foi alterado.

### Estado deixado

Em `Cristy_CT001` ficou a consulta 10 ("Teste CT001 E2c"); as de 1 a 9 não mudaram. As contagens do banco `Cristy`, lidas antes e depois, são iguais. Processos iniciados encerrados e porta 5219 livre. Os arquivos `E8-api-*` não foram alterados.

### Desvios

- O `AGENTS.md` pede serviços novos como `Scoped`, e o E2 seguiu essa convenção. `TimeProvider` é exceção porque o framework também o consome em singleton.
- Não houve teste automatizado: o projeto não tem. A falha foi reproduzida antes da alteração e conferida depois.

### Não verificado

- Nenhuma tela.
- Perfil `https` e ambiente `Production` depois da correção.
- Os demais cenários do E8 em `Development`, e CA-06 a 08 com relógio simulado, que não foram repetidos.
- Data vazia foi a única forma do CA-20 repetida.

**Situação:** a correção segue para a revisão 7B.

---

## Revisão — E2 (correção): registro do TimeProvider

> 09/12/2026 · Passagem 7B · Persona: Tech Lead · Somente leitura do diff, do [plano](06-plan.md) e das evidências `E2c-*`; nada foi executado

| Arquivo | Propósito |
|---|---|
| `Cristy.API/Program.cs` | Registrar o relógio como `Singleton` (uma linha) |
| `07-execucao.md` e sete evidências `E2c-*` | Registro da 7A |

**Intenção e mudança.** A intenção era fazer a API voltar a subir em `Development` sem alterar a regra de data. O diff troca `AddScoped(_ => TimeProvider.System)` por `AddSingleton(TimeProvider.System)` e nada mais em código. O `Singleton` é o tempo de vida adequado: o objeto é uma instância única, sem estado por requisição, e a `ConsultaAplicacao`, que é `Scoped`, pode consumi-lo. A mudança continua dentro do que o plano previa para E2 (`Program.cs`, `TimeProvider`). A exceção à convenção `Scoped` do `AGENTS.md` está declarada e justificada.

**Evidência.** A [subida anterior](evidencias/E2/E2c-api-subida-antes.txt) mostra a falha com a exceção esperada, e a [posterior](evidencias/E2/E2c-api-subida.txt), a API no ar em `Development`. Os builds [antes](evidencias/E2/E2c-dotnet-build-antes.txt) e [depois](evidencias/E2/E2c-dotnet-build.txt) têm 0 erros e linhas de aviso idênticas. O [HTTP](evidencias/E2/E2c-api-http.txt) registra o cadastro válido, quatro recusas com a mensagem do intervalo (três no cadastro, uma na edição) e a listagem; o [banco](evidencias/E2/E2c-api-banco.txt) mostra só a linha 10 nova em `Cristy_CT001`, as de 1 a 9 iguais e as contagens de `Cristy` inalteradas. O [esquema](evidencias/E2/E2c-api-schema.txt) responde 200 nos três endereços. Não encontrei credenciais nos arquivos `E2c-*`. Com isso, ficam provadas em execução a injeção do relógio e a resolução do fuso, que a revisão do E2 deixara em aberto.

**Recomendação: avançar.** A correção resolve a falha com o menor diff possível e não há ajuste a pedir. A recomendação não valida critérios de aceite. Continuam sem verificação as telas, o perfil `https`, `Production` depois da troca, CA-06 a 08 com relógio simulado e os demais cenários do E8 em `Development`. O [relatório do E8](evidencias/E8/E8-api-relatorio.md) ainda descreve a falha de subida; a etapa 08 precisa registrar que ela foi corrigida e decidir o que repetir sem o contorno. Como os arquivos `E8-api-*` não fazem parte deste passo, o link da entrada 7A para esse relatório só funcionará depois que ele for commitado.

| Nº | Pergunta | Recomendação |
|---|---|---|
| L1 | Aprovar o commit da correção com `Program.cs`, `07-execucao.md` e as sete evidências `E2c-*`, sem os `E8-api-*`? | Sim; os `E8-api-*` entram no commit da etapa 08 |
