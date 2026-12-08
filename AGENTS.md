# AGENTS.md

Orientações para agentes de código (e pessoas) que forem modificar o Cristy, sistema para dentistas com API .NET em `- Cristy Back` e web React em `- Cristy web`. Trata dados pessoais e clínicos.

## Regras

- **Nunca apagar arquivos, banco de dados ou migrations sem perguntar.** Isso inclui `dotnet ef migrations remove` e `dotnet ef database drop`.
- **Nenhum commit sem o OK do dono.**
- **Escrever em português:** respostas, documentos, nomes de domínio, comentários e textos de tela.
- Não registrar segredos nem connection strings reais em documentos ou código novo.
- Itens do backlog só são implementados quando pedidos, com critérios claros.

## Onde ler

| Preciso de | Arquivo |
| --- | --- |
| Instalar e rodar | `README.md` |
| Camadas, modelo de dados, contrato da API, configuração | `docs/architecture.md` |
| Como criar uma funcionalidade de ponta a ponta | `docs/architecture.md` |
| Glossário, regras de negócio, roteiro e perguntas em aberto | `docs/product.md` |
| Catálogo das regras e validações atuais, para revisão do dono | `docs/regras.md` |
| Página inicial da revisão | `docs/index.md` |
| Cores, telas e padrões de componente | `docs/ui.md` |
| Defeitos conhecidos e pendências, por fase | `docs/backlog.md` |
| Orquestração SDD (papéis e modelos) | `CLAUDE.md` |
| Personas dos subagentes SDD | `docs/personas/` |

O código prevalece sobre a documentação. Os READMEs dentro de `- Cristy Back` e `- Cristy web` só apontam para a raiz.

## Antes de mudar

1. Leia o documento da área e explore o código e o `git status`. Não sobrescreva trabalho em andamento.
2. Prefira o menor diff que resolva o pedido. Não corrija de passagem o que não foi pedido; relate.
3. Comportamento atual não é requisito: toda regra está aberta a correção (`docs/regras.md`). Se a regra de negócio estiver em aberto (`docs/product.md`), pergunte.

As pastas começam com hífen e têm espaço: use `"./- Cristy Back"` e `"./- Cristy web"`.

## Convenções do back-end

Dependências: `API → Aplicacao, Repositorio`; `Aplicacao → Dominio`; `Repositorio → Dominio`; `Dominio → nada`.

- Controllers pequenos, com rota `[controller]` sem `/api`, ações nomeadas (`Cadastrar`, `Listar`, `Obter`, `Atualizar`, `DefinirSituacao`) e `try/catch` por ação.
- Regras e validações ficam em `*Aplicacao` (`#region Regras` e `#region Validação`).
- A API recebe e devolve DTOs (`Models/<Entidade>/{Requisicao,Resposta}`, `<Entidade><Ação>DTO`), mapeados à mão.
- Interfaces de repositório no Dominio; implementação sobre `BaseRepositorio<T>`.
- Configuração EF por `IEntityTypeConfiguration<T>`, registrada em `CristyContext.OnModelCreating`.
- Serviços novos entram como `Scoped` em `Program.cs`.
- Construtor primário com campo `readonly _camelCase`; métodos assíncronos com sufixo `Async`.
- Hoje excluir é inativar (`Ativo = false`) e não há `DELETE` (RN-20, aberta a revisão).

Cuidados:

- Mudança de modelo exige migration nova, e só com o OK do dono. Não edite migrations existentes.
- `PessoaConfigurations` não é aplicada, e registrá-la sem ajuste muda o esquema (BK-08).
- Nomes, rotas ou campos alterados na API precisam ser refletidos em `src/services` no front.

## Convenções do front-end

- JavaScript (JSX), sem TypeScript. Estado local com `useState`/`useEffect`.
- Páginas em `src/pages/<Plural>/` e `<Plural>/<Entidade><Ação>/` (`Novo`, `Editar`, `Detalhada`); rotas em `App.jsx`.
- Páginas internas usam `<BottomBar><TopBar>conteúdo</TopBar></BottomBar>`.
- HTTP só em `src/services`: um objeto por entidade sobre `client.js`. Páginas não montam URL.
- React-Bootstrap mais um `_nome.module.css` ao lado do JSX, importado como `style`, com classes em português `snake_case`.
- O id vai para edição e detalhe por `location.state`.
- Datas em `pt-BR`; datas sem hora com `timeZone: "UTC"`.

Não replique, ao copiar uma tela existente:

- `isFormValid` declarado `async` (a validação nunca barra o envio).
- `console.log` com dados de pacientes, dentistas ou consultas.
- Erro tratado só no console, sem aviso ao usuário.

## Como verificar

Hoje **não há testes automatizados**. Compilar não prova que funciona.

```bash
# em "./- Cristy Back"
dotnet build Cristy.API

# em "./- Cristy web"
npm run lint
npm run build
```

- Compare avisos de build e lint com o estado anterior à mudança, para separar o que é novo.
- Exercite o comportamento alterado pelo Swagger (`http://localhost:5219/swagger`) ou pela tela (`http://localhost:5173`) e mostre a evidência.
- Para gravar dados de teste, aponte a API para um banco separado (variável `ConnectionStrings__Default`), com dados fictícios.
- Se não for possível executar, diga o que ficou sem verificação.

## Demandas

As demandas seguem Spec Driven Development em 10 etapas, com documentos em `docs/demandas/<ID>/`: entendimento, história, critérios, exploração, impacto, plano, execução, validação, review e entrega.

- Uma etapa por vez, com parada para o OK do dono depois da 03, depois da 06 e em qualquer decisão pendente.
- Quem revisa (09) não é quem executou (07).

Papéis, modelos e leituras de cada etapa estão no `CLAUDE.md`. Os subagentes e skills `sdd-*`, que definem o formato de cada documento, ficam na configuração do usuário, fora deste repositório.

### ID e agrupamento

- **ID e pasta:** `CT-NNN-problema-a-resolver`, numerado em sequência. Exemplo: `docs/demandas/CT-001-datas-da-consulta/`.
- A história da demanda fica na própria pasta e é aprovada pelo dono antes da etapa 01.
- Uma demanda pode agrupar vários itens BK relacionados, citados na etapa 01.

### Como abrir

> [!NOTE]
> Proposta, aguarda aprovação.

1. Toda demanda tem ao menos um item no `docs/backlog.md`. Se não houver, crie-o antes, na fase do roteiro que couber, com o próximo número livre (`BK-32` em diante).
2. A história recebida na etapa 01 é o pedido do dono, com os itens do backlog como contexto. Perguntas de `docs/product.md` que a afetem são respondidas antes dos critérios (etapa 03).
3. Siga a ordem das fases do [roteiro](docs/product.md#Roteiro), salvo prazo ou pedido do dono.

### Critério de pronto

- [ ] Cada critério de aceite da etapa 03 conferido com evidência na etapa 08; o que não foi verificado está declarado.
- [ ] Build e lint sem erros nem avisos novos (ver [Como verificar](AGENTS.md#Como%20verificar)).
- [ ] Comportamento exercitado pelo Swagger ou pela tela, com dados fictícios.
- [ ] Sem segredos no código ou nos documentos, e sem novos dados pessoais ou clínicos em log ou console.
- [ ] Migration, se houve, autorizada pelo dono.
- [ ] Review (09) feito por quem não executou, sem pendência que bloqueie.
- [ ] Documentos atualizados: regra em `product.md`, contrato em `architecture.md`, tela em `ui.md`, situação do item no `backlog.md`.
- [ ] Commit somente após o OK do dono.
