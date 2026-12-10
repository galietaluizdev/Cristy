# 09 — Review e testes · CT-001 Datas da consulta

> 10/12/2026 · Passagens 9.1 e 9.2 · Persona: QA · `git diff cccffff~1 HEAD` no back e no web (`HEAD` `6ecee90`) · Nada foi executado nestas passagens

## Conclusão

**Sem achado que bloqueie a entrega.** Não há problema de prioridade Alta ou Média no código. Há um achado confirmado e duas hipóteses, todos de prioridade Baixa. CA-06 a 08 seguem parciais na [08](08-validacao.md), e o dono aceitou essa evidência por enquanto ([decisões](09-review-e-testes.md#Decisões%20do%20dono)).

## Escopo revisado

Foram lidos os nove arquivos de código do diff contra os [critérios](03-criterios-de-aceite.md) e o [plano](06-plan.md), além do diff dos documentos do E7. Na API, a regra confere o intervalo no fuso de Brasília, lê a data gravada antes de sobrescrevê-la e leva entradas ilegíveis à mesma mensagem. Nas telas, um único módulo repete a regra para cadastro e edição. Não há migration, mudança de rota nem novo registro de dados em console.

## Achados

| Nº | Classificação e prioridade | Local e evidência | Condição e efeito | Como confirmar |
|---|---|---|---|---|
| A1 | **Confirmado · Baixa:** só afeta o contrato publicado | [Conversor](../../../-%20Cristy%20Back/Cristy.Aplicacao/Models/Consulta/DataConsultaConversorJson.cs), aplicado em `ConsultaCadastrarDTO.cs:9` e `ConsultaAtualizarDTO.cs:8`; [esquema](evidencias/E2/E2c-api-schema.txt), linhas 10-12 | `/openapi/v1.json` perde `type: string` nos pedidos; um cliente gerado a partir dele pode tipar mal a data. O Swagger continua correto | Ler os dois esquemas |
| A2 | **Hipótese · Baixa:** exigiria um segundo clique, sem gravar dado errado | [Editar](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaEditar/ConsultaEditar.jsx):110-125 e 145-163; [Novo](../../../-%20Cristy%20web/src/pages/Consultas/ConsultaNovo/ConsultaNovo.jsx):108-119 | A mensagem aparece ou some ao sair do campo e desloca os botões. Um clique em Cancelar ou Salvar, com o foco na data, pode se perder | Na edição, com foco na data, clicar na borda inferior do botão |
| A3 | **Hipótese · Baixa:** depende de relógio errado no computador | [dataConsulta.js](../../../-%20Cristy%20web/src/pages/Consultas/dataConsulta.js):6-17; `ConsultaNovo.jsx:77-79`; `ConsultaEditar.jsx:55-56` | A tela usa o relógio do navegador e a API, o do servidor. Se divergirem, a tela aceita, a API recusa e o aviso fica só no console (BK-04) | Adiantar o relógio do navegador e salvar com a data de "amanhã" real |

## Riscos e itens descartados

O risco mais grave seria gravar uma data errada, e a API continua sendo a autoridade: o que a tela deixar passar é conferido de novo. Foram descartados, por leitura e pelos registros: divergência entre API e web em 29/02 (ambas chegam a 28/02); objeto ou lista no campo da data (recusados, V10 a V14 do [E8](evidencias/E8/E8-api-http.txt)); ano com mais de quatro dígitos (a web compara como número e a API recusa o formato); e validação depois de sobrescrever a data gravada. `DateOnly.MinValue` como marcador só passaria numa edição se a linha já tivesse essa data, o que a API não permite criar.

**Fora do escopo, anteriores à demanda:** BK-03 mantém Salvar habilitado durante o envio do cadastro, com risco de consulta duplicada; `ConsultaAPI.js:12` registra no console o envelope com a descrição clínica (BK-06). **Opcional:** testes automatizados da regra, com cenários em [Lacunas de testes](09-review-e-testes.md#Lacunas%20de%20testes%20(9.2)).

## Testes e cobertura

| Situação | Conteúdo |
|---|---|
| Comprovado em registros | Build e lint sem aviso novo; HTTP H01-H17 e V01-V14; [simulação com 20 casos](evidencias/E8/E8-api-relogio.txt); telas da rodada 02 |
| Apenas proposto | Confirmações de A2 e A3; testes automatizados (não existem) |
| Sem evidência | N15 (datas de CA-06 a 08 na edição, até gravar); ano com mais de quatro dígitos na tela, previsto no E4 |

Nos demais critérios (CA-01 a 05 e 09 a 20) e passos E2 a E6, o review não encontrou desvio de comportamento além dos achados acima.

## Navegação (9.3)

A [rodada 02](evidencias/navegacao/2026-12-10-rodada-02/relatorio.md), executada pela sessão principal, registra 16 cenários: 15 passaram e 1 não foi executado (N15), sem falhas ou bloqueios.

## Limites da cobertura

Este review é estático. Não repetiu a validação, não abriu as capturas e não leu a etapa 07. Dos registros, conferiu o relatório e o observado da rodada 02, a simulação, o esquema e parte do HTTP. Os pedidos H e V rodaram antes da correção do relógio e fora de `Development`. Não foram verificados celular, outros navegadores, Linux sem dados de fuso nem o banco `Cristy`.

## Lacunas de testes (9.2)

**Cobertura atual:** o projeto não tem testes automatizados. O que protege a regra hoje são registros de uma execução: o programa temporário com relógio e repositórios falsos ([20 casos](evidencias/E8/E8-api-relogio.txt), mantido fora do repositório, com o fonte copiado nas evidências), os pedidos HTTP do E8 e a rodada 02 de telas. Nada disso roda de novo sozinho, então uma mudança futura na regra não seria barrada.

Os cenários abaixo são **propostas: nenhum foi criado nem executado**. A seleção cabe ao dono.

| ID | Critérios e prioridade | Nível e preparação | Ação | Resultado esperado | Motivo da prioridade |
|---|---|---|---|---|---|
| T1 | CA-09, 10, 11, 14, 15 · **Alta** | Aplicação com repositório falso; consultas de 10/03/2020 e 15/01/2027 | Editar mantendo e trocando a data | Antiga mantida é salva; 11/03/2020 e futura mantida são recusadas sem gravação; futura trocada para hoje é salva | Risco de alterar registro clínico indevidamente ou de impedir sua correção |
| T2 | CA-01, 05, 06, 07, 08 · **Alta** | Relógio fixo; hoje 08/12/2026, 29/02/2028, 09/12 01:00Z e 04/01/2027 | Cadastrar e editar no limite, em hoje e um dia fora | Com hoje 08/12/2026, aceita 08/12/2021 e hoje e recusa 07/12/2021 e amanhã; nas demais datas, o mesmo padrão de limite | É a regra que decide o que é gravado e o motivo do prazo |
| T3 | CA-20 · **Média** | Integração HTTP, cadastro e edição | Enviar data omitida, `null`, vazia, incompleta, 30/02, número, objeto e lista | 400 com a mensagem do intervalo e banco inalterado | O conversor pode deixar de ser aplicado numa mudança de DTO |
| T4 | CA-02, 03, 04, 06, 07, 10, 13, 17 · **Média** | Unidade de `obterErroData`, com e sem data original, e de `obterAjudaData`; relógio fixo | Mesmas datas de T2, incluindo ano com mais de quatro dígitos | Mensagem certa para cada caso, ou nenhuma; ajuda com o limite | A regra é repetida na web e pode divergir da API |
| T5 | CA-02, 03, 04, 14, 16, 19 · **Média** | Componente com serviço falso | Na edição, digitar datas inválidas, salvar e corrigir; abrir o detalhe de 01/12/2026 no fuso de Brasília | Mensagem aparece e some, sem envio quando inválida; detalhe mostra 01/12/2026 | Protege a ligação entre a função e as telas |

**Fora da proposta:** CA-12 (exibição de data futura já gravada) e CA-18 (descrição longa, comportamento que a demanda não muda). O recorte não é uma suíte completa. Não há dúvida de regra em aberto nesses cenários.

## Decisões pendentes

Lista registrada na 9.1. A situação atual está em [Decisões do dono](09-review-e-testes.md#Decisões%20do%20dono) e em [Pendências e situação](09-review-e-testes.md#Pendências%20e%20situação).

| Nº | Pendência | Recomendação |
|---|---|---|
| L1 | CA-06 a 08 parciais | Aceitar: a simulação da API cobre os casos literais, inclusive na edição |
| L2 | A1, esquema sem `type: string` | Aceitar e registrar no backlog |
| L3 | A2, clique possivelmente perdido | Conferir à mão; não segura a entrega |
| L4 | A3, divergência de relógio | Tratar junto com BK-04 |
| L5 | A 08 ainda lista a rodada 02 como não commitada (entrou em `6ecee90`); documentos do E7 dizem "ainda não validado" | Ajustar na etapa 10 |

## Decisões do dono

Registradas em 10/12/2026, depois da 9.1.

| Pendência | Decisão |
|---|---|
| L1: CA-06 a 08 parciais | Aceitos por enquanto |
| L2: A1, esquema sem `type: string` | Aceito; anotado como [BK-32](../../backlog.md#BK-32) |
| L3: A2, clique possivelmente perdido | Outra demanda, só de interface: [BK-34](../../backlog.md#BK-34), relacionado ao [BK-04](../../backlog.md#BK-04) |
| L4: A3, divergência de relógio | Mesma demanda de interface: [BK-33](../../backlog.md#BK-33), relacionado ao [BK-04](../../backlog.md#BK-04) |
| L5: documentos desatualizados | Ajustados em 10/12/2026, antes da etapa 10 |
| HTTP do E8 em `Production` | Aceito sem repetir; motivo na [08](08-validacao.md#Decisões%20do%20dono) |
| Marcas no checklist do [index.md](../../index.md) | Mantidas |

## Pendências e situação

Consolida a [08](08-validacao.md#Pendências), este documento e o [backlog](../../backlog.md). O commit da etapa 08 já foi feito; os ajustes posteriores nela e nos demais documentos ainda não estão commitados.

| Item | Origem | Situação | Onde será tratado |
|---|---|---|---|
| CA-06 a 08 parciais, com N15 não executado | 08 L2; 09 L1 | Aceitos por enquanto; seguem parciais | Aceito |
| HTTP do E8 em `Production` | 08 L4 | Aceito sem repetir | Aceito |
| Marcas no checklist do `index.md` | Decisões do dono | Mantidas | Aceito |
| Esquema sem `type: string` (A1) | 08 L9; 09 L2; [BK-32](../../backlog.md#BK-32) | Aceito nesta demanda; aberto no backlog | Outra demanda |
| Recusa da API sem aviso na tela (A3) | 09 L4; [BK-33](../../backlog.md#BK-33) | Aberto; hipótese não reproduzida | Outra demanda, só de interface |
| Botões que se deslocam (A2) | 09 L3; [BK-34](../../backlog.md#BK-34) | Aberto; hipótese não reproduzida | Outra demanda, só de interface |
| Avisos de console anteriores | 08 L7; [BK-35](../../backlog.md#BK-35) | Aberto, prioridade baixa | Outra demanda |
| BK-03, BK-04 e BK-06, anteriores à demanda | 08 (fora do recorte); 09 | Abertos | Outra demanda |
| BK-02 e BK-10 | Backlog; decisão L2 do plano | Em validação | Etapa 10 |
| Registro incompleto da rodada 02 | 08 L5 | Recomendado aceitar; sem decisão registrada | A decidir pelo dono |
| Relatório E8 desatualizado | 08 L8 | Ler com os arquivos `E2c-*`; sem decisão registrada | A decidir pelo dono |
| Ano com mais de quatro dígitos sem evidência na tela | 09, Testes e cobertura | Aberto; T4 cobriria | A decidir pelo dono |
| Testes automatizados T1 a T5 | 9.2 | Propostos; nenhum criado nem executado | A decidir pelo dono |
| Rodada 02 sem commit | 08 L3 | Resolvida no commit `6ecee90` | Nada |
| Referências de linha e persona `aspnet-core` | 08 L10 | Atualizadas em 10/12/2026; sem commit | Commit pendente do OK do dono |
| Documentos do E7 e pendência obsoleta da 08 | 09 L5 | Ajustados: passaram a "em validação" | Commit pendente do OK do dono |
