# Backlog

Itens levantados no código e na visão do produto, organizados pelas fases do [roteiro](product.md#Roteiro). Os IDs são fixos: não renumerar nem reaproveitar. A distribuição por fase e as **prioridades são proposta**, a decidir pelo dono. Não implementar até serem pedidos com critérios claros (ver [como abrir uma demanda](../AGENTS.md#Demandas)).

**Sumário:** [Como ler](backlog.md#Como%20ler) · [Fase A](backlog.md#Fase%20A,%20documentação%20base) · [Fase B](backlog.md#Fase%20B,%20defeitos) · [Fase C](backlog.md#Fase%20C,%20segurança) · [Fase D](backlog.md#Fase%20D,%20IA) · [Depois](backlog.md#Depois,%20outros%20aprimoramentos)

> [!CAUTION]
> **[BK-02](backlog.md#BK-02) vence em 01/01/2027.** Hoje é 12/12/2026: faltam **20 dias**. A correção foi implementada na [CT-001](demandas/CT-001-datas-da-consulta/07-execucao.md) e está **concluída** em 12/12/2026: foi validada na etapa [08](demandas/CT-001-datas-da-consulta/08-validacao.md) (17 critérios atendidos e 3 parciais, CA-06/07/08, aceitos pelo dono) e revisada na 9.1 sem achado que bloqueie. O prazo foi atendido pela correção; a integração da branch segue decisão do dono.

## Como ler

**Prioridade:** 🔴 crítica · 🟠 alta · 🟡 média · 🟢 baixa · ⏰ com prazo · ✅ resolvido

> [!WARNING]
> **Os itens vêm de leitura estática,** sem build nem execução. As exceções, observadas pela tela antes da correção, são o BK-10 e parte do BK-03: o cadastro de consulta aceitou 1018 caracteres na descrição. O BK-32 foi observado no esquema publicado pela API.

**Base** de cada item:

- **C:** conferido no código.
- **L:** vem do levantamento, não reconferido.
- **H:** conferido no código, mas o efeito depende do comportamento em execução (hipótese).

Caminhos: nomes `.cs` ficam em `- Cristy Back`; `.jsx`, `.js` e `.css` em `- Cristy web/src`. `Controllers/` é `Cristy.API/Controllers/`.

As regras de negócio citadas nos itens estão catalogadas em [regras.md](regras.md).

## Fase A, documentação base

| ID | Resumo | Situação |
|---|---|---|
| [BK-07](backlog.md#BK-07) | Instruções de migration arriscadas | ✅ Resolvido |
| [BK-31](backlog.md#BK-31) | READMEs desatualizados | ✅ Resolvido |

### BK-07

**Instruções de migration que poderiam levar à perda de migration** · defeito · ✅ Resolvido

- **Evidência:** instruções vigentes no `README.md` da raiz; `- Cristy Back/README.md` aponta para ele.

### BK-31

**READMEs do back e da web desatualizados** · melhoria · ✅ Resolvido

- **Evidência:** os dois apontam para a documentação da raiz.

## Fase B, defeitos

| ID | Prior. | Resumo | Situação |
|---|---|---|---|
| [BK-02](backlog.md#BK-02) | 🟠 ⏰ | Data da consulta presa ao ano vigente | Concluído |
| [BK-03](backlog.md#BK-03) | 🟠 | Validação inoperante nos cadastros | Aberto |
| [BK-04](backlog.md#BK-04) | 🟠 | Erros invisíveis ao usuário | Aberto |
| [BK-08](backlog.md#BK-08) | 🟠 | Banco sem limites em dados pessoais | Aberto |
| [BK-09](backlog.md#BK-09) | 🟠 | Telefone incoerente | A decidir |
| [BK-10](backlog.md#BK-10) | 🟠 | Data um dia antes no detalhe | Concluído |
| [BK-11](backlog.md#BK-11) | 🟠 | Exclusão não identifica a consulta | Aberto |
| [BK-12](backlog.md#BK-12) | 🟡 | `Ativo` omitido vale `false` | Aberto |
| [BK-13](backlog.md#BK-13) | 🟡 | Erro de referência nula | Aberto |
| [BK-14](backlog.md#BK-14) | 🟡 | CRO único pode ser burlado | Aberto |
| [BK-15](backlog.md#BK-15) | 🟡 | Validações ausentes na API | A decidir |
| [BK-16](backlog.md#BK-16) | 🟡 | Falha ao carregar edição e detalhe | Aberto |
| [BK-24](backlog.md#BK-24) | 🟡 | Responsividade | Aberto |
| [BK-26](backlog.md#BK-26) | 🟢 | Textos e atributos errados | Aberto |
| [BK-27](backlog.md#BK-27) | 🟢 | Mensagens e tipos errados na API | Aberto |
| [BK-28](backlog.md#BK-28) | 🟢 | CSS do login | Aberto |
| [BK-32](backlog.md#BK-32) | 🟢 | Data sem tipo no `/openapi/v1.json` | Aberto |
| [BK-33](backlog.md#BK-33) | 🟢 | Recusa da data pela API sem aviso na tela | Aberto |
| [BK-34](backlog.md#BK-34) | 🟢 | Botões se deslocam com a mensagem da data | Aberto |
| [BK-35](backlog.md#BK-35) | 🟢 | Avisos de console nas telas de consulta | Aberto |
| [BK-36](backlog.md#BK-36) | 🟡 | Testes automatizados da data da consulta | Aberto |

### BK-02

🟠 **Alta, com prazo** ⏰ · defeito · base C · Concluído

**Defeito original:** a API exigia data do ano vigente no cadastro e na edição, o que a partir de 01/01/2027 impediria registrar consulta de 2026 ou editá-la mantendo a data. A tela de edição usava outra regra, de um ano atrás até hoje.

**Implementado na CT-001:** a API e as telas de cadastro e edição aceitam datas dos últimos 5 anos até hoje, no horário de Brasília. Na edição, a data já gravada pode ser mantida mesmo que seja mais antiga; data futura é sempre recusada. Excluir não confere a data. **Situação:** validada na etapa 08 (17 critérios atendidos e 3 parciais, CA-06/07/08, aceitos pelo dono) e revisada na 9.1 sem achado que bloqueie; concluída em 12/12/2026.

- **Evidência:** `Cristy.Aplicacao/ConsultaAplicacao.cs:139-151`; `pages/Consultas/dataConsulta.js`
- **Regra:** [RN-11](regras.md#RN-11%20Data%20da%20consulta)
- **Demanda:** [critérios](demandas/CT-001-datas-da-consulta/03-criterios-de-aceite.md) e [execução](demandas/CT-001-datas-da-consulta/07-execucao.md)

### BK-03

🟠 Alta · defeito · base C · Aberto

Validação inoperante nos três cadastros: `isFormValid` é `async` e a Promise é sempre verdadeira (CRO inválido passa; Salvar não bloqueia durante o envio).

- **Evidência:** `pages/Pacientes/PacienteNovo/PacienteNovo.jsx:19,27,138`; `pages/Dentistas/DentistaNovo/DentistaNovo.jsx:21,34,207`; `pages/Consultas/ConsultaNovo/ConsultaNovo.jsx:27,73,206`
- **Cuidado ao corrigir (CT-001):** o botão "Salvar" do cadastro de consulta não pode passar a depender da data, para a mensagem dela continuar aparecendo ao tentar salvar.

### BK-04

🟠 Alta · defeito · base C · Aberto

Erros não aparecem para o usuário (salvar, excluir, carregar); lista com falha parece vazia.

- **Evidência:** `pages/Pacientes/PacienteNovo/PacienteNovo.jsx:31-32`; `pages/Pacientes/Pacientes.jsx:28-31,51-54`
- **Relacionados:** [BK-33](backlog.md#BK-33) e [BK-34](backlog.md#BK-34), para uma demanda só de interface

### BK-08

🟠 Alta · defeito · base C · Aberto (exige migration nova e OK do dono)

`PessoaConfigurations` nunca é aplicada: banco sem limite nem obrigatoriedade em nome, e-mail e telefone. A classe também define tabela `Pessoa` e outro nome de coluna, então não basta registrá-la.

- **Evidência:** `Cristy.Repositorio/Contexto/CristyContext.cs:16-18`; `Cristy.Repositorio/Configurations/PessoaConfigurations.cs:11-17`

### BK-09

🟠 Alta · defeito · base C · A decidir (formato)

Telefone incoerente: API exige 11 no paciente, mas o cadastro na web aceita 15 e a mensagem de erro fala em 15; dentista sem regra na API; placeholder sugere máscara; letras aceitas.

- **Evidência:** `Cristy.Aplicacao/PacienteAplicacao.cs:115-117`; `Cristy.Aplicacao/DentistaAplicacao.cs:130`; `PacienteNovo.jsx:93-96`; `DentistaNovo.jsx:127-129`

### BK-10

🟠 Alta · defeito · base H · Concluído

**Defeito original:** a data no detalhe da consulta aparecia um dia antes em fuso negativo (faltava `timeZone: "UTC"`). Reproduzido antes da correção, na [rodada 01](demandas/CT-001-datas-da-consulta/evidencias/navegacao/2026-12-08-rodada-01/relatorio.md).

**Implementado na CT-001:** o detalhe formata a data em UTC, como a lista. **Situação:** CA-12 e CA-16 atendidos na etapa 08 e 9.1 sem achado que bloqueie; concluído em 12/12/2026.

- **Evidência:** `pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx:70-75`

### BK-11

🟠 Alta · defeito · base C · Aberto

Confirmação de exclusão de consulta não identifica qual consulta (usa `.nome`, que não existe).

- **Evidência:** `pages/Consultas/Consultas.jsx:156-163`

### BK-12

🟡 Média · defeito · base H · Aberto

Parâmetro `Ativo` omitido vale `false`: `DefinirSituacao` inativa e `Listar` traz só inativos (a web sempre envia).

- **Evidência:** `Controllers/PacienteController.cs:35,76`

### BK-13

🟡 Média · defeito · base C · Aberto

Atualizar paciente inexistente e CRO nulo geram erro de referência nula em vez de mensagem.

- **Evidência:** `PacienteAplicacao.cs:77-79`; `DentistaAplicacao.cs:25,50`

### BK-14

🟡 Média · defeito · base C · Aberto

Edição de dentista confere o CRO com `Trim` e grava sem; um espaço no início, enviado direto à API, burla a unicidade.

- **Evidência:** `DentistaAplicacao.cs:25,35`

### BK-15

🟡 Média · melhoria · base C · A decidir (regras dos campos)

Validações ausentes na API: formato do e-mail, nascimento futuro, texto só com espaços, especialidade acima de 50, tamanho da descrição (a web prevê menos de 1000).

- **Evidência:** `PacienteAplicacao.cs:107-122`; `DentistaAplicacao.cs:122-145`; `ConsultaAplicacao.cs:134`; `ConsultaNovo.jsx:32`

### BK-16

🟡 Média · defeito · base C · Aberto

Falha ao carregar abre edição vazia ou deixa o detalhe em "Carregando..."; acesso direto à URL busca `undefined`.

- **Evidência:** `services/PacienteAPI.js:32-34`; `PacienteEditar.jsx:19,45-64`; `ConsultaDetalhada.jsx:17-34`

### BK-24

🟡 Média · defeito · base C · Aberto

Responsividade: grid do detalhe inválido no celular e formulários sem media query.

- **Evidência:** `pages/Consultas/ConsultaDetalhada/_consultaDetalhada.module.css:168`

### BK-26

🟢 Baixa · defeito · base C · Aberto

Textos errados ("Salvando tarefa", "especiladade", "Nenhum consulta") e atributos `name` trocados. O texto de ajuda da data da consulta foi trocado na CT-001 (concluído).

- **Evidência:** `ConsultaNovo.jsx:170,208`; `DentistaNovo.jsx:130,189`; `Consultas.jsx:144`; `PacienteNovo.jsx:97`

### BK-27

🟢 Baixa · defeito · base C · Aberto

API: "Paciente não encontrado" para dentista e consulta; tipos de retorno declarados diferem do devolvido.

- **Evidência:** `DentistaAplicacao.cs:100`; `ConsultaAplicacao.cs:101`; `Controllers/PacienteController.cs:21,26`; `Controllers/ConsultaController.cs:96-100`

### BK-28

🟢 Baixa · defeito · base L · Aberto

CSS do login com bloco do botão dentro de outra classe.

- **Evidência:** `components/Login/_login.module.css:36-59`

### BK-32

🟢 Baixa · defeito · base C · Aberto

O `/openapi/v1.json` não informa `type: string` em `dataConsulta` nos pedidos de cadastro e edição, por causa do conversor criado na CT-001. Um cliente gerado a partir dele pode tipar mal a data; o Swagger continua correto. Aceito pelo dono na CT-001.

- **Evidência:** `Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs`; [esquema](demandas/CT-001-datas-da-consulta/evidencias/E2/E2c-api-schema.txt); [review, A1](demandas/CT-001-datas-da-consulta/09-review-e-testes.md)

### BK-33

🟢 Baixa · defeito · base H · Aberto (só interface)

Com o relógio do computador errado, a tela pode aceitar uma data que a API recusa, e o aviso fica só no console. É um caso do [BK-04](backlog.md#BK-04). Fica para uma demanda só de interface.

- **Evidência:** `pages/Consultas/dataConsulta.js:6-17`; `pages/Consultas/ConsultaNovo/ConsultaNovo.jsx:77-78`; `pages/Consultas/ConsultaEditar/ConsultaEditar.jsx:55-56`; [review, A3](demandas/CT-001-datas-da-consulta/09-review-e-testes.md)

### BK-34

🟢 Baixa · defeito · base H · Aberto (só interface)

A mensagem da data aparece ou some ao sair do campo e desloca os botões: um clique em Salvar ou Cancelar pode se perder, sem gravar dado errado. Fica para a mesma demanda de interface do [BK-33](backlog.md#BK-33), relacionada ao [BK-04](backlog.md#BK-04).

- **Evidência:** `pages/Consultas/ConsultaEditar/ConsultaEditar.jsx:110-125,144-163`; `pages/Consultas/ConsultaNovo/ConsultaNovo.jsx:108-119`; [review, A2](demandas/CT-001-datas-da-consulta/09-review-e-testes.md)

### BK-35

🟢 Baixa · defeito · base C · Aberto

Avisos de console anteriores à CT-001: as listas de paciente e dentista do cadastro de consulta usam `key={paciente.Id}` e `key={dentista.Id}`, mas o campo é `id`; no detalhe, o botão "Solicitar processamento" recebe `onClick={""}`, que não é uma função.

- **Solução sugerida:** usar `.id` nas duas chaves e retirar o `onClick` até a ação existir ([BK-17](backlog.md#BK-17)).
- **Evidência:** `pages/Consultas/ConsultaNovo/ConsultaNovo.jsx:156,180`; `pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx:46`

### BK-36

🟡 Média · melhoria · base C · Aberto (a infraestrutura de testes exige decisão do dono)

Criar testes automatizados da regra de data da consulta, em outra demanda. Primeiro a API, com os cenários T1 (edição de consultas antigas e futuras), T2 (limites com relógio fixo) e T3 (recusa de data vazia ou inválida); na web, a função de data (T4); depois testes de tela (T5). Na CT-001 esses cenários foram executados só com programas temporários e passaram (138 de 138). Ao implementar, o dono decide o projeto de testes e as dependências. Parte do [BK-21](backlog.md#BK-21).

- **Evidência:** [Lacunas de testes (9.2)](demandas/CT-001-datas-da-consulta/09-review-e-testes.md#Lacunas%20de%20testes%20(9.2)), com os resultados; [evidências E9](demandas/CT-001-datas-da-consulta/evidencias/E9/)

## Fase C, segurança

> [!CAUTION]
> Enquanto esta fase não for entregue, não publicar o sistema nem usar dados reais de pacientes fora da máquina local.

| ID | Prior. | Resumo | Situação |
|---|---|---|---|
| [BK-01](backlog.md#BK-01) | 🔴 | Sem autenticação | A decidir |
| [BK-05](backlog.md#BK-05) | 🟠 | Erro interno exposto pela API | Aberto |
| [BK-06](backlog.md#BK-06) | 🟠 | Dados clínicos no console | Aberto |

### BK-01

🔴 Crítica · segurança · base C · A decidir (como será o login)

Sem autenticação nem autorização: dados pessoais e clínicos abertos na API e na web; o login é só um botão.

- **Evidência:** `Cristy.API/Program.cs:54`; `Controllers/PacienteController.cs:12-14`; `components/Login/Login.jsx:10-19`; `App.jsx:20-32`

### BK-05

🟠 Alta · segurança · base C · Aberto

API devolve a mensagem interna da exceção (inclusive do banco), sem log nem tratamento global; `Obter` responde 404 para qualquer falha.

- **Evidência:** `Controllers/PacienteController.cs:30,43,57,71,85` (igual em Dentista e Consulta)

### BK-06

🟠 Alta · segurança · base C · Aberto

Dados pessoais e clínicos escritos no console do navegador.

- **Evidência:** `pages/Pacientes/Pacientes.jsx:50`; `pages/Pacientes/PacienteEditar/PacienteEditar.jsx:55`; `pages/Dentistas/DentistaEditar/DentistaEditar.jsx:67`; `services/ConsultaAPI.js:12`; `pages/Consultas/ConsultaNovo/ConsultaNovo.jsx:41` (exemplos; há outros, buscar `console.` em `src`)

## Fase D, IA

| ID | Prior. | Resumo | Situação |
|---|---|---|---|
| [BK-17](backlog.md#BK-17) | 🟡 | Processamento das consultas com IA | Planejado |
| [BK-18](backlog.md#BK-18) | 🟡 | Histórico do paciente no retorno | Planejado |

### BK-17

🟡 Média · funcionalidade · base C · Planejado

IA: processar a consulta em segundo plano, resumir e classificar o importante, mudar o status e permitir ao dentista validar e salvar.

- **Evidência:** [jornada planejada](product.md#Jornadas%20do%20usuário); botão sem ação em `ConsultaDetalhada.jsx:46`; status só inicial em `Cristy.Dominio/Entidades/Consulta.cs:20`

### BK-18

🟡 Média · funcionalidade · base C · Planejado

Histórico do paciente: no retorno, trazer as informações relevantes das consultas anteriores.

- **Evidência:** [objetivos](product.md#Visão); `ConsultaAplicacao.cs:24` (listagem só filtra por ativo)

## Depois, outros aprimoramentos

| ID | Prior. | Resumo | Situação |
|---|---|---|---|
| [BK-19](backlog.md#BK-19) | 🟡 | Ver e reativar inativos | A decidir |
| [BK-20](backlog.md#BK-20) | 🟡 | Listas sem busca e paginação | Aberto |
| [BK-21](backlog.md#BK-21) | 🟡 | Sem testes automatizados | Aberto |
| [BK-22](backlog.md#BK-22) | 🟡 | Descrição em campo de uma linha | Aberto |
| [BK-23](backlog.md#BK-23) | 🟡 | Execução depende de ajuste local | Aberto |
| [BK-25](backlog.md#BK-25) | 🟡 | Acessibilidade | Aberto |
| [BK-29](backlog.md#BK-29) | 🟢 | 404, favicon e imagens | Aberto |
| [BK-30](backlog.md#BK-30) | 🟢 | Limpeza de código | Aberto |

### BK-19

🟡 Média · funcionalidade · base C · A decidir

Ver e reativar registros inativos.

- **Evidência:** `pages/Pacientes/Pacientes.jsx:26,57`

### BK-20

🟡 Média · melhoria · base C · Aberto

Listas sem estado de carregando, busca, ordenação ou paginação.

- **Evidência:** `pages/Pacientes/Pacientes.jsx:96-141`

### BK-21

🟡 Média · melhoria · base C · Aberto

Sem testes automatizados no back e na web.

- **Evidência:** solução e `package.json` sem projeto ou script de teste

### BK-22

🟡 Média · melhoria · base C · Aberto

Descrição clínica em campo de uma linha.

- **Evidência:** `ConsultaNovo.jsx:127-136`; `ConsultaEditar.jsx:129-138`

### BK-23

🟡 Média · melhoria · base C · Aberto

Execução depende de ajuste local: URL da API fixa, cabeçalhos incorretos, `launchSettings.json` fora do Git.

- **Evidência:** `services/client.js:4-9`; `- Cristy Back/.gitignore:48`

### BK-25

🟡 Média · melhoria · base L · Aberto

Acessibilidade: ações só com ícone sem rótulo, contraste baixo no texto de ajuda, `lang="en"`.

- **Evidência:** `Consultas.jsx:117-137`; `_pacienteEditar.module.css:90`; `- Cristy web/index.html:2`

### BK-29

🟢 Baixa · melhoria · base L · Aberto

Sem rota 404, favicon inexistente, imagem de fundo pesada, logos sem uso.

- **Evidência:** `App.jsx:19-35`; `- Cristy web/index.html:5`

### BK-30

🟢 Baixa · melhoria · base L · Aberto (remover arquivos exige OK do dono)

Limpeza: código e dependência sem uso, duplicações, OpenAPI duplicado, `.http` obsoleto.

- **Evidência:** `Cristy.API/Program.cs:13,37`; `Cristy.API/Cristy.API.http:3`; `- Cristy web/package.json` (`lucide-react`)
