# 08 — Validação · CT-001 Datas da consulta

> 10/12/2026 · Persona: QA · Branch `demanda/CT-001-datas-da-consulta` · `HEAD` `2a8aabc` (o código não mudou desde `5e8eccf`; depois dele só entraram documentos)
> O QA não executou nada: leu os registros e o Git e abriu as capturas. A [rodada 02 de telas](evidencias/navegacao/2026-12-10-rodada-02/relatorio.md) foi executada pela sessão principal (Playwright MCP).

**Resultado:** 17 critérios atendidos, 3 parciais (CA-06 a 08), nenhum não verificado e nenhum não atendido. Falta pouco, mas **a demanda ainda não está validada por completo**. Os parciais foram aceitos por enquanto pelo dono ([decisões](08-validacao.md#Decisões%20do%20dono)).

## Recorte

| Dentro                                                                                          | Fora                                                            |
| ----------------------------------------------------------------------------------------------- | --------------------------------------------------------------- |
| CA-01 a CA-20 ([03](03-criterios-de-aceite.md))                                                 | Review do código e testes (etapa 09)                            |
| Diff de código desde o plano aprovado (`6e88a79..HEAD`); desde `5e8eccf` só entraram documentos | Correção dos documentos do E7, não reconferida aqui             |
| Registros da [07](07-execucao.md), E8 e rodada 02                                               | Banco `Cristy`, perfil `https`, `Production` depois da correção |
| Telas no Chromium, 1366x768, banco `Cristy_CT001`                                               | Celular, outros navegadores e tamanhos; BK-03 e BK-04           |

---

## Pendências

**Defeitos do produto:** nenhum da demanda em aberto foi reproduzido. A falha de subida em `Development`, introduzida no E2, foi reproduzida e corrigida ([antes](evidencias/E2/E2c-api-subida-antes.txt), [depois](evidencias/E2/E2c-api-subida.txt)).

| Nº | Gravidade | Pendência | Recomendação |
|---|---|---|---|
| L2 | Média | CA-06 a 08: na tela, CA-06 e 07 só no cadastro e sem envio; CA-08 só com equivalente na edição. A API não teve o relógio simulado por HTTP | Aceitar a simulação na aplicação; decisão do dono |
| L3 | Média | Resolvida: a rodada 02 entrou no commit `6ecee90` | Nada |
| L4 | Baixa | O HTTP do E8 rodou em `Production`; a tela gravou em `Development` só casos aceitos | Aceitar: o único código alterado depois foi o registro do relógio |
| L5 | Baixa | Registro da rodada 02: banco transcrito sem SQL, roteiro não salvo, balão nativo não capturado; as linhas da consulta futura e da consulta 17 não aparecem nas capturas da lista | Aceitar |
| L7 | Baixa | Defeitos anteriores à demanda: `key={paciente.Id}` e `key={dentista.Id}` ([Novo 156, 180](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx)) e `onClick={""}` ([Detalhada 46](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx)); o `git blame` os data de antes da demanda | Não corrigir aqui; anotada como [BK-35](../../backlog.md#BK-35) |
| L8 | Baixa | [Relatório E8](evidencias/E8/E8-api-relatorio.md) desatualizado; roteiro HTTP não salvo e log do banco só com estado inicial e final | Ler junto com os arquivos `E2c-*` |
| L9 | Baixa | `/openapi/v1.json` perdeu `type: string` em `dataConsulta` nos pedidos ([esquema](evidencias/E2/E2c-api-schema.txt)); nenhum CA cobre | Aceitar, como sugeriu a 7B do E3; decisão do dono |
| L10 | Baixa | Resolvida em 10/12/2026: referências de linha e `personas/aspnet-core.md` atualizadas | Nada |

## Decisões do dono

Registradas em 10/12/2026, depois da 9.1.

| Pendência | Decisão |
|---|---|
| L2: CA-06 a 08 parciais | Aceitos por enquanto. Os três seguem marcados como parciais |
| L4: HTTP do E8 em `Production` | Aceito sem repetir: depois do E8 o único código alterado foi o registro do relógio, que não muda a regra, e a API foi exercitada em `Development` depois (E2c e navegação) |
| L9: `/openapi/v1.json` sem `type` em `dataConsulta` | Aceito; anotado como [BK-32](../../backlog.md#BK-32) |
| A2 e A3 da [09](09-review-e-testes.md): botões que se deslocam e recusa sem aviso | Outra demanda, só de interface: [BK-34](../../backlog.md#BK-34) e [BK-33](../../backlog.md#BK-33), relacionados ao [BK-04](../../backlog.md#BK-04) |
| Marcas no checklist do [index.md](../../index.md) | Mantidas |
| L7: avisos de console anteriores à demanda | Registrar sem corrigir: [BK-35](../../backlog.md#BK-35), prioridade baixa |

---

## Matriz

Os parciais vêm primeiro. "HTTP" é pedido direto à API (09/12/2026); "tela" é a rodada 02 (10/12/2026), com datas equivalentes (decisão L1 do [plano](06-plan.md)); "simulação" é data forçada, na aplicação ou no navegador. Os números ao lado dos arquivos são linhas. "Registro" é o texto da sessão principal, sem captura própria.

| Critério e estado | Mudança no código | Esperado | Observado | Evidência | O que falta |
|---|---|---|---|---|---|
| **CA-06**<br>PARCIAL | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 19-25](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Em 29/02/2028: 28/02/2023 aceita, 27/02 recusada | Simulação na aplicação conforme; tela de cadastro com data simulada, sem envio: 28/02 sem mensagem, 27/02 recusada | [linhas 16-19](evidencias/E8/E8-api-relogio.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/18-simulado-bissexto.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Edição, gravação e HTTP |
| **CA-07**<br>PARCIAL | [Aplicação 141-143](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 6-17](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Às 22h de Brasília: hoje aceita, amanhã recusada | Simulação e HTTP anteriores; tela de cadastro às 23h30 simuladas: hoje sem mensagem, amanhã futura; sem envio | [linhas 20-23](evidencias/E8/E8-api-relogio.txt); [H01, H03, H05](evidencias/E8/E8-api-http.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/18-simulado-virada-do-dia.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Edição e gravação pela tela |
| **CA-08**<br>PARCIAL | [Aplicação 40-58, 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Em 04/01/2027, só a descrição de 28/12/2026 é salva | Simulação na aplicação: salva. Tela com navegador em 04/01/2027: só a descrição de consulta de 01/12/2026 salva (PUT 200); API com relógio real | [linha 24](evidencias/E8/E8-api-relogio.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/21-ca08-edicao-data-simulada.png), [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (id 18) | Consulta de 28/12/2026 até o banco, com API e tela em 2027 |
| **CA-01**<br>ATENDIDO | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 38-50](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Cria com hoje e com o limite, sem erro | HTTP e tela: hoje e limite gravados | [H01, H02, linhas 15-21](evidencias/E8/E8-api-http.txt); [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (ids 14, 15) | Nada |
| **CA-02**<br>ATENDIDO | [dataConsulta.js 44-45](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); [Novo 57-66, 105-108, 205](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 30-34, 110, 159](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Futura: mensagem ao sair e ao salvar; nada gravado | Tela: mensagem ao sair e ao salvar, no cadastro e na edição; sem envio | [cadastro](evidencias/navegacao/2026-12-10-rodada-02/02-cadastro-futura.png), [edição](evidencias/navegacao/2026-12-10-rodada-02/17-edicao-futura-recusada.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-03**<br>ATENDIDO | [dataConsulta.js 47-48](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); mesmos pontos do CA-02 | Anterior ao limite: mensagem nos dois momentos; nada gravado | Tela: mensagem do limite nos dois momentos e telas; sem envio | [cadastro](evidencias/navegacao/2026-12-10-rodada-02/04-cadastro-antes-do-limite.png), [edição](evidencias/navegacao/2026-12-10-rodada-02/14-edicao-antiga-trocada.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-04**<br>ATENDIDO | [dataConsulta.js 39](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); mesmos pontos do CA-02 | Vazia ou incompleta: "Informe a data da consulta." | Tela: vazia e incompleta, nos dois momentos; sem envio. Na incompleta há também validação nativa, cujo balão não foi capturado | [vazia](evidencias/navegacao/2026-12-10-rodada-02/05-cadastro-vazia.png), [incompleta](evidencias/navegacao/2026-12-10-rodada-02/06-cadastro-incompleta.png), [edição](evidencias/navegacao/2026-12-10-rodada-02/12-edicao-apaga-dia.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-05**<br>ATENDIDO | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | API recusa amanhã e véspera do limite, com a mensagem; nada gravado | HTTP: 400 em cadastro e edição; só linhas esperadas no banco | [H03–H06, linhas 27-45](evidencias/E8/E8-api-http.txt); [banco](evidencias/E8/E8-api-banco.txt) | Nada (ver L4) |
| **CA-09**<br>ATENDIDO | [Aplicação 40-58](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Nova data de 2025 e descrição salvas | HTTP e tela: data e descrição salvas | [H08, linha 57](evidencias/E8/E8-api-http.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/19-ca09-antes-de-salvar.png), [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (id 17) | Nada |
| **CA-10**<br>ATENDIDO | [Aplicação 52, 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [Editar 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Antiga mantida: sem mensagem; descrição salva | HTTP e tela: sem mensagem; descrição salva e data mantida | [H11, linha 75](evidencias/E8/E8-api-http.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/13-edicao-antiga.png), [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (id 12) | Nada |
| **CA-11**<br>ATENDIDO | [Aplicação 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 47](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Outra data antiga: recusa | HTTP e tela: outra data antiga recusada; sem PUT | [H12, linha 81](evidencias/E8/E8-api-http.txt); [tela](evidencias/navegacao/2026-12-10-rodada-02/14-edicao-antiga-trocada.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-12**<br>ATENDIDO | [Detalhada 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx); [Consultas (sem alteração)](../../../-%20Cristy%20web/src/pages/Consultas/Consultas.jsx) | Futura visível na lista e no detalhe, data inalterada | Tela: 15/01/2027 na lista e no detalhe. A linha da lista só consta do registro | [detalhe](evidencias/navegacao/2026-12-10-rodada-02/10-detalhe-futura.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-13**<br>ATENDIDO | [Editar 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Mensagem de futura ao abrir | Tela: mensagem ao abrir | [tela](evidencias/navegacao/2026-12-10-rodada-02/15-edicao-futura-ao-abrir.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-14**<br>ATENDIDO | [Aplicação 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [Editar 41-42](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Só descrição em consulta futura: recusa | HTTP e tela: recusa, sem PUT; banco inalterado | [H14, linha 95](evidencias/E8/E8-api-http.txt); [tela ao abrir](evidencias/navegacao/2026-12-10-rodada-02/15-edicao-futura-ao-abrir.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-15**<br>ATENDIDO | [Aplicação 40-58](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Trocar para hoje e salvar | HTTP e tela: salva com a data de hoje | [H15, linha 101](evidencias/E8/E8-api-http.txt); [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (id 13) | Nada |
| **CA-16**<br>ATENDIDO | [Detalhada 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx) | 01/12/2026 na lista, no detalhe e na edição | Tela: 01/12/2026 na lista, no detalhe e na edição (antes, detalhe 30/11) | [lista](evidencias/navegacao/2026-12-10-rodada-02/08-lista.png), [detalhe](evidencias/navegacao/2026-12-10-rodada-02/09-detalhe-01-12.png), [edição](evidencias/navegacao/2026-12-10-rodada-02/11-edicao-01-12.png) | Nada |
| **CA-17**<br>ATENDIDO | [dataConsulta.js 32-34](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); [Novo 121](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 124](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Texto de ajuda com o limite; sem a frase do dentista | Tela: ajuda com 10/12/2021 nas duas; sem a frase do dentista | [cadastro](evidencias/navegacao/2026-12-10-rodada-02/01-cadastro-ajuda.png), [edição](evidencias/navegacao/2026-12-10-rodada-02/11-edicao-01-12.png) | Nada |
| **CA-18**<br>ATENDIDO | [Novo 27, 73, 206](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx) (regra de descrição não alterada) | Descrição com 1000 ou mais: como antes | HTTP e tela: descrição longa aceita, como antes | [H17, linha 115](evidencias/E8/E8-api-http.txt); [base E1](evidencias/E1/E1-api-http.txt); [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) (id 16, 1022) | Nada |
| **CA-19**<br>ATENDIDO | [Novo 57-61, 108](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 30-34, 110](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Mensagem some ao corrigir e sair do campo | Tela: mensagem some ao corrigir e sair, no cadastro e na edição | [cadastro](evidencias/navegacao/2026-12-10-rodada-02/03-cadastro-corrigida.png), [registro](evidencias/navegacao/2026-12-10-rodada-02/observado.txt) | Nada |
| **CA-20**<br>ATENDIDO | [Conversor](../../../-%20Cristy%20Back/Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs); [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Sem data ou incompleta: 400 com a mensagem; nada gravado | HTTP: 14 formas, cadastro e edição, todas recusadas | [V01–V14, linhas 121-283](evidencias/E8/E8-api-http.txt) | Nada (ver L4) |

---

## Comandos com evidência

Resultados registrados por quem executou; nenhum foi repetido aqui.

| Passo | Comando ou ação | Resultado | Evidência |
|---|---|---|---|
| E1 | `dotnet build "- Cristy Back.slnx" --no-incremental` | 0 erros, 14 avisos | [log](evidencias/E1/E1-dotnet-build.txt) |
| E1 | `npm run lint` · `npm run build` | 9 avisos · 432 módulos | [lint](evidencias/E1/E1-web-lint.txt) · [build](evidencias/E1/E1-web-build.txt) |
| E1 | `dotnet ef database update` | Concluído em `Cristy_CT001` | [log](evidencias/E1/E1-ef-database-update.txt) · [destino](evidencias/E1/E1-ef-destino.txt) |
| E2, E3 | `dotnet build` | 0 erros, 14 avisos | [E2](evidencias/E2/E2-dotnet-build.txt) · [E3](evidencias/E3/E3-dotnet-build.txt) |
| E4, E5, E6 | `npm run lint` | 9 avisos | [E4](evidencias/E4/E4-web-lint.txt) · [E5](evidencias/E5/E5-web-lint.txt) · [E6](evidencias/E6/E6-web-lint.txt) |
| E4, E5, E6 | `npm run build` | 433 módulos, saída 0 | [E4](evidencias/E4/E4-web-build.txt) · [E5](evidencias/E5/E5-web-build.txt) · [E6](evidencias/E6/E6-web-build.txt) |
| E8 | `dotnet run --no-build --launch-profile http`, antes da correção | **Falhou**: API não sobe | [log](evidencias/E8/E8-api-subida.txt) |
| E8 | Pedidos HTTP em `Production` (cliente não registrado) | H01–H17 e V01–V14 aprovados | [log](evidencias/E8/E8-api-http.txt) |
| E8 | Programa temporário | 20 casos, 0 falhas | [saída](evidencias/E8/E8-api-relogio.txt) · [fonte](evidencias/E8/E8-api-relogio-programa.txt) |
| E2c | `dotnet build`, antes e depois | 0 erros, 14 avisos | [antes](evidencias/E2/E2c-dotnet-build-antes.txt) · [depois](evidencias/E2/E2c-dotnet-build.txt) |
| E2c | `dotnet run --no-build --launch-profile http`, depois | No ar em `Development` | [log](evidencias/E2/E2c-api-subida.txt) |
| E2c | Cinco gravações e listagem por HTTP; leitura do Swagger | Aprovadas; `string`/`date` | [HTTP](evidencias/E2/E2c-api-http.txt) · [esquema](evidencias/E2/E2c-api-schema.txt) |
| Rodada 02 | Navegação pelo Playwright MCP, API em `Development` e web em Vite, pela sessão principal (comandos de subida não registrados) | 9 gravações (3 POST, 6 PUT), todas 200; recusas sem envio | [relatório](evidencias/navegacao/2026-12-10-rodada-02/relatorio.md) · [rede](evidencias/navegacao/2026-12-10-rodada-02/rede.txt) · [console](evidencias/navegacao/2026-12-10-rodada-02/console.log) |

**Não executados ou não confirmados:** CA-06 e 07 na edição e com envio, CA-08 com as datas do critério, e testes automatizados (o projeto não tem).

---

## O que existe

A regra de data tem a API como autoridade, com relógio injetado e fuso de Brasília, e um único módulo da web a repete para avisar o dentista antes do envio. Data ausente ou ilegível chega à mensagem da própria regra. Na edição, a data gravada é lida antes de ser sobrescrita, o que permite manter consultas antigas. Não há migration nem mudança de rota.

## O que foi comprovado

API e telas concordam nos casos observados: o que a tela recusa não é enviado, e o que ela aceita foi gravado pela API. O dia anterior no detalhe, visto no ponto de partida, não se repetiu. O texto antigo de ajuda do cadastro desapareceu. Builds e lint não trouxeram avisos novos, e os avisos de console observados não vêm de linhas alteradas pela demanda.

## O que falta validar

Os três parciais dependem de datas ou horários que as telas só puderam simular: a simulação mostra a regra, mas não o caminho inteiro até o banco com a API no mesmo "hoje". A aceitação desse limite é do dono, que o aceitou por enquanto em 10/12/2026.
