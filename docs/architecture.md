# Arquitetura

Monorepositório com um back-end ASP.NET Core (`- Cristy Back`) e um front-end React (`- Cristy web`), que conversam por HTTP. Para instalar e rodar, veja o [README](../README.md). Regras de negócio e funcionalidades estão em [product.md](product.md).

> [!IMPORTANT]
> Hoje há cadastro, consulta, edição e inativação de pacientes, dentistas e consultas. O processamento por **IA não está implementado** e **não há autenticação**. O que está descrito é o estado atual, aberto a correção (ver [regras.md](regras.md)).

**Sumário:** [Camadas](architecture.md#Camadas) · [Back-end](architecture.md#Back-end) · [Front-end](architecture.md#Front-end) · [Dados](architecture.md#Modelo%20de%20dados) · [API](architecture.md#Contrato%20da%20API) · [Fluxos](architecture.md#Fluxos%20principais) · [Login e IA](architecture.md#Pontos%20de%20partida%20para%20login%20e%20IA) · [Nova funcionalidade](architecture.md#Como%20adicionar%20uma%20funcionalidade%20de%20ponta%20a%20ponta) · [Configuração](architecture.md#Configuração) · [Decisões](architecture.md#Decisões%20técnicas)

## Camadas

```mermaid
flowchart TB
  Web["Cristy web (React + Vite)"]
  Api[Cristy.API]
  Aplicacao[Cristy.Aplicacao]
  Dominio[Cristy.Dominio]
  Repositorio[Cristy.Repositorio]
  Banco[(SQL Server)]
  IA["IA (planejada)"]

  Web -->|"HTTP / JSON"| Api
  Api --> Aplicacao
  Api -->|"registra DI e DbContext"| Repositorio
  Aplicacao --> Dominio
  Repositorio --> Dominio
  Repositorio -->|"EF Core"| Banco
  Aplicacao -.-> IA
```

As setas cheias entre projetos são referências de compilação. Em execução o caminho é Controller → `I*Aplicacao` → `I*Repositorio` → `CristyContext` → SQL Server.

## Back-end

.NET 10, com EF Core 10 para SQL Server.

| Projeto | Responsabilidade | Pacotes principais |
|---|---|---|
| `Cristy.API` | Controllers, composition root (`Program.cs`), CORS e Swagger | `Swashbuckle.AspNetCore`, `Microsoft.AspNetCore.OpenApi`, `EntityFrameworkCore.Design` |
| `Cristy.Aplicacao` | Casos de uso, validações, DTOs e mapeamento manual entidade/DTO | nenhum |
| `Cristy.Dominio` | Entidades, enum `StatusConsulta` e interfaces dos repositórios; não referencia ninguém | nenhum |
| `Cristy.Repositorio` | `CristyContext`, configurações EF, migrations e repositórios (`BaseRepositorio<T>` genérico) | `Microsoft.EntityFrameworkCore.SqlServer` |

As regras de negócio ficam na Aplicacao; as entidades guardam quase só dados.

## Front-end

JavaScript (JSX), React 19, Vite, React Router, Axios e React-Bootstrap, com CSS Modules por componente.

| Pasta em `src` | Conteúdo |
|---|---|
| `pages` | Pacientes, Dentistas e Consultas: lista, novo e editar; consulta tem também detalhe |
| `components` | `Login`, `TopBar` e `BottomBar` (navegação) |
| `services` | `client.js` (Axios) e um serviço por entidade; as páginas não montam URL |

O estado é local (`useState`/`useEffect`), sem contexto ou store. Nas telas de edição e detalhe, o id vai em `location.state`, não na URL. O mapa de rotas está em [ui.md](ui.md#Mapa%20de%20telas).

## Modelo de dados

```mermaid
erDiagram
  Paciente ||--o{ Consultas : "tem"
  Dentista ||--o{ Consultas : "atende"

  Paciente {
    int Id PK
    string Nome
    string Email
    string Telefone
    date DataDeNascimento
    bool Ativo
  }
  Dentista {
    int Id PK
    string CRO UK
    string Especialidade
    string Nome
    string Email
    string Telefone
    date DataDeNascimento
    bool Ativo
  }
  Consultas {
    int Id PK
    int PacienteId FK
    int DentistaId FK
    date DataConsulta "coluna: Data Consulta"
    string Descricao
    string HistoricoProcessado "coluna: Historico"
    string InformacoesRelevantes "coluna: Informacoes Relevantes"
    string Status
    bool Ativo
  }
```

- `Paciente` e `Dentista` herdam de `Pessoa` no código, mas não existe tabela `Pessoa`.
- As chaves estrangeiras usam `Restrict`.
- `PessoaConfigurations` existe, mas não é aplicada: no banco, nome, e-mail e telefone são `nvarchar(max)` e aceitam nulo (BK-08).
- `Status` é gravado como texto. Nenhum código o altera.

## Contrato da API

Sem prefixo `/api` e sem autenticação. `{Recurso}` é `Paciente`, `Dentista` ou `Consulta`.

| Verbo e rota | Entrada | Resposta 200 | Erro |
|---|---|---|---|
| `POST /{Recurso}/Cadastrar` | DTO de cadastro | texto `Id cadastrado: {id}` | 400 |
| `GET /{Recurso}/Listar?Ativo=` | query | lista JSON | 400 |
| `GET /{Recurso}/Obter/{Id}` | rota | objeto JSON (inclui inativos) | 404 |
| `PUT /{Recurso}/Atualizar` | DTO com `id` no corpo | texto de confirmação | 400 |
| `PUT /{Recurso}/DefinirSituacao/{Id}?Ativo=` | rota e query | texto de confirmação | 400 |

> [!WARNING]
> O parâmetro `Ativo` deve ser sempre enviado: omitido, vale `false`.

Os erros tratados pelos controllers vêm como texto puro com a mensagem da exceção; corpo malformado gera o `ProblemDetails` padrão do ASP.NET.

`dataConsulta` usa o formato `AAAA-MM-DD`. Vale de 5 anos atrás até hoje, em `America/Sao_Paulo` (relógio injetado por `TimeProvider`); em `Atualizar`, a data já gravada pode ser mantida se for mais antiga. Fora disso, a resposta é 400 com "A data da consulta deve estar entre DD/MM/AAAA e hoje.". Nos dois DTOs de entrada, o `DataConsultaConversorJson` leva campo `null`, vazio ou ilegível a essa mesma mensagem; o campo omitido chega a ela pelo valor padrão. Implementado na CT-001, validada na etapa [08](demandas/CT-001-datas-da-consulta/08-validacao.md) (17 critérios atendidos e 3 parciais, aceitos por enquanto pelo dono) e revisada na 9.1 sem achado que bloqueie.

| Recurso | Cadastro | Atualização (além de `id`) | Campos devolvidos |
|---|---|---|---|
| Paciente | nome, email, telefone, dataDeNascimento | os mesmos | id, os do cadastro, ativo |
| Dentista | os de paciente, cro, especialidade | os mesmos | id, os do cadastro, ativo |
| Consulta | dataConsulta, pacienteId, dentistaId, descricao | dataConsulta, descricao | ver abaixo |

`Consulta/Listar` devolve o resumo: id, dataConsulta, pacienteId, dentistaId, pacienteNome, dentistaNome e status, ordenado por id (o OpenAPI declara outro tipo). `Consulta/Obter` acrescenta descricao, historicoProcessado, informacoesRelevantes e ativo.

## Fluxos principais

### Registrar uma consulta

```mermaid
sequenceDiagram
  actor D as Dentista
  participant W as ConsultaNovo.jsx
  participant P as Paciente e Dentista Controllers
  participant A as ConsultaController
  participant S as ConsultaAplicacao
  participant R as Repositórios
  participant B as SQL Server

  D->>W: abre Nova Consulta
  W->>P: GET Paciente/Listar e Dentista/Listar (Ativo=true)
  P-->>W: pacientes e dentistas ativos
  D->>W: data, descrição, paciente, dentista
  W->>W: confere a data (se inválida, mostra a mensagem e não envia)
  W->>A: POST Consulta/Cadastrar
  A->>S: CadastrarAsync(dto)
  S->>R: ExisteAsync (dentista e paciente ativos)
  S->>S: ValidacaoGeral (data, descrição)
  alt válido
    S->>R: CadastrarAsync(consulta)
    R->>B: INSERT com status Pendente
    A-->>W: 200 Id cadastrado
    W-->>D: volta para a lista
  else inválido
    A-->>W: 400 com a mensagem
    W-->>D: nada é exibido, só console (BK-04)
  end
```

### Ver e editar uma consulta

```mermaid
sequenceDiagram
  actor D as Dentista
  participant W as Páginas de consulta
  participant A as ConsultaController
  participant S as ConsultaAplicacao
  participant R as ConsultaRepositorio

  D->>W: detalhar (id em location.state)
  W->>A: GET Consulta/Obter/id
  A->>S: ObterAsync
  S->>R: ObterAsync com Paciente e Dentista
  A-->>W: consulta completa
  D->>W: na lista, abrir a edição
  W->>A: GET Consulta/Obter/id
  A-->>W: data e descrição atuais
  W->>W: guarda a data original e avisa se ela for futura
  D->>W: editar data e descrição
  W->>W: confere a data (se inválida, mostra a mensagem e não envia)
  W->>A: PUT Consulta/Atualizar
  A->>S: AtualizarAsync
  S->>S: ValidarId
  S->>R: ObterAsync (data gravada)
  S->>S: ValidacaoGeral (data nova contra a gravada, descrição)
  alt válido
    S->>R: AtualizarAsync
    A-->>W: 200
  else inválido
    A-->>W: 400 com a mensagem (só console, BK-04)
  end
```

### Cadastrar, editar e excluir pessoas

Paciente e dentista seguem o mesmo caminho; o dentista tem a checagem de CRO.

```mermaid
sequenceDiagram
  actor D as Dentista
  participant W as Páginas de pessoa
  participant A as Controller
  participant S as Aplicacao
  participant R as Repositório

  D->>W: salvar cadastro ou edição
  W->>A: POST Cadastrar ou PUT Atualizar
  A->>S: DTO
  S->>R: CroJaCadastradoAsync (só dentista)
  S->>S: ValidacaoGeral
  S->>R: CadastrarAsync ou AtualizarAsync
  A-->>W: 200 ou 400
  D->>W: excluir e confirmar
  W->>A: PUT DefinirSituacao/id?Ativo=false
  A->>S: DefinirSituacaoAsync
  S->>R: marca Ativo=false e grava
```

### IA em segundo plano, planejada

> [!WARNING]
> **Nada disto existe no código:** não há integração, serviço em segundo plano nem endpoint. Existem apenas os campos, o enum e o botão sem ação. A jornada do usuário está em [product.md](product.md#Jornadas%20do%20usuário).

```mermaid
sequenceDiagram
  actor D as Dentista
  participant API as API
  participant B as SQL Server
  participant J as Serviço em segundo plano (planejado)
  participant IA as Mistral (planejado)

  D->>API: salva a consulta
  API->>B: grava como Pendente
  API-->>D: responde sem esperar a IA
  J->>B: busca consultas pendentes
  J->>IA: envia a descrição
  IA-->>J: resumo e informações relevantes
  J->>B: grava o resultado como Processado
  D->>API: confere e valida
  API->>B: status Validado
```

Os nomes de status em cada passo são a leitura do enum atual, não uma decisão registrada. As dúvidas estão nas [perguntas da fase D](product.md#Perguntas%20em%20aberto).

## Pontos de partida para login e IA

O que o código tem hoje, para dimensionar as fases C e D. Não é um desenho aprovado.

**Login (BK-01)**

- `Program.cs` chama `UseAuthorization`, mas não há `AddAuthentication`, `UseAuthentication`, `[Authorize]` nem pacote de autenticação.
- Não existe entidade de usuário nem campo de senha. Guardar credenciais muda o modelo (migration, com o OK do dono).
- Na web, `Login.jsx` só navega; `client.js` não envia token nem trata 401; as rotas de `App.jsx` são abertas; "Sair" (`TopBar.jsx`) é um link para `/`.

**IA (BK-17, BK-18)**

- Não há cliente HTTP para o provedor, serviço em segundo plano nem configuração de chave. A chave não deve ir para os `appsettings` versionados (uma variável de ambiente serve).
- Um serviço em segundo plano é singleton e os repositórios são `Scoped`: ele precisa criar um escopo para usá-los.
- Não há consulta por status nem por paciente nos repositórios, nem endpoint ou método em `ConsultaAPI.js` para processar ou validar.
- `HistoricoProcessado` e `InformacoesRelevantes` têm limite de 5000 caracteres no mapeamento, mas as colunas são `nvarchar(max)` e o banco não o impõe. O detalhe só mostra a análise se houver `historicoProcessado`, lê um item relevante por linha e não se atualiza sozinho.
- Editar uma consulta não altera o status nem limpa o resumo.

## Como adicionar uma funcionalidade de ponta a ponta

Ordem de dentro para fora. Os exemplos são de Paciente; `Dentista*` e `Consulta*` seguem o mesmo desenho. Caminhos do back a partir de `- Cristy Back`, do front a partir de `- Cristy web/src`.

1. **Domínio:** entidade ou enum; método de repositório na interface.
   - `Cristy.Dominio/Entidades/Paciente.cs`, `Pessoa.cs`; `Cristy.Dominio/Interfaces/IPacienteRepositorio.cs`
2. **Persistência:** mapeamento; registrar configuração nova no contexto; consulta específica no repositório.
   - `Cristy.Repositorio/Configurations/PacienteConfigurations.cs`; `Contexto/CristyContext.cs`; `PacienteRepositorio.cs`, `BaseRepositorio.cs`
3. **Migration:** só se o modelo mudar, e **só com o OK do dono**.
   - `Cristy.Repositorio/Migrations/`
4. **DTOs:** requisição e resposta.
   - `Cristy.Aplicacao/Models/PacienteModel/{Requisicao,Resposta}/`
5. **Regra:** assinatura na interface; regra e validação na classe; mapear o campo à mão.
   - `Cristy.Aplicacao/Interfaces/IPacienteAplicacao.cs`; `PacienteAplicacao.cs`
6. **API:** ação no controller; registrar serviço novo.
   - `Cristy.API/Controllers/PacienteController.cs`; `Cristy.API/Program.cs`
7. **Serviço web:** método que monta URL e corpo.
   - `services/PacienteAPI.js`
8. **Tela:** página e CSS Module; rota; item de menu se for seção nova.
   - `pages/Pacientes/`; `App.jsx`; `components/BottomBar/BottomBar.jsx`
9. **Documentos:** regra em `product.md`, contrato aqui, tela em `ui.md`, situação no `backlog.md`.
   - `docs/`

Comando da migration, quando autorizada, em `- Cristy Back`:

```bash
dotnet ef migrations add <NomeDaMudanca> --project Cristy.Repositorio --startup-project Cristy.API
```

> [!WARNING]
> Armadilhas ao seguir o guia:

- Os DTOs de dentista **herdam** os de paciente: um campo novo em `Paciente*DTO` aparece também nos de dentista.
- O mapeamento é manual e repetido. Um campo novo passa por `CadastrarAsync`, `ObterAsync`, `ListarAsync` e `AtualizarAsync` (neste, no objeto de validação e no do banco).
- `PacienteAPI.js` e `DentistaAPI.js` escolhem os campos enviados um a um: campo não listado não chega à API.
- Para os padrões de código, veja o [AGENTS.md](../AGENTS.md); para os visuais, [ui.md](ui.md#Diretrizes%20para%20novas%20telas).

## Configuração

| Item | Onde | Valor atual |
|---|---|---|
| Banco | `ConnectionStrings:Default` em `appsettings.json` e `appsettings.Development.json` | SQL Server; em Development o segundo arquivo prevalece |
| Porta da API | `Properties/launchSettings.json` (não versionado) | `http://localhost:5219` no perfil `http` |
| URL usada pelo front | `src/services/client.js` | fixa em `http://localhost:5219` |
| CORS | `Program.cs` | só `http://localhost:5173` (porta padrão do Vite) |
| Swagger | `/swagger` | só em Development |

As migrations não são aplicadas na subida da API. Os comandos para aplicar e subir estão no [README](../README.md#Como%20executar%20o%20back-end).

## Decisões técnicas

| Decisão | Motivo | Situação |
|---|---|---|
| Quatro camadas | Separar regra de negócio, acesso a dados e entrada HTTP, para que uma mudança em uma parte não quebre as outras | Em vigor |
| Processamento da IA em segundo plano | A consulta é salva como "pendente" e processada depois; o usuário não espera a resposta da IA | **Planejado** |
| Mistral como provedor de IA | Não registrado | **Planejado** |

Também se observam no código, sem motivo registrado: interfaces de repositório no Domínio, inativação lógica em vez de exclusão, rotas nomeadas por ação (`Cadastrar`, `Listar`, `Obter`) e nomes de domínio em português.

## Limitações atuais

Segurança, validação, uso e operação têm lacunas conhecidas, detalhadas por fase no [backlog](backlog.md).
