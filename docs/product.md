# Produto

Cristy é um sistema para dentistas: cadastro de pacientes e dentistas e registro de consultas, com a meta de usar IA para resumir os atendimentos e trazer de volta o que importa quando o paciente retorna.

Este documento reúne a visão e o roteiro do dono e o comportamento atual lido no código (leitura estática, nada foi executado). O que não existe está marcado como **planejado**. Camadas e API em [architecture.md](architecture.md), telas em [ui.md](ui.md), defeitos em [backlog.md](backlog.md).

**Sumário:** [Visão](product.md#Visão) · [Roteiro](product.md#Roteiro) · [Glossário](product.md#Glossário) · [Comportamento atual](product.md#Funcionalidades%20e%20comportamento%20atual) · [Jornadas](product.md#Jornadas%20do%20usuário) · [O que não existe](product.md#O%20que%20não%20existe) · [Perguntas em aberto](product.md#Perguntas%20em%20aberto)

## Visão

**Público:** dentistas.

**Objetivos**

| Objetivo | Situação |
|---|---|
| Cadastrar e gerenciar pacientes | Implementado |
| Registrar consultas odontológicas | Implementado |
| Gerar resumo e classificação das consultas com IA | **Planejado** |
| Recuperar o histórico relevante do paciente em novos atendimentos | **Planejado** |

**Fases do projeto**

- **Fase 1 (base):** API, banco de dados e CRUD de pacientes e consultas. Implementada, com defeitos conhecidos.
- **Fase 2 (IA), planejada:** integração com a Mistral e processamento das consultas em segundo plano.

**Rascunho da ideia de IA (planejado):** sistema de registro de consultas odontológicas. Ao gerar um relatório, uma IA processa a consulta, classifica o que é importante e devolve um resumo pré-montado. O dentista valida e salva. Quando o paciente retorna, o sistema traz apenas as informações relevantes já salvas.

## Roteiro

Ordem definida pelo dono. Os itens de cada fase estão no [backlog](backlog.md).

| Fase | Foco | Resultado esperado |
|---|---|---|
| A | Documentação base | Documentação rica o bastante para atender demandas |
| B | Defeitos | Corrigir o que já existe |
| C | Segurança | Inclui autenticação |
| D | IA | Fase 2 do projeto |
| Depois | Outros aprimoramentos | Itens que não entram nas fases acima |

> [!CAUTION]
> **Prazo que atravessa o roteiro:** [BK-02](backlog.md#BK-02) vence em **01/01/2027**. Hoje é 12/12/2026 e faltam 20 dias. A correção está implementada e segue **em validação** até a entrega (etapa 10); precisa ser concluída antes dessa data, mesmo que a fase A ainda esteja aberta.

## Glossário

| Termo | Significado | No código |
|---|---|---|
| Paciente | Pessoa atendida | `Paciente` |
| Dentista | Profissional que realiza a consulta | `Dentista` |
| Pessoa | Dados comuns a paciente e dentista (nome, e-mail, telefone, nascimento); não é cadastro próprio | `Pessoa` (abstrata, sem tabela) |
| CRO | Registro no Conselho Regional de Odontologia; as telas usam o formato `CRO-UF 123456` | `Dentista.CRO` |
| Especialidade | Área de atuação do dentista, texto livre | `Dentista.Especialidade` |
| Consulta | Atendimento de um paciente por um dentista em uma data, sem hora | `Consulta` |
| Descrição | Texto clínico escrito pelo dentista | `Consulta.Descricao` |
| Histórico processado | Resumo da consulta a ser produzido pela IA (**planejado**) | `HistoricoProcessado` (coluna `Historico`) |
| Informações relevantes | Pontos importantes a ser extraídos pela IA (**planejado**); a tela de detalhe exibe um item por linha | `InformacoesRelevantes` |
| Status | Situação do processamento: `Pendente`, `Processado`, `Validado`. Só `Pendente` é usado hoje; os outros dois são **planejados** | `StatusConsulta` |
| Validar | O dentista conferir o resumo da IA antes de salvá-lo (**planejado**) | sem implementação |
| Excluir / inativar | Nas telas diz "excluir"; o registro só é marcado como inativo | `Ativo = false` |

## Funcionalidades e comportamento atual

> [!IMPORTANT]
> O que segue é o que o código faz hoje, **não é requisito**: tudo está aberto a correção. O catálogo para revisar regra por regra, com arquivo e linha, está em [regras.md](regras.md).

Comportamento geral:

- **Excluir é inativar**, com confirmação na tela. Nada é apagado. As telas não mostram nem reativam inativos (a API permite os dois).
- Inativar paciente ou dentista não altera as consultas dele, que continuam na lista.
- A entrada é só o botão "Entrar", sem usuário nem senha. "Sair" volta a essa tela.

Nas tabelas, "Web" é o que a tela de fato barra ou pretende barrar. Nos três cadastros novos, a checagem `isFormValid` da tela **não funciona** (BK-03): valem os atributos do HTML (`required`, `maxLength`) e a API. A data da consulta é a exceção, com checagem própria.

### Paciente

Listar ativos, cadastrar, editar e excluir.

| Campo | API | Banco | Web |
|---|---|---|---|
| Nome | obrigatório | sem limite, aceita nulo | edição: menos de 100 caracteres |
| E-mail | obrigatório, sem checar formato | sem limite, aceita nulo | edição: formato de e-mail e menos de 100 |
| Telefone | exatamente 11 caracteres | sem limite, aceita nulo | cadastro aceita até 15; edição exige 11 |
| Data de nascimento | ano até 120 anos atrás; aceita data futura | obrigatória | obrigatória |

### Dentista

Listar ativos, cadastrar, editar e excluir. Nome, e-mail e nascimento seguem a tabela de paciente.

| Campo | API | Banco | Web |
|---|---|---|---|
| Telefone | obrigatório, sem regra de tamanho | sem limite, aceita nulo | até 11; edição exige 11 |
| CRO | obrigatório, até 20, único inclusive entre inativos | até 20, índice único | máscara e formato `CRO-UF 123456` (só nas telas) |
| Especialidade | obrigatória | até 50 | edição: menos de 50 |

### Consulta

Registrar, listar ativas (paciente, dentista, data, status), detalhar, editar e excluir.

| Campo | API | Banco | Web |
|---|---|---|---|
| Paciente e dentista | existentes e ativos no cadastro; não mudam na edição | chaves estrangeiras | lista só ativos |
| Data | de 5 anos atrás até hoje (Brasília); na edição, a data gravada mais antiga pode ser mantida | obrigatória | mesma regra, com mensagem abaixo do campo |
| Descrição | obrigatória, sem limite | obrigatória, sem limite | menos de 1000 no cadastro (inoperante) |
| Status | começa `Pendente` e não muda | texto | só exibição |
| Histórico e informações relevantes | nunca preenchidos | 5000 no mapeamento; coluna `nvarchar(max)` | detalhe mostra "Ainda não processado" |

> [!WARNING]
> A regra de data acima corrige o [BK-02](backlog.md#BK-02) e está **em validação** até a entrega (etapa 10): já foi validada na etapa 08 (17 critérios atendidos e 3 parciais, aceitos por enquanto pelo dono) e revisada na 9.1 sem achado que bloqueie. Data futura é sempre recusada. Ver [RN-11](regras.md#RN-11%20Data%20da%20consulta).

## Jornadas do usuário

### Atual

1. Abre o sistema e clica em **Entrar**; cai na lista de pacientes.
2. Cadastra o paciente (e o dentista, se ainda não houver) com **+ Novo**.
3. Em **Consultas**, **+ Novo**: informa data e descrição e escolhe paciente e dentista.
4. A consulta aparece na lista como `Pendente`.
5. Abre o detalhe para ler a descrição. "Solicitar processamento" não faz nada.
6. Se precisar, corrige data e descrição ou exclui a consulta.

No retorno do paciente, o dentista precisa procurar as consultas anteriores na lista geral, sem busca nem filtro.

### Planejada (fases 2 do projeto e D do roteiro)

1. O dentista registra a consulta, que é salva como `Pendente` sem esperar a IA.
2. Em segundo plano, a IA processa a descrição, classifica o que é importante e monta um resumo.
3. O dentista confere o resumo pré-montado, valida e salva.
4. Quando o paciente retorna, o sistema traz apenas as informações relevantes já salvas.

Detalhes técnicos previstos em [architecture.md](architecture.md#IA%20em%20segundo%20plano,%20planejada).

## O que não existe

- **Planejado:** os itens de IA e o histórico por paciente descritos acima (BK-17, BK-18) e autenticação (BK-01, fase C).
- **Sem definição se está previsto:** perfis e permissões, busca, filtro, ordenação e paginação (as lacunas de lista estão no BK-20), agenda e horário de consulta.

## Perguntas em aberto

Agrupadas pela fase que cada uma bloqueia.

> [!TIP]
> Responda abaixo de cada pergunta, direto neste arquivo.

**Fase A (documentação)**

1. ~~Qual será o padrão de ID e de pasta das demandas?~~ Respondida: `CT-NNN-problema-a-resolver` ([AGENTS.md](../AGENTS.md#Demandas)).
2. A distribuição dos itens do [backlog](backlog.md) pelas fases e as prioridades estão corretas?

**Fase B (defeitos)**

3. ~~**Urgente (BK-02):** pode registrar ou corrigir consulta de anos anteriores? Até quando? Data futura é agendamento ou erro?~~ Respondida na [CT-001](demandas/CT-001-datas-da-consulta/03-criterios-de-aceite.md): sim, até 5 anos atrás (na edição, a data já gravada pode ser mantida); data futura é erro.
4. Telefone (BK-09): qual o formato válido? Aceita fixo? Vale o mesmo para dentista?
5. Quais regras os campos devem ter: formato de e-mail, nascimento futuro, tamanho de nome, e-mail, especialidade e descrição (BK-08, BK-15)?
6. Inativar paciente ou dentista deve afetar as consultas dele?

**Fase C (segurança)**

7. O sistema é para um consultório ou para vários? Quem usa além do dentista (secretária, administrador)?
8. Como deve ser o login? Cada dentista vê só os próprios pacientes? O usuário que entra é o próprio cadastro de dentista?
9. Há exigências de LGPD (consentimento, retenção, exclusão definitiva, registro de acesso)?
10. O sistema será publicado fora da máquina local? Onde?

**Fase D (IA)**

11. A Mistral continua sendo a escolha? Que dados do paciente podem ser enviados a ela?
12. O processamento começa sozinho ao salvar (visão do serviço em segundo plano) ou quando o dentista clica em "Solicitar processamento" (botão que já está na tela)? As consultas já gravadas como `Pendente` também são processadas?
13. O que é o "relatório" do rascunho: a própria consulta ou um documento à parte?
14. O que o dentista pode alterar ao validar? Editar a descrição invalida o resumo? O que acontece se a IA falhar?
15. O que conta como informação relevante no retorno do paciente, e onde ela aparece?

**Outros aprimoramentos**

16. Precisa ver e reativar registros inativos (BK-19)?
