# 04 — Exploração do repositório · CT-001 Datas da consulta

> 08/12/2026 · Prioridade alta, prazo **01/01/2027** · Etapa 04, somente leitura

**Recorte:** o caminho da data da consulta (cadastro, edição, lista, detalhe, exclusão) na API, nos DTOs, na entidade, no banco e nos serviços e telas da web, mais o comportamento atual para descrição de 1000 caracteres ou mais. Fontes: `01-entendimento.md` e `03-criterios-de-aceite.md`, `AGENTS.md`, `docs/architecture.md`, o código citado e, para conferência cruzada, `docs/regras.md` (seção RN-11 e RN-14). Não foram lidos a história rica nem outros documentos de etapa. Nada foi executado.

Convenção das referências: `arquivo:linha`, com caminho a partir de `C:\- Cristy`. Onde a afirmação é inferência a partir do código, está marcada como **hipótese**.

---

## 1. Visão geral do sistema

Monorepositório com API ASP.NET Core 10 (`- Cristy Back`, EF Core 10 sobre SQL Server) e web React 19 com Vite (`- Cristy web`), que conversam por HTTP sem prefixo `/api` e sem autenticação (`docs/architecture.md:3,5,103`). Há cadastro, consulta, edição e inativação de pacientes, dentistas e consultas. Não há processamento por IA nem login (`docs/architecture.md:5`). Não há testes automatizados (`AGENTS.md:75`): nenhum projeto de teste em `- Cristy Back` (os quatro `.csproj` são de produção) e nenhum script de teste em `- Cristy web/package.json:6-11`.

A entidade Consulta tem: `DataConsulta` (tipo `DateOnly`), `PacienteId`, `DentistaId`, `Descricao`, `HistoricoProcessado`, `InformacoesRelevantes` e `Status` (`- Cristy Back\Cristy.Dominio\Entidades\Consulta.cs:8-16`).

## 2. Partes, tecnologias e responsabilidades

| Parte         | Arquivos principais                                                            | Responsabilidade para a demanda                                               |
| ------------- | ------------------------------------------------------------------------------ | ----------------------------------------------------------------------------- |
| Controller    | `- Cristy Back\Cristy.API\Controllers\ConsultaController.cs`                   | Recebe HTTP e devolve texto de erro em 400 ou 404                             |
| Aplicação     | `- Cristy Back\Cristy.Aplicacao\ConsultaAplicacao.cs`                          | Regras de data e descrição (`ValidacaoGeral`), mapeamento manual entidade/DTO |
| DTOs          | `- Cristy Back\Cristy.Aplicacao\Models\Consulta\Requisicao\` e `...\Resposta\` | Transporte de `DataConsulta`                                                  |
| Domínio       | `- Cristy Back\Cristy.Dominio\Entidades\Consulta.cs`                           | Entidade                                                                      |
| Repositório   | `- Cristy Back\Cristy.Repositorio\ConsultaRepositorio.cs`                      | Lista e obtém consultas com paciente e dentista                               |
| Mapeamento EF | `- Cristy Back\Cristy.Repositorio\Configurations\ConsultaConfigurations.cs`    | Coluna `Data Consulta`, tipo `date`; `Descricao` obrigatória sem limite       |
| Banco         | `- Cristy Back\Cristy.Repositorio\Migrations\20261101051042_Initial.cs`        | `Data Consulta` `date` (linha 56); `Descricao` `nvarchar(max)` (linha 59)     |
| Composição    | `- Cristy Back\Cristy.API\Program.cs`                                          | Registro de serviços; sem configuração de JSON nem de fuso (linhas 13-57)     |
| Serviço web   | `- Cristy web\src\services\ConsultaAPI.js`, `client.js`                        | Monta envelope e URL; `client.js` fixa `http://localhost:5219`                |
| Telas         | `- Cristy web\src\pages\Consultas\`                                            | `ConsultaNovo`, `ConsultaEditar`, `ConsultaDetalhada`, `Consultas` (lista)    |
| Rotas         | `- Cristy web\src\App.jsx:29-32`                                               | `/consultas`, `/consulta/novo`, `/consulta/editar`, `/consulta/detalhes`      |

## 3. Conexões e fluxos existentes

### 3.1 Cadastro

1. `ConsultaNovo.jsx:87-96`: campo `type="date"`, estado `dataDaConsulta` inicia vazio (linha 12). O texto de ajuda atual é "Insira data de nascimento do dentista" (linha 98).
2. `ConsultaNovo.jsx:61` chama `ConsultaAPI.CadastrarAsync`, que envia `dataConsulta: dataDaConsulta` (`ConsultaAPI.js:4-13`).
3. `ConsultaController.cs:16-21` chama `CadastrarAsync`. `ConsultaAplicacao.cs:57` valida existência; `:59-65` monta a entidade; `:67` chama `ValidacaoGeral`.
4. `ValidacaoGeral` (`ConsultaAplicacao.cs:112-136`): compara só o ano com `DateOnly.FromDateTime(DateTime.Now).Year` (linhas 114 e 120). Lança `Data invalida, deve ser do ano vigente...` se o ano for menor. Não há teste de futuro nem de mês ou dia.
5. Grava com `_consultaRepositorio.CadastrarAsync` (`ConsultaAplicacao.cs:69`). Coluna `date`.

**Validação na tela de cadastro:** `ConsultaNovo.jsx:25-32` declara `isFormValid` como `async`, então retorna Promise. `handleSubmit` testa `if (isFormValid())` (linha 60), sempre verdadeiro. O botão usa `disabled={!isFormValid()}` (linha 181), que nunca desabilita. A data não tem `min` nem `max` (linhas 87-96). Esse padrão é o que `AGENTS.md:69` proíbe copiar.

### 3.2 Edição

1. `ConsultaEditar.jsx:63-80` carrega `ConsultaAPI.BuscarPorIdAsync(id)` e grava `consulta.dataConsulta` (string `AAAA-MM-DD`) direto no campo (linha 70).
2. `ConsultaEditar.jsx:25-27` calcula o limite como `hoje` menos um ano (`setFullYear(hoje.getFullYear() - 1)`). `:29` converte a data do campo com `new Date(dataConsulta + "T00:00:00")`. `:31-37` exige `dataZerada >= dataLimite && dataZerada <= hoje && descricao.trim().length > 0`.
3. `ConsultaEditar.jsx:145` desabilita "Salvar" quando `!isFormValid()`, sem mensagem de erro. Por isso, uma consulta fora da janela de um ano não pode ter só a descrição alterada na tela.
4. `ConsultaEditar.jsx:53` chama `AtualizarAsync({id, dataConsulta, descricao})`, que envia `dataConsulta` (`ConsultaAPI.js:28-35`).
5. `ConsultaController.cs:44-48` chama `AtualizarAsync`. `ConsultaAplicacao.cs:37-43` monta a entidade e chama `ValidarAtualizar` (`:137-145`), que chama `ValidacaoGeral` (`:139`), a mesma regra de ano vigente. Depois `:46` busca a consulta e `:48-50` grava data e descrição.

### 3.3 Lista e detalhe

- **Lista:** `Consultas.jsx:50` chama `ListarAsync(true)`. `ConsultaAplicacao.cs:23-31` mapeia `DataConsulta` para `ConsultaResumoDTO`. `ConsultaRepositorio.cs:10-18` ordena por `Id`, não por data. `Consultas.jsx:107-114` exibe com `new Date(consulta.dataConsulta).toLocaleDateString("pt-BR", { timeZone: "UTC" })`.
- **Detalhe:** `ConsultaDetalhada.jsx:27-28` chama `BuscarPorIdAsync`. `ConsultaDetalhada.jsx:69-72` exibe com `new Date(consultaExibir.dataConsulta).toLocaleDateString("pt-BR")`, **sem** `timeZone: "UTC"`. A convenção de `AGENTS.md:65` pede `timeZone: "UTC"` em datas sem hora.
- **Hipótese (constatada no código, não reproduzida):** a string `AAAA-MM-DD` é lida como UTC meia-noite pela linguagem JavaScript. Em fuso UTC-3, o detalhe mostraria o dia anterior. Este é o BK-10 (`docs/regras.md:507`). Na lista, o `timeZone: "UTC"` evita o problema.

### 3.4 Exclusão (inativação)

`Consultas.jsx:25-35` chama `DefinirSituacaoAsync(id, false)`. `ConsultaController.cs:58-69` chama `ConsultaAplicacao.DefinirSituacaoAsync` (`ConsultaAplicacao.cs:93-100`), que **não chama** `ValidacaoGeral`. Assim, excluir não confere data, como `docs/regras.md:255` registra.

### 3.5 Por onde a data trafega

| Ponto | Forma | Formato | Fuso | Arquivo:linha |
|---|---|---|---|---|
| Campo de cadastro | valor do `input type="date"` | `AAAA-MM-DD` | nenhum (string) | `ConsultaNovo.jsx:87-96` |
| Campo de edição | valor do `input type="date"` | `AAAA-MM-DD` | nenhum (string) | `ConsultaEditar.jsx:98-108` |
| Envelope de cadastro | `dataConsulta` no JSON | string | nenhum | `ConsultaAPI.js:7` |
| Envelope de edição | `dataConsulta` no JSON | string | nenhum | `ConsultaAPI.js:32` |
| Entrada da API | `DateOnly` nos DTOs | esperado `AAAA-MM-DD` (padrão de `System.Text.Json`, não configurado em `Program.cs`) | nenhum | `ConsultaCadastrarDTO.cs:8`, `ConsultaAtualizarDTO.cs:6` |
| Entidade | `DateOnly` | — | nenhum | `Consulta.cs:8` |
| Banco | `date` | `AAAA-MM-DD` | nenhum | `Initial.cs:56`; `ConsultaConfigurations.cs:13` |
| Saída da API | `DateOnly` nos DTOs | `AAAA-MM-DD` (esperado) | nenhum | `ConsultaRespostaDTO.cs:10`, `ConsultaResumoDTO.cs:8` |
| Exibição na lista | `Date` JS, `timeZone: "UTC"` | `dd/mm/aaaa` | UTC | `Consultas.jsx:107-114` |
| Exibição no detalhe | `Date` JS, sem `timeZone` | `dd/mm/aaaa` | local do navegador | `ConsultaDetalhada.jsx:69-72` |
| Campo de edição ao carregar | string direta | `AAAA-MM-DD` | nenhum | `ConsultaEditar.jsx:70` |

O código não converte a data em nenhum ponto para `DateTime` ou `DateTimeOffset`. Não há `TimeZoneInfo`, `UtcNow` nem `America/Sao_Paulo` em `- Cristy Back` (busca em `*.cs`).

### 3.6 Como o "hoje" é obtido

| Local | Fonte | Fuso | Arquivo:linha |
|---|---|---|---|
| API, cadastro e edição | `DateTime.Now` do host | o do servidor (não configurado) | `ConsultaAplicacao.cs:114` |
| Tela de edição | `new Date()` do navegador, zerado | o do navegador | `ConsultaEditar.jsx:22-23,25-27` |
| Tela de cadastro | nenhum (não há "hoje") | — | `ConsultaNovo.jsx` |

Não há "hoje" de Brasília em nenhum ponto de `- Cristy Back` nem de `- Cristy web/src` (busca por `TimeZone`, `Brasil` e `Sao_Paulo`). Os únicos `timeZone` da web estão em `Consultas.jsx:111`, `Pacientes.jsx:114` e `Dentistas.jsx:116`, todos com `"UTC"`.

### 3.7 Como o erro da API chega à tela

1. A API devolve texto puro. `ConsultaController.cs:25`, `:39`, `:53`, `:67` e `:104` usam `ex.InnerException?.Message ?? ex.Message` como corpo de 400 ou 404.
2. `ConsultaAPI.js:14-17` e `:36-39` registram no console e relançam o erro. `ConsultaAPI.js:46-47` faz o mesmo na leitura.
3. As páginas capturam só no console: `ConsultaNovo.jsx:64-66`, `ConsultaEditar.jsx:56-58`, `ConsultaDetalhada.jsx:29-31`, `Consultas.jsx:30-32` e `:53-56`. Nenhuma mensagem chega ao usuário. Isso coincide com BK-04 (`docs/backlog.md:84`) e com `docs/architecture.md:155`.
4. Na tela de cadastro, o envio sempre é tentado (item 3.1). Se o servidor recusa, a tela só continua aberta, sem aviso.
5. Na tela de edição, a recusa de data ocorre antes do envio: "Salvar" fica desabilitado, sem texto (`ConsultaEditar.jsx:145`).

### 3.8 Descrição com 1000 caracteres ou mais

- **Web, cadastro:** o limite `descricao.trim().length < 1000` está em `ConsultaNovo.jsx:30`, dentro de `isFormValid`. Como `isFormValid` é `async` e nunca barra o envio (item 3.1), o texto é enviado mesmo com 1000 ou mais caracteres. Não há `maxLength` no campo (`ConsultaNovo.jsx:102-113`).
- **Web, edição:** não há limite. `ConsultaEditar.jsx:35` só exige que `trim()` não esteja vazio.
- **API:** `ConsultaAplicacao.cs:132-135` só recusa vazio (`IsNullOrEmpty`), sem limite de tamanho.
- **Banco:** `Descricao` é `nvarchar(max)` (`Initial.cs:59`). `ConsultaConfigurations.cs:14` não define `HasMaxLength`.
- **Hipótese:** com 1000 ou mais caracteres, o cadastro e a edição seguem para a API e são gravados. Isso não foi executado. O CA-18 da etapa 03 declara esse comportamento como não verificado.

## 4. Arquivos, contratos e testes de referência

**Contratos (HTTP, DTO, esquema):**

| Contrato | Definido em | Consumidor |
|---|---|---|
| `POST /Consulta/Cadastrar` (`dataConsulta`, `pacienteId`, `dentistaId`, `descricao`) | `ConsultaCadastrarDTO.cs:6-12` | `ConsultaAPI.js:4-18` |
| `PUT /Consulta/Atualizar` (`id`, `dataConsulta`, `descricao`) | `ConsultaAtualizarDTO.cs:3-10` | `ConsultaAPI.js:28-40` |
| `GET /Consulta/Listar?Ativo=` (resumo) | `ConsultaResumoDTO.cs:5-14` | `Consultas.jsx:50` |
| `GET /Consulta/Obter/{Id}` | `ConsultaRespostaDTO.cs:6-20` | `ConsultaEditar.jsx:68`, `ConsultaDetalhada.jsx:27` |
| `PUT /Consulta/DefinirSituacao/{Id}?Ativo=` | `ConsultaController.cs:58-69` | `ConsultaAPI.js:50-58` |
| Esquema `Consultas` | `Initial.cs` e `ConsultaConfigurations.cs` | EF Core |

Observações de contrato, sem julgamento:
- `ConsultaController.cs:96` declara `ActionResult<IEnumerable<ConsultaRespostaDTO>>` na listagem, mas devolve `ConsultaResumoDTO`. `docs/architecture.md:124` já registra o desencontro com o OpenAPI.
- `client.js:9` envia `Content-Type: application/json:charset=UTF-8`, com `:` no lugar de `;`. Não se verificou o efeito.
- `ConsultaAplicacao.cs:95` diz "Paciente não encontrado" ao excluir uma consulta.

**Testes de referência:** nenhum. Não há projeto de teste em `- Cristy Back` nem arquivo `*.test.*` ou `*.spec.*` em `- Cristy web/src`, e `- Cristy web/package.json:6-11` tem só `dev`, `build`, `lint` e `preview`. A verificação prevista é `dotnet build`, `npm run lint` e `npm run build`, mais exercitar pelo Swagger ou pela tela (`AGENTS.md:73-89`).

**Arquivos lidos:** `AGENTS.md`; `docs/architecture.md`; `docs/regras.md` (RN-11, RN-14, RN-30, cruzamento); `ConsultaAplicacao.cs`; `ConsultaController.cs`; `ConsultaCadastrarDTO.cs`; `ConsultaAtualizarDTO.cs`; `ConsultaRespostaDTO.cs`; `ConsultaResumoDTO.cs`; `Consulta.cs`; `ConsultaConfigurations.cs`; `ConsultaRepositorio.cs`; `Program.cs`; `Initial.cs` (trecho com `DataConsulta` e `Descricao`); `ConsultaNovo.jsx`; `ConsultaEditar.jsx`; `ConsultaDetalhada.jsx`; `Consultas.jsx`; `ConsultaAPI.js`; `client.js`; `App.jsx` (busca por `consulta`); `package.json`.

## 5. Relação com os artefatos 01 e 03

| Afirmação do documento | O que o código mostra | Situação |
|---|---|---|
| 01: a API aceita só o ano vigente ou posterior | `ConsultaAplicacao.cs:114,120-123`; futuro é aceito | Confirmado |
| 01: o cadastro aceita qualquer data, e a validação própria não funciona | `ConsultaNovo.jsx:25-32,60,181`; sem `min`/`max` (`:87-96`) | Confirmado |
| 01: a edição aceita de um ano atrás até hoje | `ConsultaEditar.jsx:25-27,33-34,110-111` | Confirmado |
| 01: o detalhe pode exibir um dia antes (hipótese) | `ConsultaDetalhada.jsx:69-72` sem UTC; a lista tem UTC (`Consultas.jsx:111`) | Causa provável no código; não reproduzida |
| 01: a exclusão não muda (hipótese) | `ConsultaAplicacao.cs:93-100` não valida data | Confirmado |
| 03 CA-01 e CA-02 (cadastro, futuro barrado com mensagem) | Hoje não há mensagem de data futura nem bloqueio na tela de cadastro | Divergente (código atual) |
| 03 CA-10 (edição de consulta de 2020 só com descrição) | A API recusa (`ConsultaAplicacao.cs:120-123`) e a tela desabilita "Salvar" (`ConsultaEditar.jsx:145`) | Divergente (código atual) |
| 03 CA-12 (consulta de 2027 aparece na lista e no detalhe) | Lista e detalhe não filtram por data (`ConsultaRepositorio.cs:10-18`) | Compatível |
| 03 CA-16 (01/12/2026 igual nas três telas) | Lista com UTC; detalhe sem; edição com string direta | Divergente no detalhe (hipótese acima) |
| 03 CA-17 (texto "Informe uma data entre...") | Texto atual: "Insira data de nascimento do dentista" (`ConsultaNovo.jsx:98`) e "Data limite -> ... Pode ser de até 1 ano atrás" (`ConsultaEditar.jsx:110-111`) | Divergente |
| 03 CA-18 (descrição de 1000 ou mais caracteres) | Ver item 3.8 | Não verificado (código sugere envio e gravação) |
| 01 D2 (hoje de Brasília na API) | `DateTime.Now` do host (`ConsultaAplicacao.cs:114`) | Divergente |
| 01 D5 (hoje de Brasília na tela) | `new Date()` do navegador (`ConsultaEditar.jsx:22`); cadastro não tem "hoje" | Divergente |
| 01 D6 (mensagem clara para data inválida) | Nenhuma mensagem de erro de data chega à tela (item 3.7) | Divergente |
| 01, AGENTS.md:65: datas sem hora com `timeZone: "UTC"` | `ConsultaDetalhada.jsx:69-72` não segue | Divergente |
| 03 CA-17: cadastro não mostra "Insira data de nascimento do dentista" | Está em `ConsultaNovo.jsx:98` | Divergente |

Consistência entre documentos: `docs/regras.md:248-263` (RN-11) e `docs/architecture.md:178-181` descrevem o mesmo comportamento atual de data que o código mostra.

## 6. Lacunas e pontos a confirmar

- **L1. Fuso do servidor.** `ConsultaAplicacao.cs:114` usa `DateTime.Now`, que depende do fuso do host onde a API roda. Não se verificou esse fuso nem a configuração de publicação. *Recomendação:* confirmar o fuso do host (ou do banco de teste) antes de qualquer comparação com o horário de Brasília.
- **L2. Consultas já gravadas.** Não se sabe se há consultas com data futura ou com mais de 5 anos. Não há acesso ao banco nesta etapa. *Recomendação:* o dono consulta o banco por leitura, sem alterar dados, ou confirma que a massa de teste basta.
- **L3. Detalhe (BK-10).** A causa está no código (item 3.3), mas o efeito não foi observado. *Recomendação:* observar a tela com o navegador em horário de Brasília antes de fechar a hipótese.
- **L4. Descrição de 1000 ou mais caracteres (CA-18).** O comportamento atual foi inferido do código (item 3.8). *Recomendação:* observar com massa de teste, sem dados reais, antes da alteração, como o CA-18 pede.
- **L5. Serialização de `DateOnly`.** Espera-se `AAAA-MM-DD`, mas não há configuração de JSON em `Program.cs`. *Recomendação:* conferir a resposta de `Consulta/Obter` pelo Swagger (`AGENTS.md:87`).
- **L6. "Hoje" de Brasília.** Não existe em código; a API usa o host e a edição, o navegador. Não se sabe qual fonte o dono espera para a tela de cadastro, que hoje não tem "hoje" (`ConsultaNovo.jsx`). Pergunta para a etapa 05.
- **L7. Mensagem do cadastro.** `ConsultaNovo.jsx:98` diz "Insira data de nascimento do dentista". O texto novo está decidido em D3 (01), mas não se verificou se a tela de cadastro mostra mais algum texto de data.
- **L8. Erro sem visibilidade.** Nenhuma tela mostra erro da API (item 3.7). O texto da API não é lido em nenhum ponto. Não se verificou se o axios em `client.js` tem interceptor (não há).
- **L9. Edição fora da janela.** A tela desabilita "Salvar" quando a data está fora de um ano (`ConsultaEditar.jsx:145`). Não se verificou se a API aceitaria a mesma data, porque ela recusa por ano (`ConsultaAplicacao.cs:120-123`).
- **L10. Exclusão e validação.** `DefinirSituacaoAsync` não chama `ValidacaoGeral` (`ConsultaAplicacao.cs:93-100`). Confirmado no código; a demanda não o menciona.
- **L11. Fora do recorte, observado.** `Consultas.jsx:159-161` lê `consultaSelecionado.nome`, campo que `ConsultaResumoDTO` não tem, então o modal de exclusão não mostra o nome (documentado em `docs/regras.md:399`, BK-11). `ConsultaAplicacao.cs:95` tem mensagem de paciente em consulta.
- **L12. Ordenação da lista.** `ConsultaRepositorio.cs:17` ordena por `Id`. A demanda não pede ordem, mas o CA-12 e o CA-16 exibem datas, não ordem.

**Não verificado:**
- Nada foi executado: nem build, lint, Swagger ou tela.
- O banco e os dados reais não foram consultados.
- Não se leu `BaseRepositorio.cs`, o DTO de paciente e o de dentista (fora do recorte), nem `docs/product.md`, `docs/ui.md` e `docs/backlog.md` além das linhas citadas por `regras.md`.
- O efeito do `Content-Type` malformado (`client.js:9`) não foi verificado.
- O formato exato que o ASP.NET usa para `DateOnly` na entrada e na saída não foi conferido em execução (L5).

**Próxima etapa:** 05, análise de impacto e riscos.
