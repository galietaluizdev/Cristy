    # 10 — Entrega · CT-001 Datas da consulta

> 12/12/2026 · Passagem 10.1 · Persona: Tech Lead · Branch `demanda/CT-001-datas-da-consulta` · Diff desde `cccffff~1` até `842274d`
> **Recorte:** síntese da entrega a partir de [02](02-historia-rica.md), [03](03-criterios-de-aceite.md), [06](06-plan.md), [07](07-execucao.md), [08](08-validacao.md), [09](09-review-e-testes.md) e do diff de código. Nada foi executado nesta passagem; os resultados abaixo são os registrados pelas etapas anteriores.

**Situação:** a mudança está pronta para a decisão do dono, **mas a demanda não está totalmente validada**. Dos 20 critérios, 17 estão atendidos e **3 (CA-06, CA-07 e CA-08) seguem parciais**, aceitos por enquanto pelo dono. A 09 não encontrou achado que bloqueie.

## Problema

As regras da data da consulta divergiam: a API aceitava só o ano vigente ou posterior, o cadastro aceitava qualquer data e a edição aceitava de um ano atrás até hoje. Por isso, **a partir de 01/01/2027 a API passaria a recusar consultas de 2026**, mesmo quando só a descrição mudasse (BK-02, prazo de 01/01/2027). Havia também a data exibida um dia antes no detalhe (BK-10) e o texto de ajuda errado no cadastro ("Insira data de nascimento do dentista", parte do BK-26).

A necessidade confirmada é uma regra única, a mesma na API, no cadastro e na edição: da data de 5 anos atrás (mesmo dia e mês, 28/02 se hoje for 29/02) até hoje, no horário de Brasília. Na edição, a data já gravada pode ser mantida mesmo antiga, e data futura é sempre recusada.

## Solução

A API é a autoridade da regra. `ConsultaAplicacao` passou a receber um relógio injetado (`TimeProvider`, registrado como `Singleton`), calcula "hoje" em Brasília e recusa com a mensagem do intervalo. Na edição, a data gravada é lida **antes** de ser sobrescrita, o que permite manter a consulta antiga. Um conversor de JSON leva data ausente, vazia, incompleta ou de tipo errado à mesma mensagem, em vez do erro automático.

Na web, um módulo único (`dataConsulta.js`) repete a regra para avisar antes do envio, ao sair do campo e ao salvar, com mensagem por motivo. O botão Salvar não depende da data, para que a mensagem apareça. O detalhe passou a formatar a data em UTC, como a lista. Não há migration nem mudança de rota ou de contrato, além do esquema descrito no BK-32.

## Alterações

- API: [`ConsultaAplicacao.cs`](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) (regra, relógio, validação antes de sobrescrever); [`DataConsultaConversorJson.cs`](../../../-%20Cristy%20Back/Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs) (novo); `ConsultaCadastrarDTO.cs` e `ConsultaAtualizarDTO.cs` (atributo do conversor); `Program.cs` (relógio `Singleton`).
- Web: [`dataConsulta.js`](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) (novo); `ConsultaNovo.jsx` e `ConsultaEditar.jsx` (mensagem, ajuda, `isFormValid`); `ConsultaDetalhada.jsx` (`timeZone: "UTC"`).
- Documentos: `README.md` (aviso do prazo), `architecture.md`, `product.md`, `regras.md`, `ui.md`, `index.md`, `backlog.md` e `personas/aspnet-core.md`, além desta pasta.

## Validação

Build e lint não trouxeram aviso novo (0 erros e 14 avisos no .NET; 9 avisos no lint, iguais aos do ponto de partida). A API foi exercitada por pedidos HTTP (H01–H17 e V01–V14, [E8](evidencias/E8/E8-api-http.txt)) e por uma simulação de relógio com 20 casos ([saída](evidencias/E8/E8-api-relogio.txt)). As telas foram percorridas na [rodada 02](evidencias/navegacao/2026-12-10-rodada-02/relatorio.md): 16 cenários, 15 passaram e 1 (N15) não foi executado, sem falhas. Os roteiros T1 a T5 da 9.2 somaram 138 verificações aprovadas ([E9](evidencias/E9/)).

O alcance é limitado. Os testes **são roteiros temporários fora do projeto**, que segue sem testes automatizados: nada barra uma mudança futura na regra (BK-36). A tela usou datas equivalentes e simuladas, e o HTTP do E8 rodou em `Production`, aceito pelo dono. Conferido apenas em Chromium, 1366x768, banco `Cristy_CT001`.

| Critério | Estado | Evidência | Pendência |
|---|---|---|---|
| CA-01 a 05, 09 a 20 | Atendidos | [08](08-validacao.md#Matriz) | Nenhuma |
| CA-06 (29/02) | **Parcial** | simulação na aplicação; tela só no cadastro, sem envio | Edição, gravação e HTTP |
| CA-07 (virada do dia, 22h) | **Parcial** | simulação e HTTP; tela às 23h30 simuladas, sem envio | Edição e gravação pela tela |
| CA-08 (04/01/2027, descrição de 28/12/2026) | **Parcial** | simulação na aplicação e T2; tela com consulta de 01/12/2026 | Consulta de 28/12/2026 até o banco, com API e tela em 2027 (N15) |

## Riscos

- **CA-06 a 08 parciais:** só a data simulada comprova a regra nesses casos; nada rodou de ponta a ponta no dia real. Aceito por enquanto pelo dono.
- **Divergência de relógio (A3, [BK-33](../../backlog.md#BK-33)):** a tela usa o relógio do navegador; se divergir do servidor, a API recusa e o aviso fica só no console (BK-04).
- **Botões que se deslocam (A2, [BK-34](../../backlog.md#BK-34)):** hipótese não reproduzida; um clique pode se perder, sem gravar dado errado.
- **Esquema sem `type: string` (A1, [BK-32](../../backlog.md#BK-32)):** só afeta clientes gerados a partir do `/openapi/v1.json`.
- **Sem evidência:** ano com mais de quatro dígitos no campo da tela e na API; celular e outros navegadores; banco `Cristy`.
- **Fora do escopo e anteriores à demanda:** BK-03 (duplicidade ao salvar), BK-06 (descrição clínica no console), [BK-35](../../backlog.md#BK-35) (avisos de console).

## Próximos passos

Separados do que foi entregue; nada abaixo foi feito.

- Decisão do dono sobre CA-06 a 08 parciais (aceitar ou exercitar o N15 antes de **01/01/2027**): decidida em 12/12/2026, aceitos como parciais; o N15 fica opcional.
- Situação final decidida: BK-02 e BK-10 concluídos em 12/12/2026, após o dono aceitar o L1 (CA-06/07/08 parciais). Commit somente com OK do dono.
- Demanda de interface: BK-33, BK-34 e BK-04. Esquema da API: BK-32. Testes automatizados: BK-36 (infraestrutura a decidir pelo dono).

## Divergências entre registros e a mudança real

- A 09 ("Pendências e situação") ainda diz que a E9 e a atualização do 09 estão sem commit; elas foram commitadas em `842274d`.
- O `backlog.md` diz "Hoje é 10/12/2026: faltam 22 dias"; em 12/12/2026 faltam 20.
- Os cabeçalhos da 08 e da 09 citam `HEAD` `2a8aabc` e `6ecee90`; o código não mudou desde `5e8eccf`, só documentos.
- Código do diff conferido contra a 07 e a 08: coincide com o descrito. O `ConsultaNovo.jsx` mantém `console.log(paciente, ...)` anteriores à demanda; o diff não os introduz.
