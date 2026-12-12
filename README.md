# Cristy

Sistema web para dentistas: cadastro de pacientes e dentistas e registro de consultas. O repositório reúne a API em .NET (`- Cristy Back`) e a interface em React (`- Cristy web`).

O objetivo do produto é, também, resumir as consultas com IA e recuperar o histórico relevante do paciente. Essa parte **ainda não existe**. A visão e o [roteiro](docs/product.md#Roteiro) (documentação, defeitos, segurança, IA) estão em `docs/product.md`. Para revisar o sistema, comece por [docs/index.md](docs/index.md).

## Estado atual

Funciona (descrito a partir do código; é o comportamento atual, não requisito):

- Listar, cadastrar, editar e inativar pacientes e dentistas (dentista tem CRO único e especialidade)
- Registrar, listar, detalhar, editar (data e descrição) e inativar consultas
- "Excluir" nas telas é inativar: nada é apagado do banco

Ainda não existe:

- **Autenticação.** O botão "Entrar" não pede usuário nem senha, e a API é aberta. Não publique o sistema nem use dados reais de pacientes fora da sua máquina.
- Processamento por IA. O botão "Solicitar processamento" não tem ação e toda consulta fica `Pendente`.
- Testes automatizados e CI.

> [!WARNING]
> **Prazo: 01/01/2027.** A data da consulta passou a valer de 5 anos atrás até hoje, o que corrige a recusa de consultas de 2026 a partir dessa data. A correção foi validada e revisada, e foi **concluída** em 12/12/2026, com CA-06/07/08 aceitos como parciais pelo dono (item [BK-02](docs/backlog.md#BK-02) do [backlog](docs/backlog.md), onde estão os demais defeitos conhecidos).

## Stack e arquitetura

- **Back:** .NET 10, ASP.NET Core, EF Core 10, SQL Server
- **Front:** React 19 (JavaScript), Vite, React Router, Axios, React-Bootstrap, CSS Modules

```text
Cristy web  →  Cristy.API  →  Cristy.Aplicacao  →  Cristy.Dominio
                                                        ↑
                              Cristy.Repositorio (EF Core)  →  SQL Server
```

## Estrutura do repositório

```text
/
  - Cristy Back/        # "- Cristy Back.slnx"
    Cristy.API/         # controllers, Program.cs, appsettings
    Cristy.Aplicacao/   # regras de negócio e DTOs
    Cristy.Dominio/     # entidades e interfaces dos repositórios
    Cristy.Repositorio/ # DbContext, configurações EF, migrations
  - Cristy web/
    src/pages|components|services|assets
  docs/                 # início, regras, arquitetura, produto, interface e backlog
  README.md
  AGENTS.md
  CLAUDE.md
```

## Pré-requisitos

- SDK do .NET 10
- SQL Server (por exemplo, a edição Express); SSMS é opcional
- Node.js `^20.19.0` ou `>=22.12.0`, com npm
- Git
- Ferramenta do Entity Framework: `dotnet tool install --global dotnet-ef`

## Atenção ao clonar

`Cristy.API/Properties/launchSettings.json` **não é versionado**. É ele que define, na máquina de quem o tem, a porta `5219` e o ambiente `Development`. Sem ele, informe os dois na subida (passo 3).

Os arquivos `appsettings.json` e `appsettings.Development.json` são versionados e trazem uma connection string que pode não servir na sua máquina.

## Como executar o back-end

As pastas começam com hífen e têm espaço: use aspas e o prefixo `./`. Na raiz do repositório:

```bash
cd "./- Cristy Back"
```

**1. Connection string.** Em Development vale `ConnectionStrings:Default` de `appsettings.Development.json`, que prevalece sobre `appsettings.json`. Para não alterar arquivo versionado, defina uma variável de ambiente no terminal (PowerShell):

```powershell
$env:ConnectionStrings__Default = "Server=<SEU_SERVIDOR>;Database=<SEU_BANCO>;Trusted_Connection=True;TrustServerCertificate=True;"
```

**2. Banco.** A API não aplica migrations sozinha. Aplique as que já estão no repositório:

```bash
dotnet ef database update --project Cristy.Repositorio --startup-project Cristy.API
```

Não é preciso criar nem remover migrations para rodar o projeto.

**3. API.** Com o `launchSettings.json` local:

```bash
dotnet run --project Cristy.API --launch-profile http
```

Sem ele (clone novo), em PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project Cristy.API --urls http://localhost:5219
```

- API: http://localhost:5219
- Swagger (só em Development): http://localhost:5219/swagger

## Como executar o front-end

Em outro terminal, na raiz do repositório:

```bash
cd "./- Cristy web"
npm install
npm run dev
```

O navegador abre sozinho, normalmente em http://localhost:5173.

Dois endereços estão fixos no código e precisam combinar:

| O quê | Onde | Valor |
| --- | --- | --- |
| URL da API usada pelo front | `- Cristy web/src/services/client.js` | `http://localhost:5219` |
| Origem liberada no CORS | `- Cristy Back/Cristy.API/Program.cs` | `http://localhost:5173` |

Se a porta 5173 estiver ocupada, o Vite escolhe outra e a API passa a recusar as chamadas. Libere a porta antes de subir o front.

## Verificação

Não há testes automatizados. O que dá para conferir:

```bash
# em "- Cristy Back"
dotnet build Cristy.API

# em "- Cristy web"
npm run lint
npm run build
```

O restante é validado manualmente, pelo Swagger e pelas telas.

## Documentação

- [Início da revisão](docs/index.md)
- [Regras e validações atuais](docs/regras.md)
- [Arquitetura, fluxos, contrato da API e como criar uma funcionalidade](docs/architecture.md)
- [Visão, glossário, regras, jornadas, roteiro e perguntas em aberto](docs/product.md)
- [Visual e usabilidade](docs/ui.md)
- [Backlog por fase](docs/backlog.md)
- [Instruções para agentes de código](AGENTS.md)
