# 08 — Validação · CT-001 Datas da consulta

> 10/12/2026 · Persona: QA · Branch `demanda/CT-001-datas-da-consulta` · `HEAD` `5e8eccf`
> Nada foi executado nesta etapa. Houve leitura, Git de leitura e abertura das capturas.

**Resultado:** 2 critérios atendidos, 10 parciais, 8 não verificados, nenhum não atendido. **A demanda ainda não está validada:** nenhuma tela foi observada depois da alteração.

## Recorte

| Dentro | Fora |
|---|---|
| CA-01 a CA-20 ([03](03-criterios-de-aceite.md)) | Telas depois da alteração (etapa 09, por decisão do dono) |
| Diff de código desde o plano aprovado (`6e88a79..HEAD`) | Review do código e testes (etapa 09) |
| Registros da [07](07-execucao.md) e arquivos de `evidencias/`, inclusive os do E8 ainda não commitados | Correção dos documentos do E7, não reconferida aqui |
| API sobre o banco de teste `Cristy_CT001` | Banco `Cristy`, perfil `https`, `Production` depois da correção, BK-03 e BK-04 |

---

## Pendências

**Defeitos do produto:** nenhum em aberto foi reproduzido. A falha de subida em `Development`, introduzida no E2, foi reproduzida e corrigida ([antes](evidencias/E2/E2c-api-subida-antes.txt), [depois](evidencias/E2/E2c-api-subida.txt)).

| Nº | Gravidade | Pendência | Recomendação |
|---|---|---|---|
| L1 | Alta | Telas sem observação, com prazo em 01/01/2027 | Validar na 9.3 com o Playwright MCP |
| L2 | Média | CA-06 a 08 sem HTTP com as datas literais; a simulação usa repositórios falsos | Simular a data no navegador na 9.3 e decidir se basta para a API |
| L3 | Média | O HTTP do E8 rodou em `Production`, antes da correção; em `Development` repetiu-se só um [recorte](evidencias/E2/E2c-api-http.txt) | Aceitar: depois do E8, o único código alterado foi o registro do relógio |
| L4 | Média | A consulta 8 deixou de ser futura no CA-15 | Preparar outra massa em `Cristy_CT001` antes da 9.3 |
| L5 | Média | `evidencias/E8/` não está commitada, e a 07 aponta para ela | Incluir no commit da 08 |
| L6 | Baixa | O [relatório E8](evidencias/E8/E8-api-relatorio.md) está desatualizado: subida bloqueada, Swagger só em cópia, massa até a consulta 9 | Ler junto com os arquivos `E2c-*` |
| L7 | Baixa | `/openapi/v1.json` perdeu `type: string` em `dataConsulta` nos dois pedidos ([esquema](evidencias/E2/E2c-api-schema.txt)); nenhum CA cobre | Aceitar, como sugeriu a 7B do E3; decisão do dono |
| L8 | Baixa | O roteiro HTTP do E8 não foi salvo; o log do banco traz só os estados inicial e final | Aceitar |
| L9 | Baixa | Referências de linha deslocadas e `personas/aspnet-core.md` desatualizada, apontadas na 07 | Tratar na etapa 10 |

---

## Matriz

"HTTP" é pedido real à API com banco de teste, com "hoje" em 09/12/2026 e datas equivalentes (decisão L1 do [plano](06-plan.md)). "Simulação" é o programa temporário que chama a aplicação, sem HTTP nem banco. "Só compilação" não demonstra comportamento. Os números ao lado dos arquivos são linhas.

| Critério e estado | Mudança no código | Esperado | Observado | Evidência | O que falta |
|---|---|---|---|---|---|
| **CA-05**<br>ATENDIDO | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | API recusa amanhã e véspera do limite, com a mensagem; nada gravado | HTTP: 400 em cadastro e edição; só linhas esperadas no banco | [H03–H06, linhas 27-45](evidencias/E8/E8-api-http.txt); [banco](evidencias/E8/E8-api-banco.txt) | Nada (ver L3) |
| **CA-20**<br>ATENDIDO | [Conversor](../../../-%20Cristy%20Back/Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs); [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Sem data ou incompleta: 400 com a mensagem; nada gravado | HTTP: 14 formas, cadastro e edição, todas recusadas | [V01–V14, linhas 121-283](evidencias/E8/E8-api-http.txt) | Nada (ver L3) |
| **CA-01**<br>PARCIAL | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 38-50](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Cria com hoje e com o limite, sem erro | HTTP: 200 e linha gravada | [H01, H02, linhas 15-21](evidencias/E8/E8-api-http.txt) | Cadastro pela tela |
| **CA-02**<br>NÃO VERIFICADO | [dataConsulta.js 44-45](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); [Novo 57-66, 105-108, 205](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 30-34, 110, 159](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Futura: mensagem ao sair e ao salvar; nada gravado | Sem observação | Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Amanhã, no cadastro e na edição |
| **CA-03**<br>NÃO VERIFICADO | [dataConsulta.js 47-48](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); mesmos pontos do CA-02 | Anterior ao limite: mensagem nos dois momentos; nada gravado | Sem observação | Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Véspera do limite, nas duas telas |
| **CA-04**<br>NÃO VERIFICADO | [dataConsulta.js 39](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); mesmos pontos do CA-02 | Vazia ou incompleta: "Informe a data da consulta." | Sem observação | Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Apagar tudo; apagar só dia, mês ou ano |
| **CA-06**<br>PARCIAL | [Aplicação 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 19-25](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Em 29/02/2028: 28/02/2023 aceita, 27/02 recusada | Simulação na aplicação: conforme esperado | [linhas 16-19](evidencias/E8/E8-api-relogio.txt) | HTTP e tela |
| **CA-07**<br>PARCIAL | [Aplicação 141-143](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 6-17](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Às 22h de Brasília: hoje aceita, amanhã recusada | Simulação conforme; HTTP às 23h31: 09/12 aceita, 10/12 recusada | [linhas 20-23](evidencias/E8/E8-api-relogio.txt); [H01, H03, H05](evidencias/E8/E8-api-http.txt) | Tela com data simulada |
| **CA-08**<br>PARCIAL | [Aplicação 40-58, 139-150](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Em 04/01/2027, só a descrição de 28/12/2026 é salva | Simulação: salva (repositório falso) | [linha 24](evidencias/E8/E8-api-relogio.txt) | Banco e tela |
| **CA-09**<br>PARCIAL | [Aplicação 40-58](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Nova data de 2025 e descrição salvas | HTTP: ambas gravadas | [H08, linha 57](evidencias/E8/E8-api-http.txt) | Tela de edição |
| **CA-10**<br>PARCIAL | [Aplicação 52, 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [Editar 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Antiga mantida: sem mensagem; descrição salva | HTTP: salva, data mantida | [H11, linha 75](evidencias/E8/E8-api-http.txt) | Tela de edição |
| **CA-11**<br>PARCIAL | [Aplicação 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [dataConsulta.js 47](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js) | Outra data antiga: recusa | HTTP: 400, nada gravado | [H12, linha 81](evidencias/E8/E8-api-http.txt) | Tela: mensagem, sem `PUT` |
| **CA-12**<br>NÃO VERIFICADO | [Detalhada 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx); [Consultas (sem alteração)](../../../-%20Cristy%20web/src/pages/Consultas/Consultas.jsx) | Futura visível na lista e no detalhe, data inalterada | Telas: sem observação. API devolve 15/01/2027 | [H13, linha 89](evidencias/E8/E8-api-http.txt) (só API) | Lista e detalhe |
| **CA-13**<br>NÃO VERIFICADO | [Editar 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Mensagem de futura ao abrir | Sem observação | Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Abrir consulta futura (ver L4) |
| **CA-14**<br>PARCIAL | [Aplicação 146](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs); [Editar 41-42](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Só descrição em consulta futura: recusa | HTTP: 400, nada gravado | [H14, linha 95](evidencias/E8/E8-api-http.txt) | Tela: mensagem, sem `PUT` |
| **CA-15**<br>PARCIAL | [Aplicação 40-58](../../../-%20Cristy%20Back/Cristy.Aplicacao/ConsultaAplicacao.cs) | Trocar para hoje e salvar | HTTP: salva com a nova data | [H15, linha 101](evidencias/E8/E8-api-http.txt) | Tela de edição |
| **CA-16**<br>NÃO VERIFICADO | [Detalhada 72-74](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaDetalhada/ConsultaDetalhada.jsx) | 01/12/2026 na lista, no detalhe e na edição | Antes: detalhe 30/11. Depois: sem observação. API devolve 01/12 | [T1, antes da mudança](evidencias/navegacao/2026-12-08-rodada-01/T1-detalhe.png); [H16, linha 109](evidencias/E8/E8-api-http.txt) (só API) | As três telas, em `pt-BR` e Brasília |
| **CA-17**<br>NÃO VERIFICADO | [dataConsulta.js 32-34](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js); [Novo 121](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 124](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Texto de ajuda com o limite; sem a frase do dentista | Antes: frase do dentista. Depois: sem observação | [T2, antes da mudança](evidencias/navegacao/2026-12-08-rodada-01/T2-formulario.png); Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Cadastro e edição |
| **CA-18**<br>PARCIAL | [Novo 27, 73, 206](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx) (regra de descrição não alterada) | Descrição com 1000 ou mais: como antes | HTTP: 1125 caracteres aceitos; base de 1000 antes | [H17, linha 115](evidencias/E8/E8-api-http.txt); [base E1](evidencias/E1/E1-api-http.txt) | Cadastro pela tela, contra [T2, antes da mudança](evidencias/navegacao/2026-12-08-rodada-01/T2-formulario.png) |
| **CA-19**<br>NÃO VERIFICADO | [Novo 57-61, 108](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx); [Editar 30-34, 110](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx) | Mensagem some ao corrigir e sair do campo | Sem observação | Só compilação: [build E6](evidencias/E6/E6-web-build.txt) | Cadastro e edição |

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

**Não executados ou não confirmados:** navegação pelas telas depois da mudança e testes automatizados (o projeto não tem).

---

## O que existe

A regra de data passou a ter a API como autoridade, com o relógio injetado e o fuso de Brasília, e a mesma regra é repetida num único módulo da web para avisar o dentista antes do envio. A data ausente ou ilegível chega à mesma mensagem, em vez do erro automático do JSON. Na edição, a data gravada é lida antes de ser sobrescrita, o que permite manter consultas antigas. Não há migration nem mudança de rota.

## O que foi comprovado

A evidência é forte para a API: pedidos reais, com conferência no banco, cobrem recusas e gravações, e a subida em `Development` prova a injeção do relógio e a resolução do fuso. As datas literais de 2027 e 2028 têm alcance menor, porque não passam por HTTP, conversor nem banco. Builds e lint mostram que a mudança não trouxe avisos novos, sem dizer nada sobre a regra.

## O que falta validar

Toda a interface alterada. As capturas da [rodada 01](evidencias/navegacao/2026-12-08-rodada-01/relatorio.md) são anteriores à mudança e servem só de comparação. Na 9.3, além dos cenários da matriz, convém conferir no banco o que foi ou não gravado e observar as hipóteses da 07: aviso nativo do navegador sobre a mensagem, primeiro clique perdido pelo deslocamento dos botões e "Salvar" desabilitado com descrição vazia. O envio com o `Content-Type` que a web usa também não foi repetido depois da mudança.
