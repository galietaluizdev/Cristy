# Rodada 02 · CT-001 · Telas depois da alteração · 10/12/2026

> Executada pela sessão principal com o Playwright MCP, navegador visível, a partir de 00h30 de Brasília. O QA da etapa 08 não navegou: conferiu os registros e abriu as capturas, e escreveu este relatório.

| Item | Valor |
|---|---|
| Código | HEAD 2a8aabc |
| Ambiente | API em Development e web em Vite, banco de teste Cristy_CT001 |
| Navegador | Chromium, pt-BR, America/Sao_Paulo, 1366x768 |
| Massa | Consultas 11 e 13 (15/01/2027) e 12 (10/03/2020), criadas pela API e ajustadas por UPDATE só no banco de teste |

## Escopo

O escopo é o comportamento das telas de cadastro, lista, detalhe e edição de consulta quanto à data. N14 e N16 são um complemento da mesma data, com os servidores reiniciados. Os cenários foram agrupados neste relatório a partir do que a rodada registrou. As mensagens citadas são: futura, "A data da consulta não pode ser futura."; limite, "A data da consulta não pode ser anterior a 10/12/2021."; vazia, "Informe a data da consulta.". Os dados são fictícios.

## Resultados

Dos 16 cenários, 15 foram executados e passaram; nenhum falhou ou ficou bloqueado e 1 não foi executado. As recusas na tela não enviaram requisição, e as nove gravações registradas responderam 200. A data da consulta de 01/12/2026, que no ponto de partida aparecia como 30/11 no detalhe, aparece igual nas três telas. "Passou" vale para o que está descrito em cada ficha.

Planejados 16 · executados 15 · passou 15 · falhou 0 · bloqueados 0 · não executados 1.

## Índice

| ID | Cenário | Critérios | Status |
|---|---|---|---|
| N01 | Texto de ajuda | CA-17 | passou |
| N02 | Cadastro: futura e anterior ao limite | CA-02, CA-03 | passou |
| N03 | Cadastro: vazia e incompleta | CA-04 | passou |
| N04 | Cadastro: corrigir a data | CA-19 | passou |
| N05 | Cadastro: gravações | CA-01, CA-18 | passou |
| N06 | Mesma data nas três telas | CA-16 | passou |
| N07 | Futura gravada continua visível | CA-12 | passou |
| N08 | Edição: datas inválidas | CA-02, CA-03, CA-04, CA-19 | passou |
| N09 | Edição: consulta antiga | CA-10, CA-11 | passou |
| N10 | Edição: consulta futura | CA-13, CA-14, CA-15 | passou |
| N11 | Edição: só a descrição de consulta de 2025 | regressão | passou |
| N12 | Datas simuladas no cadastro | CA-06, CA-07, CA-08 (parte) | passou |
| N13 | Edição com descrição vazia | regra existente | passou |
| N14 | Edição: mudar data e descrição | CA-09 | passou |
| N15 | Datas simuladas na edição: casos dos critérios | CA-06, CA-07, CA-08 | não executado |
| N16 | Equivalente do CA-08 na edição | CA-08 (parte) | passou |

## Fichas

### N01 · Texto de ajuda · passou

- **Critérios:** CA-17
- **Esperado:** Cadastro e edição informam o intervalo; o cadastro não mostra a frase sobre o dentista
- **Observado:** "Informe uma data entre 10/12/2021 e hoje." nas duas telas
- **Evidência:** [Cadastro ao abrir](01-cadastro-ajuda.png)

### N02 · Cadastro: futura e anterior ao limite · passou

- **Critérios:** CA-02, CA-03
- **Esperado:** Mensagem ao sair do campo e ao salvar; nada gravado
- **Observado:** 11/12/2026: futura; 09/12/2021: limite; 10/12/2021 sem mensagem. Também no Salvar e com o formulário completo; nenhum envio. Primeiro clique com foco na data mostrou a mensagem
- **Evidência:** [Data futura](02-cadastro-futura.png) · [Véspera do limite](04-cadastro-antes-do-limite.png)

### N03 · Cadastro: vazia e incompleta · passou

- **Critérios:** CA-04
- **Esperado:** "Informe a data da consulta." ao sair e ao salvar; nada gravado
- **Observado:** Vazia e só com o dia: mensagem nos dois momentos, sem envio. Na incompleta há também validação nativa (texto lido pela API do navegador; balão não capturado)
- **Evidência:** [Data vazia](05-cadastro-vazia.png) · [Só o dia digitado](06-cadastro-incompleta.png) · [Formulário completo, data vazia](07-cadastro-completo-recusado.png)

### N04 · Cadastro: corrigir a data · passou

- **Critérios:** CA-19
- **Esperado:** A mensagem some ao sair do campo
- **Observado:** 10/12/2026: mensagem some
- **Evidência:** [Sem mensagem; a borda ainda vermelha é compatível com a transição de 1 s do CSS](03-cadastro-corrigida.png)

### N05 · Cadastro: gravações · passou

- **Critérios:** CA-01, CA-18
- **Esperado:** Grava hoje e o limite; descrição longa como antes
- **Observado:** 10/12/2026 (id 14), 10/12/2021 (id 15) e descrição com mais de 1000 caracteres (id 16, 1022): POST 200
- **Evidência:** [Requisições de gravação](rede.txt)

### N06 · Mesma data nas três telas · passou

- **Critérios:** CA-16
- **Esperado:** 01/12/2026 na lista, no detalhe e na edição
- **Observado:** 01/12/2026 nas três
- **Evidência:** [Lista](08-lista.png) · [Detalhe](09-detalhe-01-12.png) · [Edição](11-edicao-01-12.png)

### N07 · Futura gravada continua visível · passou

- **Critérios:** CA-12
- **Esperado:** Lista e detalhe mostram 15/01/2027
- **Observado:** 15/01/2027 nos dois (consulta 11). A linha da lista não aparece em captura
- **Evidência:** [Detalhe](10-detalhe-futura.png)

### N08 · Edição: datas inválidas · passou

- **Critérios:** CA-02, CA-03, CA-04, CA-19
- **Esperado:** Mensagem ao sair e ao salvar; sem PUT; some ao corrigir
- **Observado:** Consulta 4: futura, limite e vazia, sem PUT; apagar só um segmento da data carregada deu vazia e o valor não voltou; 09/12/2026 limpou a mensagem
- **Evidência:** [Consulta 4 com 11/12/2026](17-edicao-futura-recusada.png) · [Dia apagado](12-edicao-apaga-dia.png)

### N09 · Edição: consulta antiga · passou

- **Critérios:** CA-10, CA-11
- **Esperado:** Data mantida salva sem mensagem; outra data antiga é recusada
- **Observado:** Consulta 12 (10/03/2020): sem mensagem ao abrir; 01/01/2019 recusada, sem PUT; ao voltar à original a mensagem some; só a descrição: PUT 200 com a data mantida
- **Evidência:** [Data original, após a primeira gravação](13-edicao-antiga.png) · [Outra data antiga](14-edicao-antiga-trocada.png)

### N10 · Edição: consulta futura · passou

- **Critérios:** CA-13, CA-14, CA-15
- **Esperado:** Mensagem ao abrir; só a descrição é recusada; trocando para hoje, salva
- **Observado:** Consulta 11: mensagem ao abrir e ao salvar, sem PUT, banco inalterado. Consulta 13: trocada para 10/12/2026, PUT 200. Recarregar trouxe dados e mensagem; voltar levou a /consultas
- **Evidência:** [Consulta 11 ao abrir](15-edicao-futura-ao-abrir.png)

### N11 · Edição: só a descrição de consulta de 2025 · passou

- **Critérios:** regressão
- **Esperado:** Salva sem mensagem
- **Observado:** Consulta 6 (12/03/2025): PUT 200. A data não foi alterada; o CA-09 está em N14
- **Evidência:** [Requisições de gravação](rede.txt)

### N12 · Datas simuladas no cadastro · passou

- **Critérios:** CA-06, CA-07, CA-08 (parte)
- **Esperado:** Ajuda e mensagens seguem o "hoje" simulado
- **Observado:** 29/02/2028: limite 28/02/2023; 22h30 e 23h30 de Brasília: 10/12 aceita e 11/12 futura; 04/01/2027: limite 04/01/2022. Sem envio
- **Evidência:** [29/02/2028](18-simulado-bissexto.png) · [Virada do dia](18-simulado-virada-do-dia.png) · [04/01/2027](18-simulado-janeiro-2027.png)

### N13 · Edição com descrição vazia · passou

- **Critérios:** regra existente
- **Esperado:** Salvar desabilitado
- **Observado:** Salvar desabilitado
- **Evidência:** [Registro da sessão principal](observado.txt)

### N14 · Edição: mudar data e descrição · passou

- **Critérios:** CA-09
- **Esperado:** Ambas são salvas pela tela
- **Observado:** Consulta 17: 10/03/2025 sem mensagem ao abrir; data para 12/03/2025 e descrição alterada: PUT 200. O registro diz que a lista passou a mostrar 12/03/2025, mas a captura 20 não alcança essa linha
- **Evidência:** [Consulta 17 antes de salvar](19-ca09-antes-de-salvar.png) · [Lista depois (sem a linha da consulta 17)](20-lista-apos-ca09.png)

### N15 · Datas simuladas na edição: casos dos critérios · não executado

- **Critérios:** CA-06, CA-07, CA-08
- **Esperado:** Cenários com as datas dos critérios na edição, até a gravação
- **Observado:** Não executado
- **Evidência:** nenhuma

### N16 · Equivalente do CA-08 na edição · passou

- **Critérios:** CA-08 (parte)
- **Esperado:** Com o navegador em 04/01/2027, só a descrição de consulta do ano anterior é salva
- **Observado:** Consulta 18, de 01/12/2026 (não 28/12/2026, que a API real recusaria como futura): sem mensagem, PUT 200. A API estava com o relógio real
- **Evidência:** [Consulta 18 com data simulada](21-ca08-edicao-data-simulada.png)

## Falhas e bloqueios

Nenhum.

## Observações

- Console: o console.log salvo traz 5 avisos de key e 2 de onClick; segundo a sessão principal, os 9 e 2 de observado.txt são a contagem do listener, acumulada em todas as telas.
- Origem dos avisos, conferida por Git: key={paciente.Id} e key={dentista.Id} (ConsultaNovo.jsx, linhas 156 e 180) e onClick={""} (ConsultaDetalhada.jsx, linha 46) são anteriores à demanda e não foram alterados por ela.
- 16-lista-final.png é idêntica a 08-lista.png e não mostra os registros novos; não serve de prova das gravações.
- 17-edicao-futura-recusada.png mostra a consulta 4 com data futura digitada, não a consulta 11 do CA-14.

## Limitações

A rodada usou um só navegador e um só tamanho de janela. O balão nativo do navegador não aparece em captura: o texto foi lido pela API do navegador. As datas de 2027 e 2028 foram simuladas apenas na tela de cadastro, sem envio; na edição houve só o equivalente do CA-08 (N16), e a API por HTTP não teve o relógio simulado. O banco ao final foi transcrito em observado.txt, sem a consulta SQL, e o roteiro do Playwright não foi salvo. Parte do roteiro de edição foi repetida porque a primeira execução parou após a primeira gravação.

Próximos passos: decidir se a simulação basta para CA-06 a 08.

Registros: [observado.txt](observado.txt) · [rede.txt](rede.txt) · [console.log](console.log)
