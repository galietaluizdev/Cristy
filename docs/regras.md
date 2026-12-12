# Regras atuais para revisão

Catálogo do que o código **faz hoje**, na API e nas telas, para você decidir o que fica. Voltar ao [início da revisão](index.md).

> [!IMPORTANT]
> Nada aqui é requisito. O sistema foi montado sem regras fechadas e **toda regra está aberta a correção**. "Hoje" significa apenas o que o código aplica, lido em 08/12/2026, sem build nem execução. RN-11, RN-27 e RN-30 foram relidas em 09/12/2026, após a implementação da [CT-001](demandas/CT-001-datas-da-consulta/07-execucao.md), depois validada na etapa [08](demandas/CT-001-datas-da-consulta/08-validacao.md) (17 critérios atendidos e 3 parciais, aceitos por enquanto pelo dono) e revisada na 9.1 sem achado que bloqueie.

> [!TIP]
> Em cada regra, marque **Manter**, **Mudar** ou **Remover** e escreva em **Anotação**. Marcar uma decisão não altera o código: ela vira insumo para uma demanda.

**Sumário:** [Como ler](regras.md#Como%20ler) · [Painel](regras.md#Painel) · [Paciente](regras.md#Paciente) · [Dentista](regras.md#Dentista) · [Consulta](regras.md#Consulta) · [Gerais](regras.md#Gerais)

## Como ler

**Atenção** indica a maior prioridade do item de [backlog](backlog.md) ligado à regra: 🔴 crítica · 🟠 alta · 🟡 média · 🟢 baixa · ⚪ sem item. As prioridades são proposta.

> [!NOTE]- Onde ficam os arquivos citados
> - `*Aplicacao.cs` e DTOs: `- Cristy Back/Cristy.Aplicacao/`
> - `*Controller.cs`: `- Cristy Back/Cristy.API/Controllers/`; `Program.cs`: `- Cristy Back/Cristy.API/`
> - `*Repositorio.cs`: `- Cristy Back/Cristy.Repositorio/`; `*Configurations.cs`, `CristyContext.cs` e migrations em `Configurations/`, `Contexto/` e `Migrations/`
> - Entidades e enum: `- Cristy Back/Cristy.Dominio/`
> - `.jsx` e `.js`: `- Cristy web/src/`
> - `Initial.cs` é `20261101051042_Initial.cs`; `ValidacaoCRO.cs` é `20261101161832_ValidacaoCRO.cs`

## Painel

> [!CAUTION]
> **Comece pela [RN-11 Data da consulta](regras.md#RN-11%20Data%20da%20consulta).** O prazo de **01/01/2027** ([BK-02](backlog.md#BK-02)) já tem correção implementada, **em validação** até a entrega (etapa 10). Hoje é 12/12/2026: faltam **20 dias**.

| ID | Regra | Atenção |
|---|---|---|
| [RN-01](regras.md#RN-01%20Nome%20do%20paciente) | Nome do paciente | 🟠 |
| [RN-02](regras.md#RN-02%20E-mail%20do%20paciente) | E-mail do paciente | 🟠 |
| [RN-03](regras.md#RN-03%20Telefone%20do%20paciente) | Telefone do paciente | 🟠 |
| [RN-04](regras.md#RN-04%20Nascimento%20do%20paciente) | Nascimento do paciente | 🟡 |
| [RN-05](regras.md#RN-05%20Dados%20pessoais%20do%20dentista) | Nome, e-mail e nascimento do dentista | 🟠 |
| [RN-06](regras.md#RN-06%20Telefone%20do%20dentista) | Telefone do dentista | 🟠 |
| [RN-07](regras.md#RN-07%20CRO%20obrigatório%20e%20com%20limite) | CRO obrigatório e com limite | 🟡 |
| [RN-08](regras.md#RN-08%20CRO%20único) | CRO único | 🟡 |
| [RN-09](regras.md#RN-09%20Formato%20do%20CRO) | Formato do CRO | 🟠 |
| [RN-10](regras.md#RN-10%20Especialidade) | Especialidade | 🟡 |
| [RN-11](regras.md#RN-11%20Data%20da%20consulta) | **Data da consulta** | 🟠 ⏰ |
| [RN-12](regras.md#RN-12%20Paciente%20e%20dentista%20da%20consulta) | Paciente e dentista existentes e ativos | ⚪ |
| [RN-13](regras.md#RN-13%20Troca%20de%20paciente%20ou%20dentista) | Paciente e dentista não mudam | ⚪ |
| [RN-14](regras.md#RN-14%20Descrição%20da%20consulta) | Descrição da consulta | 🟠 |
| [RN-15](regras.md#RN-15%20Status%20da%20consulta) | Status da consulta | 🟡 |
| [RN-16](regras.md#RN-16%20Resumo%20e%20informações%20relevantes) | Resumo e informações relevantes | 🟡 |
| [RN-17](regras.md#RN-17%20Edição%20e%20análise%20existente) | Editar não mexe na análise | ⚪ |
| [RN-18](regras.md#RN-18%20Lista%20de%20consultas) | Lista de consultas | 🟡 |
| [RN-19](regras.md#RN-19%20Acesso%20sem%20login) | Acesso sem login | 🔴 |
| [RN-20](regras.md#RN-20%20Excluir%20é%20inativar) | Excluir é inativar | 🟡 |
| [RN-21](regras.md#RN-21%20Confirmação%20de%20exclusão) | Confirmação de exclusão | 🟠 |
| [RN-22](regras.md#RN-22%20Inativar%20pessoa%20não%20afeta%20consultas) | Inativar pessoa não afeta consultas | ⚪ |
| [RN-23](regras.md#RN-23%20Telas%20mostram%20só%20ativos) | Telas mostram só ativos | 🟡 |
| [RN-24](regras.md#RN-24%20Inativos%20continuam%20editáveis%20na%20API) | Inativos editáveis pela API | ⚪ |
| [RN-25](regras.md#RN-25%20Parâmetro%20Ativo%20omitido) | Parâmetro `Ativo` omitido | 🟡 |
| [RN-26](regras.md#RN-26%20Edição%20exige%20registro%20válido) | Edição exige registro válido | 🟡 |
| [RN-27](regras.md#RN-27%20Validação%20dos%20cadastros%20novos) | Validação dos cadastros novos | 🟠 |
| [RN-28](regras.md#RN-28%20Erros%20devolvidos%20pela%20API) | Erros devolvidos pela API | 🟠 |
| [RN-29](regras.md#RN-29%20Erros%20nas%20telas) | Erros nas telas | 🟠 |
| [RN-30](regras.md#RN-30%20Formatação%20nas%20listas%20e%20no%20detalhe) | Formatação de datas, telefone e nomes | 🟠 |
| [RN-31](regras.md#RN-31%20Endereços%20fixos) | Endereços fixos entre web e API | 🟡 |

## Paciente

### RN-01 Nome do paciente

🟠 **Hoje:** o nome é obrigatório. Só a edição na tela limita o tamanho (menos de 100).

| Camada | O que aplica | Onde |
|---|---|---|
| API | não pode ser vazio; só espaços passa | `PacienteAplicacao.cs:107-110` |
| Banco | sem limite, aceita nulo | `Initial.cs:40`; `CristyContext.cs:16-18` |
| Web, cadastro | `required`; o limite de 100 não funciona | `PacienteNovo.jsx:20,62` |
| Web, edição | `required` e menos de 100 | `PacienteEditar.jsx:68,98` |

**Observação:** há um limite de 100 escrito em `PessoaConfigurations.cs:14`, mas ele não é aplicado ([BK-08](backlog.md#BK-08), [BK-15](backlog.md#BK-15), [BK-03](backlog.md#BK-03)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-02 E-mail do paciente

🟠 **Hoje:** o e-mail é obrigatório. O formato só é conferido na edição pela tela. Pode se repetir entre pacientes.

| Camada | O que aplica | Onde |
|---|---|---|
| API | não pode ser vazio; não confere formato nem repetição | `PacienteAplicacao.cs:111-114` |
| Banco | sem limite, aceita nulo | `Initial.cs:41`; `PessoaConfigurations.cs:15` (não aplicada) |
| Web, cadastro | campo de texto comum, `required`; limite não funciona | `PacienteNovo.jsx:20,76,81` |
| Web, edição | campo `email` do navegador e menos de 100 | `PacienteEditar.jsx:69,108` |

**Observação:** [BK-08](backlog.md#BK-08), [BK-15](backlog.md#BK-15), [BK-03](backlog.md#BK-03).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-03 Telefone do paciente

🟠 **Hoje:** a API exige exatamente 11 caracteres, que podem ser letras.

| Camada | O que aplica | Onde |
|---|---|---|
| API | exatamente 11 caracteres | `PacienteAplicacao.cs:115-118` |
| Banco | sem limite, aceita nulo | `Initial.cs:42`; `PessoaConfigurations.cs:16` (15, não aplicada) |
| Web, cadastro | aceita até 15; a checagem de 11 não funciona | `PacienteNovo.jsx:20,94` |
| Web, edição | até 11 e exige 11 | `PacienteEditar.jsx:70,127` |

**Observação:** front e back divergem. A mensagem de erro fala em 15 dígitos com máscara, e o exemplo no campo (`PacienteNovo.jsx:96`) também sugere máscara, que a API recusaria ([BK-09](backlog.md#BK-09), [BK-03](backlog.md#BK-03)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-04 Nascimento do paciente

🟡 **Hoje:** é recusado apenas o ano anterior a 120 anos atrás. Data futura é aceita.

| Camada | O que aplica | Onde |
|---|---|---|
| API | ano não pode ser menor que o atual menos 120 | `PacienteAplicacao.cs:102,119-122` |
| Banco | obrigatória | `Initial.cs:43` |
| Web | só obrigatória | `PacienteNovo.jsx:117`; `PacienteEditar.jsx:71,148` |

**Observação:** nascimento no futuro passa nas duas pontas ([BK-15](backlog.md#BK-15)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

## Dentista

### RN-05 Dados pessoais do dentista

🟠 **Hoje:** nome e e-mail obrigatórios; nascimento recusado só se for de mais de 120 anos atrás. Mesmas lacunas do paciente ([RN-01](regras.md#RN-01%20Nome%20do%20paciente), [RN-02](regras.md#RN-02%20E-mail%20do%20paciente), [RN-04](regras.md#RN-04%20Nascimento%20do%20paciente)).

| Camada | O que aplica | Onde |
|---|---|---|
| API | nome e e-mail não vazios; ano de nascimento | `DentistaAplicacao.cs:117,122-129,134-137` |
| Banco | nome e e-mail sem limite, aceitam nulo | `Initial.cs:23-26` |
| Web, cadastro | `required`; limites de 100 não funcionam | `DentistaNovo.jsx:23-26,95,114,151` |
| Web, edição | `required`, menos de 100, e-mail com formato | `DentistaEditar.jsx:98-99,130,140,147,181` |

**Observação:** [BK-08](backlog.md#BK-08), [BK-15](backlog.md#BK-15), [BK-03](backlog.md#BK-03).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-06 Telefone do dentista

🟠 **Hoje:** a API só exige que não seja vazio, ao contrário do paciente.

| Camada | O que aplica | Onde |
|---|---|---|
| API | não pode ser vazio, sem tamanho | `DentistaAplicacao.cs:130-133` |
| Web, cadastro | até 11; a checagem de 11 não funciona | `DentistaNovo.jsx:25,127` |
| Web, edição | até 11 e exige 11 | `DentistaEditar.jsx:100,159` |

**Observação:** paciente e dentista têm regras diferentes na API ([BK-09](backlog.md#BK-09)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-07 CRO obrigatório e com limite

🟡 **Hoje:** obrigatório, com até 20 caracteres. No cadastro, os espaços das pontas são retirados.

| Camada | O que aplica | Onde |
|---|---|---|
| API | não vazio, até 20; `Trim` no cadastro | `DentistaAplicacao.cs:50,138-141` |
| Banco | obrigatório, até 20 | `DentistaConfigurations.cs:12`; `Initial.cs:20` |
| Web, cadastro | `required` | `DentistaNovo.jsx:168` |
| Web, edição | menos de 20 | `DentistaEditar.jsx:101` |

**Observação:** CRO nulo enviado à API gera erro técnico em vez de mensagem (`DentistaAplicacao.cs:25,50`, [BK-13](backlog.md#BK-13)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-08 CRO único

🟡 **Hoje:** dois dentistas não podem ter o mesmo CRO, mesmo que um esteja inativo.

| Camada | O que aplica | Onde |
|---|---|---|
| API | confere no cadastro e na edição | `DentistaAplicacao.cs:25,53,109-113`; `DentistaRepositorio.cs:10-14` |
| Banco | índice único | `DentistaConfigurations.cs:13`; `ValidacaoCRO.cs:13-17` |

**Observação:** a edição confere o CRO sem espaços e grava o texto original (`DentistaAplicacao.cs:25,35`), o que permite burlar a unicidade pela API ([BK-14](backlog.md#BK-14)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-09 Formato do CRO

🟠 **Hoje:** o formato `CRO-UF 123456` (UF válida e 3 a 6 números) existe **só nas telas**. A API aceita qualquer texto.

| Camada | O que aplica | Onde |
|---|---|---|
| API | nenhum formato | `DentistaAplicacao.cs:138-141` |
| Web, cadastro | máscara ao digitar; a checagem de formato não funciona | `DentistaNovo.jsx:21,34,57-73` |
| Web, edição | máscara e formato obrigatório | `DentistaEditar.jsx:78-94,102` |

**Observação:** no cadastro, um CRO incompleto pode ser salvo ([BK-03](backlog.md#BK-03)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-10 Especialidade

🟡 **Hoje:** texto livre e obrigatório.

| Camada | O que aplica | Onde |
|---|---|---|
| API | não pode ser vazia, sem tamanho | `DentistaAplicacao.cs:142-145` |
| Banco | até 50, aceita nulo | `DentistaConfigurations.cs:14`; `Initial.cs:21` |
| Web, cadastro | só `required` | `DentistaNovo.jsx:186` |
| Web, edição | menos de 50 | `DentistaEditar.jsx:103` |

**Observação:** acima de 50, o erro só aparece no banco ([BK-15](backlog.md#BK-15), [BK-05](backlog.md#BK-05)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

## Consulta

### RN-11 Data da consulta

> [!CAUTION]
> **Prazo: 01/01/2027, daqui a 20 dias.** A correção do [BK-02](backlog.md#BK-02) está implementada, validada na etapa 08 (17 critérios atendidos e 3 parciais, aceitos por enquanto pelo dono) e revisada na 9.1 sem achado que bloqueie; fica **em validação** até a etapa 10 da CT-001.

🟠 ⏰ **Hoje:** a data da consulta vai de 5 anos atrás até hoje, no horário de Brasília, no cadastro **e** na edição. Na edição, a data já gravada pode ser mantida mesmo que seja anterior ao limite. Data futura é sempre recusada.

| Camada | O que aplica | Onde |
|---|---|---|
| API, cadastro e edição | intervalo acima; mensagem "A data da consulta deve estar entre DD/MM/AAAA e hoje." | `ConsultaAplicacao.cs:52,73,139-151` |
| API, data ausente, `null`, vazia ou incompleta | recusada com a mesma mensagem | `DataConsultaConversorJson.cs`; `ConsultaCadastrarDTO.cs`; `ConsultaAtualizarDTO.cs` |
| API, excluir | não confere a data | `ConsultaAplicacao.cs:99-106` |
| Web, cadastro | mesmo intervalo, conferido ao sair do campo e ao salvar | `dataConsulta.js`; `ConsultaNovo.jsx:57-67,100-122` |
| Web, edição | idem, com a data original mantida; data futura gravada é avisada ao abrir | `dataConsulta.js`; `ConsultaEditar.jsx:30-34,69-74,98-125` |

**Mensagens nas telas**

| Situação | Texto |
|---|---|
| Ajuda, abaixo do campo | "Informe uma data entre DD/MM/AAAA e hoje." |
| Vazia ou incompleta | "Informe a data da consulta." |
| Futura | "A data da consulta não pode ser futura." |
| Anterior ao limite | "A data da consulta não pode ser anterior a DD/MM/AAAA." |

**Observações**

- Em 29/02, o limite é 28/02 de cinco anos antes.
- Na edição, "Salvar" depende da descrição, não da data: a data inválida mostra a mensagem e nada é enviado.
- A [CT-001](demandas/CT-001-datas-da-consulta/03-criterios-de-aceite.md) decidiu: consulta de anos anteriores pode ser registrada ou corrigida dentro do limite; data futura é erro. Agendamento ficou fora.

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-12 Paciente e dentista da consulta

⚪ **Hoje:** só é possível registrar consulta com paciente e dentista existentes e ativos.

| Camada | O que aplica | Onde |
|---|---|---|
| API | confere existência e situação no cadastro | `ConsultaAplicacao.cs:63,110-117`; `BaseRepositorio.cs:13-17` |
| Banco | chaves estrangeiras com `Restrict` | `ConsultaConfigurations.cs:19-27` |
| Web | lista só ativos; escolha obrigatória | `ConsultaNovo.jsx:39,43,151,176` |

**Observação:** há ainda uma checagem de id negativo sem efeito prático (`ConsultaAplicacao.cs:126-133`).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-13 Troca de paciente ou dentista

⚪ **Hoje:** depois de registrada, a consulta não muda de paciente nem de dentista; só data e descrição.

- **Onde:** `ConsultaAtualizarDTO.cs:4-13`; `ConsultaAplicacao.cs:54-56`; `ConsultaEditar.jsx:52`
- **Observação:** para corrigir uma escolha errada, o caminho é excluir e registrar de novo.

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-14 Descrição da consulta

🟠 **Hoje:** obrigatória e sem limite de tamanho na API.

| Camada | O que aplica | Onde |
|---|---|---|
| API | não pode ser vazia; só espaços passa | `ConsultaAplicacao.cs:134-137` |
| Banco | obrigatória, sem limite | `ConsultaConfigurations.cs:14`; `Initial.cs:59` |
| Web, cadastro | menos de 1000, que não funciona | `ConsultaNovo.jsx:32,135` |
| Web, edição | não aceita só espaços; sem limite | `ConsultaEditar.jsx:27,137` |

**Observação:** o texto clínico é digitado em campo de uma linha (`ConsultaNovo.jsx:128`; `ConsultaEditar.jsx:130`) ([BK-03](backlog.md#BK-03), [BK-15](backlog.md#BK-15), [BK-22](backlog.md#BK-22)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-15 Status da consulta

🟡 **Hoje:** toda consulta nasce `Pendente` e nunca muda. `Processado` e `Validado` existem, mas não são usados.

- **Onde:** `Consulta.cs:18-21`; `StatusConsulta.cs:2-6`; `ConsultaConfigurations.cs:17`; botão sem ação em `ConsultaDetalhada.jsx:46`
- **Observação:** depende da fase D ([BK-17](backlog.md#BK-17)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-16 Resumo e informações relevantes

🟡 **Hoje:** os dois campos nunca são preenchidos. O detalhe mostra "Ainda não processado".

- **Onde:** mapeamento com limite 5000 em `ConsultaConfigurations.cs:15-16`; colunas `nvarchar(max)` em `Initial.cs:60-61`; exibição em `ConsultaDetalhada.jsx:21-22,103-114`
- **Observação:** o banco não impõe os 5000 declarados. A tela só mostra a análise se houver resumo e lê um item relevante por linha ([BK-17](backlog.md#BK-17)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-17 Edição e análise existente

⚪ **Hoje:** editar data ou descrição não altera o status nem limpa o resumo.

- **Onde:** `ConsultaAplicacao.cs:54-58`
- **Observação:** sem efeito enquanto não houver IA (pergunta 14 das [perguntas em aberto](product.md#Perguntas%20em%20aberto)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-18 Lista de consultas

🟡 **Hoje:** a lista traz as consultas ativas em ordem de cadastro, não de data. Não há busca nem filtro por paciente.

- **Onde:** `ConsultaRepositorio.cs:10-18`; `Consultas.jsx:59`
- **Observação:** dificulta achar o histórico do paciente ([BK-18](backlog.md#BK-18), [BK-20](backlog.md#BK-20)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

## Gerais

### RN-19 Acesso sem login

🔴 **Hoje:** qualquer pessoa que alcance o sistema vê e altera tudo. "Entrar" não pede usuário nem senha, e "Sair" só volta à tela inicial.

- **Onde:** API `Program.cs:54` (sem autenticação); web `Login.jsx:10-19`, `App.jsx:20-32`, `TopBar.jsx:11`
- **Observação:** envolve dados pessoais e clínicos ([BK-01](backlog.md#BK-01)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-20 Excluir é inativar

🟡 **Hoje:** "excluir" só marca o registro como inativo. Nada é apagado e não há `DELETE`.

- **Onde:** API `EntidadeBase.cs:6-14`, `PacienteAplicacao.cs:87-94`, `DentistaAplicacao.cs:98-105`, `ConsultaAplicacao.cs:99-106`; web `Pacientes.jsx:26`, `Dentistas.jsx:26`, `Consultas.jsx:28`
- **Observação:** ver reativação em [BK-19](backlog.md#BK-19). Há também a dúvida sobre exclusão definitiva e LGPD (pergunta 9 das [perguntas em aberto](product.md#Perguntas%20em%20aberto)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-21 Confirmação de exclusão

🟠 **Hoje:** as telas pedem confirmação antes de excluir. A API não tem essa etapa.

- **Onde:** `Pacientes.jsx:147-168`; `Dentistas.jsx:151-166`; `Consultas.jsx:152-172`
- **Observação:** na consulta, a pergunta não diz qual será excluída (`Consultas.jsx:156-163`, [BK-11](backlog.md#BK-11)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-22 Inativar pessoa não afeta consultas

⚪ **Hoje:** ao inativar paciente ou dentista, as consultas dele continuam ativas e na lista.

- **Onde:** `PacienteAplicacao.cs:87-94`; `DentistaAplicacao.cs:98-105`; `ConsultaRepositorio.cs:12-18`
- **Observação:** pergunta 6 das [perguntas em aberto](product.md#Perguntas%20em%20aberto).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-23 Telas mostram só ativos

🟡 **Hoje:** as listas pedem apenas ativos. Não há como ver nem reativar inativos pela tela, embora a API permita.

- **Onde:** `Pacientes.jsx:57`; `Dentistas.jsx:57`; `Consultas.jsx:59`
- **Observação:** [BK-19](backlog.md#BK-19).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-24 Inativos continuam editáveis na API

⚪ **Hoje:** pela API é possível obter e alterar um registro inativo.

- **Onde:** `BaseRepositorio.cs:43-49`; `ConsultaRepositorio.cs:20-27`; `PacienteAplicacao.cs:77`; `DentistaAplicacao.cs:28`; `ConsultaAplicacao.cs:44`
- **Observação:** sem item de backlog.

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-25 Parâmetro Ativo omitido

🟡 **Hoje:** se a chamada não informar `Ativo`, vale `false`: `DefinirSituacao` inativa e `Listar` traz só inativos. As telas sempre enviam.

- **Onde:** `PacienteController.cs:35,76`; `DentistaController.cs:30,71`; `ConsultaController.cs:58,96`
- **Observação:** [BK-12](backlog.md#BK-12).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-26 Edição exige registro válido

🟡 **Hoje:** a API recusa edição com id menor ou igual a zero. Para id que não existe, dentista e consulta devolvem mensagem; paciente gera erro técnico.

- **Onde:** `PacienteAplicacao.cs:77-79,127-130`; `DentistaAplicacao.cs:28,152-155`; `ConsultaAplicacao.cs:44,154-157`
- **Observação:** [BK-13](backlog.md#BK-13).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-27 Validação dos cadastros novos

🟠 **Hoje:** nos três cadastros, a checagem `isFormValid` da tela **não barra nada**. Valem os atributos do HTML (`required`, `maxLength`) e a API. A exceção é a data da consulta, que tem checagem própria ([RN-11](regras.md#RN-11%20Data%20da%20consulta)).

- **Onde:** `PacienteNovo.jsx:19,27,138`; `DentistaNovo.jsx:21,34,207`; `ConsultaNovo.jsx:27,73,206`
- **Observação:** `isFormValid` é `async`, e o resultado é sempre considerado verdadeiro. As telas de edição não têm esse problema ([BK-03](backlog.md#BK-03)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-28 Erros devolvidos pela API

🟠 **Hoje:** a API devolve o texto interno do erro, inclusive do banco. `Obter` responde 404 para qualquer falha; as demais ações, 400.

- **Onde:** `PacienteController.cs:30,43,57,71,85`; `DentistaController.cs:25,38,52,66,80`; `ConsultaController.cs:25,39,53,67,104`
- **Observação:** [BK-05](backlog.md#BK-05); mensagens trocadas em [BK-27](backlog.md#BK-27).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-29 Erros nas telas

🟠 **Hoje:** quando algo falha ao salvar, excluir ou carregar, o usuário não é avisado; o erro vai só para o console.

- **Onde:** `PacienteNovo.jsx:31-32`; `Pacientes.jsx:28-31,51-54`; `PacienteAPI.js:32-34`
- **Observação:** lista com falha parece vazia ([BK-04](backlog.md#BK-04), [BK-16](backlog.md#BK-16)). Dados pessoais também vão para o console ([BK-06](backlog.md#BK-06)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-30 Formatação nas listas e no detalhe

🟠 **Hoje:** datas em `pt-BR`; telefone de 11 dígitos como `(XX) XXXXX-XXXX`; nome e e-mail cortados em 30 caracteres nas listas.

- **Onde:** `Pacientes.jsx:68-69,99-116`; `Dentistas.jsx:70-71,101-118`; `Consultas.jsx:98-113`; `ConsultaDetalhada.jsx:70-75`
- **Observação:** a data da consulta é formatada com `timeZone: "UTC"` na lista e no detalhe. O detalhe mostrava um dia antes; a correção está em validação ([BK-10](backlog.md#BK-10)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:

### RN-31 Endereços fixos

🟡 **Hoje:** a web chama sempre `http://localhost:5219`, e a API só aceita o navegador vindo de `http://localhost:5173`.

- **Onde:** `client.js:4`; `Program.cs:26-34`
- **Observação:** é configuração, não regra de negócio, mas limita onde o sistema roda ([BK-23](backlog.md#BK-23)).

- [ ] Manter
- [ ] Mudar
- [ ] Remover
- Anotação:
