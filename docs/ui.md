# Visual e usabilidade

Cristy é um sistema web para dentistas: cadastro de pacientes, dentistas e consultas, com uma "Análise da IA" prevista para a consulta. Este documento descreve a interface como está em `- Cristy web/src`, a partir da leitura do código. O que ainda não é praticado aparece marcado como **proposta**. Os defeitos detalhados ficam em [`backlog.md`](backlog.md).

> [!NOTE]
> Descreve como a interface é hoje, não como precisa ser. Tudo está aberto a correção.

**Sumário:** [Princípios](ui.md#Princípios%20observados) · [Identidade](ui.md#Identidade%20visual) · [Layout](ui.md#Layout%20e%20navegação) · [Telas](ui.md#Mapa%20de%20telas) · [Componentes](ui.md#Padrões%20de%20componentes) · [Responsividade](ui.md#Responsividade) · [Pendências](ui.md#Pendências%20conhecidas) · [Novas telas](ui.md#Diretrizes%20para%20novas%20telas)

## Princípios observados

- Telas simples, com uma tarefa cada: listar, cadastrar, editar ou detalhar.
- Mesma estrutura em Pacientes, Dentistas e Consultas.
- Azul-violeta nas barras e ações; fundo claro no conteúdo; cantos arredondados e sombras suaves.
- Textos em português, com orientação em itálico abaixo de cada campo.
- Excluir pede confirmação e só inativa o registro (`Ativo=false`).

## Identidade visual

Não há tokens nem variáveis CSS: os hexadecimais se repetem em cada CSS Module. Bootstrap 5 e react-bootstrap formam a base.

> [!NOTE]- Paleta completa
> | Cor | Uso |
> | --- | --- |
> | `#3d49a5` | Principal: barra superior, barra inferior, "Solicitar processamento" |
> | `#bbbdea` / `#6d71c0` | Ícones da barra inferior / hover |
> | `#5570c4` / `#5103cf` | Botão "+ Novo" / hover; `#5103cf` também no cabeçalho das tabelas |
> | `blueviolet` (`#8a2be2`) / `#7a2fc0` / `#b9a3d6` | Botão "Entrar": normal, hover, desabilitado |
> | `#3a01da41` | Sombra da barra inferior e do cartão da tabela |
> | `#f6f0ff` | Linha da tabela em hover |
> | `#007ccf` / `#f50800` / `#15b457` | Hover de editar / excluir / detalhar |
> | `#2f5aa8` / `#eef3fd` | Detalhe da consulta: botão voltar e painel da IA |
> | `#d4f12aa1` | Selo de status (igual para qualquer status) |
> | `#070707`, `#212529`, `#333`, `#555` | Textos |
> | `#fff`, `#dee2e6`, `#ced4da`, `#e9ecef` | Superfícies, bordas e campo desabilitado |

- Os botões de formulário e modal usam as variantes do Bootstrap: `primary` (Salvar), `secondary` (Cancelar) e `danger` (Confirmar exclusão).
- O texto de orientação varia entre telas: `#ff0000`, `#ff020262` e `#666666`.
- **Fontes:** nenhuma é carregada; vale a pilha padrão do Bootstrap (`sans-serif` explícito só no "+ Novo"). Título de lista 28px/700, de formulário 24px/700, cabeçalho de tabela 13px maiúsculo, célula e campo 15px.
- **Ícones:** `react-icons`.
- **Imagens** (`src/assets`): `background.png` (flores azul/roxas) é o fundo do Login. Os logos não são usados em nenhuma tela:

| Arquivo | Conteúdo |
| --- | --- |
| `Logo_1.png` | Dente branco com arco azul/ciano e traços de circuito, sem texto |
| `logo_2.png` | Crisântemo azul-marinho com dente e "CRISTY", fundo escuro com brilho |
| `logo_3.png` | Mesmo símbolo e nome, em azul-marinho chapado |

## Layout e navegação

- Páginas internas usam `<BottomBar><TopBar>conteúdo</TopBar></BottomBar>`.
- **Barra superior:** fixa, `4em` de altura, só com o ícone de sair (volta para `/`; não há sessão).
- **Barra inferior:** flutuante, a 20px das bordas, máximo 700px, com três ícones sem rótulo: Pacientes, Dentistas e Consultas. Não indica a seção atual.
- **Login:** sem barras, sem logo e sem campos; só o botão **Entrar**, que leva a `/pacientes`.

## Mapa de telas

```mermaid
flowchart LR
  Login["Login"] --> Pacientes
  Pacientes <--> Dentistas
  Dentistas <--> Consultas
  Pacientes --> FP["Novo / editar paciente"]
  Dentistas --> FD["Novo / editar dentista"]
  Consultas --> FC["Nova / editar consulta"]
  Consultas --> Det["Consulta detalhada"]
```

| Rota | Tela | Conteúdo principal |
| --- | --- | --- |
| `/` | Login | Botão Entrar |
| `/pacientes` | Pacientes | Nome, Email, Telefone, Nascimento; editar e excluir |
| `/paciente/novo`, `/paciente/editar` | Formulário de paciente | Nome, Email, Telefone, Data de Nascimento |
| `/dentistas` | Dentistas | Colunas de paciente mais CRO e Especialidade; editar e excluir |
| `/dentista/novo`, `/dentista/editar` | Formulário de dentista | Campos de paciente mais CRO e Especialidade |
| `/consultas` | Consultas | Paciente, Dentista, Data, Status; detalhar, editar e excluir |
| `/consulta/novo` | Nova consulta | Data, Descrição, Paciente, Dentista |
| `/consulta/editar` | Editar consulta | Somente Data e Descrição |
| `/consulta/detalhes` | Consulta detalhada | Dados, status, descrição do dentista e Análise da IA |

Editar e detalhes recebem o id por `location.state`, não pela URL. Não há rota 404 nem proteção de acesso.

## Padrões de componentes

**Listas**
- Título centralizado e **+ Novo** à direita.
- Tabela em cartão arredondado, com cabeçalho fixo, rolagem interna e ações em ícones à direita.
- Nome e e-mail cortados em 30 caracteres; datas em `pt-BR`; telefone de 11 dígitos como `(XX) XXXXX-XXXX`.
- Vazio: uma linha "Nenhum ... encontrado". Não há busca, filtro, ordenação ou paginação.

**Formulários**
- Cartão branco com título "Novo ..." ou de edição; rótulo, campo (42px de altura) e orientação em itálico.
- CRO com máscara automática `CRO-UF 123456`.
- **Cancelar** e **Salvar** à direita. Cancelar volta à lista sem perguntar.
- Data da consulta (cadastro e edição): ajuda "Informe uma data entre DD/MM/AAAA e hoje." e mensagem de erro abaixo do campo, ao sair dele ou ao clicar em **Salvar** (na edição, data futura gravada é avisada ao abrir). Na edição, **Salvar** depende da descrição, não da data. Textos em [RN-11](regras.md#RN-11%20Data%20da%20consulta); em validação (CT-001).

**Modal de exclusão**
- Título **Confirmar Exclusão**, pergunta com o nome do registro e botões **Cancelar** / **Confirmar**. Na consulta, o nome não aparece (BK-11).

**Consulta detalhada**
- Voltar, título "Consulta de {dois primeiros nomes}", **Solicitar processamento** (ainda sem ação), faixa de dados com selo de status e dois cartões lado a lado. Sem análise, o painel mostra "Ainda não processado". A data é formatada em UTC, como na lista (correção do BK-10, em validação).

**Feedback**
- Carregando: só nas telas de edição ("Carregando ...") e no título do detalhe.
- Salvando: campos desabilitados e texto no botão.
- Sucesso: volta à lista, sem mensagem.
- Erro ao salvar, excluir ou carregar: vai apenas para o console; o usuário não é avisado ([BK-04](backlog.md#BK-04)). A exceção é a data da consulta, conferida na tela antes do envio.

## Responsividade

- Login: ajustes em 768px e 480px.
- Consulta detalhada: ajustes em 800px, mas as duas colunas não se empilham.
- Listas: reduzem a altura da tabela em telas baixas (900px e 730px) e rolam na horizontal.
- Formulários: sem media query; usam larguras percentuais.

## Pendências conhecidas

Afetam a interface, com detalhes em [`backlog.md`](backlog.md):

- **Defeitos:** BK-02 ⏰, BK-03, BK-04, BK-09, BK-10, BK-11, BK-16, BK-24, BK-26, BK-28, BK-33 e BK-34. BK-02 e BK-10 estão em validação.
- **Segurança:** BK-01 (sem autenticação) e BK-06 (dados no console).
- **Aprimoramentos:** BK-20, BK-22, BK-25 e BK-29.

O comportamento de cada campo nas telas e na API está em [`product.md`](product.md#Funcionalidades%20e%20comportamento%20atual) e, regra por regra, em [`regras.md`](regras.md).

## Diretrizes para novas telas

Já praticadas:
- Usar a composição `BottomBar` + `TopBar`, react-bootstrap e um `_nome.module.css` ao lado do JSX, com classes em português `snake_case`.
- Seguir o padrão de lista, formulário e modal acima.
- Escrever em português e formatar datas em `pt-BR` (datas sem hora com `timeZone: "UTC"`).

> [!TIP]
> **Propostas**, ainda não praticadas nem aprovadas:

- Centralizar as cores em variáveis CSS e extrair lista, formulário e modal como componentes compartilhados.
- Ter os três estados em toda leitura (carregando, vazio, erro com "Tentar novamente") e mensagem visível de sucesso ou falha ao gravar.
- Desabilitar Salvar e Confirmar durante o envio em todas as telas.
- Orientação em cinza; vermelho só para erro.
- Dar `aria-label` a todo botão de ícone, rotular a barra inferior e destacar a seção atual.
- Usar área de texto na descrição clínica.
- Colocar o id na URL e criar uma página 404.
- Exibir um logo oficial no Login e no favicon.
