# CP-001 — Compra com saldo: prompts por etapa

## Índice

| Etapa | Prompt | Persona | Saída |
|---|---|---|---|
| 1 | Entendimento da demanda | PO | `01-entendimento.md` |
| 2 | História rica | PO | `02-historia-rica.md` |
| 3 | Critérios de aceite | PO | `03-criterios-de-aceite.md` |
| 4 | **Exploração do repositório (prompt não fornecido)** | — | `04-exploracao-repositorio.md` |
| 5 | Análise de impacto | Tech Lead | `05-analise-de-impacto.md` |
| 6 | Plano de implementação | Tech Lead | `06-plan.md` |
| 7 | Revisão da etapa executada | Tech Lead | `07-execucao.md` |
| 8 | Validação por evidências | QA | `08-validacao.md` |
| 9.1 | Review de código e testes | QA | `09-review-e-testes.md` |
| 9.2 | Lacunas de testes | QA | Resposta no chat |
| 9.3 | Validação de navegação | QA | Relatórios, evidências e atualização do 09 |
| 10.1 | Entrega profissional | Tech Lead | `10-entrega.md` |
| 10.2 | Retomada do refinamento | PO | Resposta no chat |
| 10.3 | Aprendizados para o AGENTS.md | Tech Lead | Proposta de diff no chat |

---

## Etapa 1 — Entendimento da demanda

```text
Objetivo
Entender a demanda antes de implementar.

Contexto
Leia personas/po.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

CardPlay já possui cartão, saldo, recarga, movimentações e catálogo. Compra ainda não existe.

Use como fonte inicial o documento da história de usuário recebida que já está na pasta docs/demandas/CP-001-compra-com-saldo/. Localize e leia esse documento antes de analisar a demanda, para enriquecer e validar o entendimento a partir da história recebida. O nome do arquivo não está definido neste prompt: se o documento não estiver na pasta ou houver mais de um candidato, pergunte qual usar antes de continuar. Preserve o documento original. Aplique análise de produto e requisitos: identifique usuário, valor, escopo, regras e exceções sem decidir pelo responsável pelo negócio.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Leia a história recebida e identifique o problema, o resultado desejado e os fatos já confirmados. Investigue ambiguidades, informações ausentes, limites e exceções; priorize perguntas que bloqueiam entendimento, escopo ou aceite. Indique quem precisa decidir quando isso estiver documentado.

Restrições
Não implemente. Não proponha solução técnica. Não invente regras. Edite somente docs/demandas/CP-001-compra-com-saldo/01-entendimento.md, preservando conteúdo válido e o documento recebido. Não altere produto ou artefatos anteriores. Não confunda uma pergunta com uma decisão aprovada.

 Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Leia a história original completa, suas decisões já fornecidas e, se existir, o 01-entendimento.md para preservar conteúdo. Não abra código, arquitetura ou outros artefatos sem uma dúvida de negócio que justifique a consulta.
Entrega para este exemplo: No artefato 01, escreva ao menos 3 parágrafos desenvolvidos: problema e valor, regras e fluxo, lacunas e decisões. Use listas curtas de fatos/fontes e perguntas prioritárias; alvo: 350–500 palavras. Preserve todas as regras e critérios explícitos da história sem repetir seu texto integral. Não cole o arquivo inteiro também na resposta.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 

Saída esperada
Fatos conhecidos, dúvidas abertas e decisões necessárias. Grave o resultado em docs/demandas/CP-001-compra-com-saldo/01-entendimento.md.

Critérios de qualidade
Separe explicitamente fato, hipótese, pergunta e decisão necessária. Vincule fatos às fontes e explique por que as dúvidas priorizadas importam. Se a história estiver ausente ou ambígua, pare e solicite a fonte correta.
```

---

## Etapa 2 — História rica

```text
Objetivo
Transformar o entendimento atual da compra com saldo em uma história rica, clara e revisável antes de derivar os critérios de aceite.

Contexto
Leia personas/po.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Leia docs/demandas/CP-001-compra-com-saldo/01-entendimento.md e a história original nele referenciada. Considere somente decisões de negócio documentadas. Aplique estruturação de requisitos: usuário, problema, valor, regras, limites e exceções. Se uma fonte necessária faltar ou conflitar, registre a lacuna.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Organize problema, objetivo, contexto, usuário, escopo e regras confirmadas. Descreva fluxo e exceções somente quando sustentados pelas fontes. Mantenha hipóteses, perguntas e decisões pendentes em seção separada, com a origem de cada ponto.

Restrições
Não invente comportamentos, não resolva dúvidas por conta própria e não proponha solução técnica. Não implemente. Crie ou atualize somente docs/demandas/CP-001-compra-com-saldo/02-historia-rica.md; preserve o entendimento e a história recebida.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Comece pelo 01-entendimento.md e consulte na história original apenas regras, decisões ou conflitos que precisem ser conferidos. Não explore o código nem releia a trilha inteira.
Entrega para este exemplo: No artefato 02, use ao menos 3 parágrafos desenvolvidos para problema/valor, fluxo/regras e limites/exceções. Complete com lista curta de referências e dúvidas, preservando todas as regras confirmadas e sua origem. Alvo: 350–500 palavras; evite recontar o artefato 01. Na resposta, informe o caminho e os pontos para revisão, sem duplicar o documento.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Salve 02-historia-rica.md na pasta da demanda com problema e objetivo, contexto confirmado, escopo, regras, limites ou exceções confirmados, referências e dúvidas abertas. Preserve informação válida existente e destaque conflitos para revisão.

Critérios de qualidade
Toda afirmação factual deve ter fonte e estado claro. Informação ausente vira pergunta; hipótese não vira regra. A história deve permitir revisão de negócio e derivação posterior de critérios sem decidir silenciosamente o que continua aberto.
```

---

## Etapa 3 — Critérios de aceite

```text
Objetivo
Derivar critérios de aceite observáveis para a compra com saldo, permitindo verificar se a necessidade confirmada foi atendida.

Contexto
Leia personas/po.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Leia docs/demandas/CP-001-compra-com-saldo/02-historia-rica.md e suas regras confirmadas. Consulte 01-entendimento.md apenas quando necessário para rastrear decisões. Aplique análise de cenários e testabilidade para converter regras em resultados verificáveis; não use dúvidas como requisitos.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Identifique comportamentos observáveis do fluxo principal, limites e erros relevantes sustentados pela história. Para cada critério, descreva condição inicial, ação ou condição e resultado esperado; use Dado/Quando/Então quando ajudar. Aponte a regra de origem e separe lacunas que exigem decisão.

Restrições
Não invente novas regras, valores-limite ou exceções. Não transforme possibilidade em requisito. Não implemente nem escreva testes automatizados. Crie ou atualize somente docs/demandas/CP-001-compra-com-saldo/03-criterios-de-aceite.md, sem alterar a história.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Use as regras e o fluxo da história rica; recorra ao entendimento só para rastrear uma decisão. Não leia implementação ou testes nesta derivação de aceite.
Entrega para este exemplo: No artefato 03, prefira uma tabela de critérios com ID, condição/ação, resultado observável e regra de origem. Mantenha todos os critérios confirmados, agrupando repetições sem perder limites ou erros. Inclua ao menos 3 parágrafos desenvolvidos no documento como um todo: lógica do aceite, cobertura e lacunas. Alvo: 350–550 palavras; não escreva três parágrafos para cada critério nem copie a história.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Salve 03-criterios-de-aceite.md na pasta da demanda com critérios identificados, cenário, resultado observável e origem na história rica. Inclua uma seção separada de dúvidas que impedem critérios completos.

Critérios de qualidade
Cada critério deve ser compreensível, observável, testável e rastreável a uma regra confirmada. Evite termos subjetivos como “funciona bem”. Cubra apenas cenários com base suficiente; deixe ausência de decisão explícita para revisão humana.
```

---

## Etapa 4 — Exploração do repositório

> **Pendente:** o prompt desta etapa não foi fornecido. As etapas 5 e 6 dependem de `04-exploracao-repositorio.md`.

---

## Etapa 5 — Análise de impacto

```text
Objetivo
Analisar o impacto da compra com saldo no CardPlay antes de planejar ou implementar, tornando explícitos os componentes afetados, os comportamentos a preservar e as decisões ainda pendentes.

Contexto
Leia personas/tech-lead.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use a história rica, os critérios de aceite e o mapa validado do repositório: docs/demandas/CP-001-compra-com-saldo/02-historia-rica.md, 03-criterios-de-aceite.md e 04-exploracao-repositorio.md, na mesma pasta. O arquivo 04 descreve a arquitetura atual. Cruze esses registros com o código existente; divergências ou entradas ausentes devem ser apontadas. Aplique análise de dependências e rastreabilidade entre requisitos e componentes.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Relacione cada regra ou critério da demanda ao caminho correspondente no sistema: interface, API e contratos, aplicação/domínio, persistência e testes, conforme existirem no repositório. Identifique responsabilidades, dependências, dados lidos ou alterados, entradas, saídas, erros e possíveis regressões. Mostre o que pode mudar e o que precisa ser preservado. Diferencie impacto confirmado, hipótese de impacto e decisão que exige esclarecimento.

Restrições
Não implemente, não crie o Plan e não escolha silenciosamente uma solução para dúvidas de negócio ou de arquitetura. Não invente regras, componentes ou evidências. Não altere código, testes, configurações ou outros documentos; a única escrita permitida é criar ou atualizar docs/demandas/CP-001-compra-com-saldo/05-analise-de-impacto.md com esta análise.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Parta das regras/critério dos artefatos 02–03 e do mapa 04; não releia 01 ou o repositório inteiro. Abra apenas os símbolos e contratos diretamente afetados pela compra e as dependências necessárias para conferir um risco.
Entrega para este exemplo: No artefato 05, agrupe impactos por componente em uma matriz compacta: regra/critério, evidência, consequência e confirmação. Acrescente ao menos 3 parágrafos desenvolvidos sobre caminho da mudança, consistência/dependências e riscos/decisões. Alvo: 400–600 palavras. Cubra as regras confirmadas; agrupe impactos semelhantes sem esconder riscos críticos ou lacunas.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Arquivo docs/demandas/CP-001-compra-com-saldo/05-analise-de-impacto.md com componentes afetados, dependências, dados, contratos, testes, riscos e dúvidas. Para cada impacto, registre a regra ou critério relacionado, a evidência no repositório, a consequência prevista e o grau de confirmação. Termine com as decisões pendentes para a revisão humana.

Critérios de qualidade
Cada impacto é rastreável a uma regra, critério ou evidência real, com caminho de arquivo e símbolo ou trecho relevante. A análise acompanha as relações entre componentes e respeita a arquitetura atual. Fatos, hipóteses e lacunas ficam separados; nenhuma possibilidade vira requisito ou decisão aprovada.
```

---

## Etapa 6 — Plano de implementação

```text
Objetivo
Preparar um plano de implementação da compra com saldo no CardPlay, em etapas pequenas e revisáveis, para avaliação antes da autorização de código.

Contexto
Leia personas/tech-lead.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use os registros em docs/demandas/CP-001-compra-com-saldo/: 02-historia-rica.md, 03-criterios-de-aceite.md, 04-exploracao-repositorio.md e 05-analise-de-impacto.md. O arquivo 04 representa a arquitetura atual, não uma arquitetura a criar. Considere apenas regras e decisões confirmadas; exponha lacunas que impeçam o planejamento. Aplique decomposição técnica, ordenação por dependências e validação incremental.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Organize etapas pequenas e ordenadas por dependência. Para cada etapa, descreva objetivo, critério de aceite atendido, alteração prevista, arquivos ou componentes envolvidos e motivo da ordem. Defina a validação e a evidência esperada, além do ponto de parada para inspeção antes do avanço. Verifique se o conjunto cobre a demanda e se alguma etapa reúne mudanças grandes demais.

Restrições
Não escreva nem altere código de produto ou de testes. Não execute o plano, comandos de implementação ou validações propostas. Não amplie o escopo, não invente componentes como se já existissem e não resolva dúvidas relevantes sem confirmação. A única escrita permitida é criar ou atualizar docs/demandas/CP-001-compra-com-saldo/06-plan.md. Entregar o plano não significa aprová-lo nem autorizar sua execução.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Use a síntese do impacto 05, os critérios 03 e os trechos de 04 necessários à ordem das etapas. Recorra à história 02 apenas para uma regra não resolvida. Não reexplore componentes já documentados sem divergência concreta.
Entrega para este exemplo: No artefato 06, prefira 4–6 etapas pequenas em tabela com objetivo/critério, componentes, dependência, validação/evidência e parada. Acrescente ao menos 3 parágrafos desenvolvidos sobre escopo, ordem e riscos/bloqueios. Alvo: 450–650 palavras. Agrupe por responsabilidade, sem perder critérios; se o recorte exigir mais etapas, explicite isso em vez de tornar uma etapa grande ou alegar cobertura inexistente.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Arquivo docs/demandas/CP-001-compra-com-saldo/06-plan.md com escopo e limites, etapas ordenadas, componentes afetados, dependências, validação e evidência esperadas por etapa, pontos de revisão, riscos e dúvidas. Quando um componente novo for necessário à proposta, diferencie-o explicitamente dos existentes e justifique sua relação com a demanda, sem implementá-lo.

Critérios de qualidade
Cada etapa tem objetivo claro, escopo limitado, componentes rastreáveis e validação observável. A ordem respeita as dependências e a arquitetura existente. Os critérios de aceite estão contemplados, riscos e bloqueios estão visíveis e a revisão humana consegue decidir se o plano está pronto para ser autorizado.
```

---

## Etapa 7 — Revisão da etapa executada

> Repetir para cada etapa do Plan que for implementada.

```text
Objetivo
Verificar se a etapa executada pela IA está correta antes de autorizar o avanço.

Contexto
Leia personas/tech-lead.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Uma etapa identificada do Plan aprovado da compra com saldo no CardPlay acabou de ser implementada. Leia docs/demandas/CP-001-compra-com-saldo/06-plan.md, os critérios de 03-criterios-de-aceite.md, o diff da etapa e evidências disponíveis. Use revisão técnica para relacionar intenção, alteração e comportamento. Se não estiver claro qual etapa ou diff revisar, pergunte antes.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Analise o resultado dessa etapa. Identifique os arquivos alterados, explique cada mudança e compare o que foi feito com o previsto no Plan.

Restrições
Não altere código, configurações ou dados. Não avance para a próxima etapa e não refatore fora do escopo. Edite somente docs/demandas/CP-001-compra-com-saldo/07-execucao.md, preservando o histórico. Não trate explicação da IA como evidência. Neste pedido, analise as evidências existentes; não execute build ou testes nem declare pendências como concluídas.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Leia apenas a etapa identificada do Plan, seus critérios, o diff correspondente e os registros de validação dessa etapa. Abra contexto adicional de código somente quando necessário para entender uma alteração ou possível regressão.
Entrega para este exemplo: Acrescente ao artefato 07 uma entrada curta para a etapa, preservando o histórico: ao menos 3 parágrafos desenvolvidos sobre intenção versus mudança, evidência e recomendação. Use uma tabela compacta de arquivos/propósito e pendências. Alvo: 300–450 palavras novas; referencie entradas anteriores, sem reescrevê-las nem analisar a próxima etapa.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Registre em docs/demandas/CP-001-compra-com-saldo/07-execucao.md: etapa revisada; arquivos e propósito de cada alteração; aderência ao Plan e aos critérios; evidências disponíveis; desvios, riscos e dúvidas; validações pendentes; recomendação de avançar, corrigir ou investigar para decisão humana. Se o acompanhamento já usa um arquivo Markdown por etapa, mantenha essa organização e indique a referência em 07-execucao.md, sem duplicar o conteúdo.

Critérios de qualidade
Sustente a análise no diff, nos critérios e no Plan. Para build ou testes, cite comando e resultado apenas se houver registro verificável da execução. Separe confirmado, falha e não verificado. Sem evidência suficiente, não recomende avanço como se a etapa estivesse validada.
```

---

## Etapa 8 — Validação por evidências

```text
Objetivo
Determinar o que já foi implementado na compra com saldo e quais evidências disponíveis sustentam cada afirmação, sem confundir avanço declarado com comportamento validado.

Contexto
Leia personas/qa.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Considere o estado atual da mudança no CardPlay, o diff e os registros disponíveis em docs/demandas/CP-001-compra-com-saldo/, especialmente 03-criterios-de-aceite.md, 06-plan.md e 07-execucao.md. Consulte resultados já registrados de build, testes, execução e logs. Não presuma que uma validação ocorreu apenas porque foi planejada ou mencionada. Aplique análise de evidências e cobertura dos critérios de aceite.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Liste as afirmações sobre a implementação e confira cada uma nas evidências acessíveis. Relacione a mudança no diff ao critério correspondente e ao resultado observado, quando existir. Diferencie código presente, compilação verificada, cenário testado e comportamento observado. Explicite o alcance de cada evidência, as contradições encontradas e os cenários que continuam sem validação.

Restrições
Não altere o produto, os testes ou as configurações. Neste levantamento, não gere testes nem execute novas validações; indique quais seriam necessárias quando faltarem evidências. Não trate ausência de erro, relato da IA ou comando apenas sugerido como prova de sucesso. A única escrita permitida é criar ou atualizar docs/demandas/CP-001-compra-com-saldo/08-validacao.md, preservando registros válidos já existentes.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Comece pelo resumo de 07 e pelos critérios afetados. Consulte somente os trechos do Plan, diff e logs/resultados que sustentam ou contradizem cada afirmação. Não copie logs nem refaça leitura integral da demanda.
Entrega para este exemplo: No artefato 08, agrupe afirmações equivalentes em uma matriz critério → estado → evidência → limite/pendência. Acrescente ao menos 3 parágrafos desenvolvidos sobre o que existe, o que foi comprovado e o que falta validar. Alvo: 350–500 palavras. Todos os critérios devem ter estado visível, inclusive não verificado; concisão não autoriza presumir sucesso.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Arquivo docs/demandas/CP-001-compra-com-saldo/08-validacao.md com, para cada afirmação: critério relacionado, estado identificado, evidências localizáveis, resultado observado, limite do que foi comprovado e pendências. Registre comandos e resultados somente quando houver evidência de sua execução; identifique como não executado ou não confirmado o que não puder verificar.

Critérios de qualidade
As conclusões podem ser conferidas no diff, nos resultados e nos critérios citados. Build comprova compilação, não regra de negócio; teste sustenta o cenário que cobre; execução precisa ser comparada ao comportamento esperado. Pendências permanecem explícitas e nenhuma conclusão ultrapassa a evidência disponível.
```

---

## Etapa 9 — Review e testes

### 9.1 — Review de código e testes

```text
Objetivo
Revisar a implementação da compra com saldo antes da entrega, identificando problemas relevantes e distinguindo achados confirmados de hipóteses e melhorias opcionais.

Contexto
Leia personas/qa.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use o diff da funcionalidade, os critérios de aceite, a arquitetura atual registrada em 04-exploracao-repositorio.md e as evidências de validação disponíveis. Os artefatos da demanda ficam em docs/demandas/CP-001-compra-com-saldo/. Confira o estado dos testes existentes nas evidências fornecidas, sem presumir que continuam passando. Aplique revisão de código orientada a risco e análise de cobertura de testes.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Revise comportamento, bugs, regressões relevantes, arquitetura, segurança e legibilidade das alterações. Para cada achado, indique localização, evidência no código, condição em que o problema ocorreria, comportamento afetado e impacto. Classifique como problema confirmado, hipótese a investigar, melhoria opcional ou falso positivo, conforme a evidência permitir. Relacione testes existentes e lacunas, sem implementar soluções.

Restrições
Não altere código, testes, configurações ou outros arquivos do produto. Não aplique correções, gere testes ou execute mudanças automaticamente. A única escrita permitida é criar ou atualizar docs/demandas/CP-001-compra-com-saldo/09-review-e-testes.md. Correções sugeridas não podem ser descritas como realizadas; resultados anteriores só podem ser registrados com evidência. Não transforme sugestões de review em regras aprovadas nem amplie o escopo.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Priorize o diff da compra, seus critérios e as evidências de 08. Use o mapa 04 para localizar somente dependências necessárias à revisão. Evite ler áreas sem relação com a mudança ou repetir a validação documentada.
Entrega para este exemplo: No artefato 09, detalhe os achados de maior impacto em tabela com classificação, evidência, efeito e confirmação; resuma melhorias opcionais. Inclua ao menos 3 parágrafos desenvolvidos sobre escopo revisado, riscos e limites da cobertura. Alvo: 400–600 palavras. Não esconda achados críticos por tamanho; se não houver achados, explique alcance e limitações sem fabricar problemas.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Arquivo docs/demandas/CP-001-compra-com-saldo/09-review-e-testes.md com achados, classificação, prioridade justificada, localização, evidência, impacto e forma de confirmação quando necessária. Separe testes e correções já realizados e comprovados daqueles apenas propostos. Inclua decisões pendentes, melhorias fora do escopo e limitações da revisão; se não houver achados confirmados, registre isso sem garantir ausência de problemas.

Critérios de qualidade
Cada achado descreve um risco ou comportamento concreto, sustentado pelo código ou por resultado verificável. A prioridade decorre do impacto, não de preferências de estilo. A revisão respeita critérios e arquitetura existentes, preserva a distinção entre hipótese e confirmação e permite decisão humana antes de qualquer correção.
```

### 9.2 — Lacunas de testes

```text
Objetivo
Identificar quais comportamentos relevantes da compra com saldo ainda não estão protegidos por testes, para escolher cenários úteis antes de autorizar sua implementação.

Contexto
Leia personas/qa.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use a mudança atual, os critérios de aceite e os testes existentes. Considere os achados disponíveis em docs/demandas/CP-001-compra-com-saldo/09-review-e-testes.md e as evidências de 08-validacao.md, sem confundir um teste escrito com um teste executado ou com cobertura de todos os comportamentos. Aplique revisão de código orientada a risco e análise de cobertura de testes.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Compare os comportamentos exigidos com os cenários e as verificações dos testes existentes. Procure lacunas no caso feliz, nos limites e nos erros relevantes previstos pelas regras confirmadas. Proponha os cenários faltantes por importância, explicando o risco coberto, as condições de entrada ou preparação, a ação e o resultado observável que cada teste deverá demonstrar.

Restrições
Não gere código de teste, não execute testes e não altere arquivos nesta etapa. Não invente regras de negócio, cenários obrigatórios ou resultados de execução. Se o comportamento esperado estiver indefinido, registre a dúvida antes de propor uma expectativa. A seleção dos cenários deve passar por revisão humana antes da implementação.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Use critérios e riscos já registrados no review. Localize por busca apenas testes dos comportamentos envolvidos; leia cada teste necessário uma vez e aproveite as evidências existentes. Não catalogue todas as suítes.
Entrega para este exemplo: Proponha inicialmente 3–5 cenários representativos, priorizados por risco, com critério, condição, resultado e motivo da lacuna em tabela. Inclua ao menos 3 parágrafos desenvolvidos sobre cobertura atual, escolha dos cenários e limites. Alvo: 350–500 palavras. Liste por referência os critérios ainda não cobertos; esse recorte não é uma suíte completa e não reduz a necessidade de testes reais.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Lista priorizada na resposta, com comportamento ou critério, proteção existente e sua evidência, lacuna, cenário proposto, resultado esperado e motivo da prioridade. Separe dúvidas de regra, testes ausentes e evidências de execução ausentes.

Critérios de qualidade
Cada cenário verifica um comportamento relevante e observável, ligado aos critérios ou a um risco demonstrado no review. A proposta evita duplicação sem propósito, distingue ausência de cobertura de ausência de evidência de execução e deixa clara a intenção de cada teste antes de qualquer código.
```

### 9.3 — Validação de navegação

```text
Objetivo
Validar a navegação e os comportamentos relevantes da compra com saldo no CardPlay, acompanhando a execução no navegador visível do meu computador e recebendo um relatório claro, visual e sustentado por evidências reais, sem instalar ferramentas adicionais.

Contexto
Leia personas/qa.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use o repositório atual, suas instruções, o diff da demanda e os critérios de aceite confirmados. Consulte os artefatos disponíveis em docs/demandas/CP-001-compra-com-saldo/, especialmente 04-exploracao-repositorio.md, 08-validacao.md e 09-review-e-testes.md. Reaproveite os cenários já aprovados; se não existirem, proponha-os. O CardPlay usa React Native/Expo e documenta execução web. Confirme na branch local que a compra foi implementada e que o Expo web e a API já estão preparados; o repositório-base ainda não tem compra. Não confunda suporte documentado com execução comprovada no meu PC. A ferramenta deve oferecer nesta sessão um navegador integrado local, visível e controlável. Use somente ambiente de desenvolvimento com dados fictícios. Aplique análise de risco e rastreabilidade entre critério, cenário, execução e evidência. Para a demonstração, prefira o Cursor desktop com Browser integrado já disponível em uma sessão local; verifique a disponibilidade nesta conta e instalação, sem presumir que o recurso esteja habilitado para todos.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
1. Faça uma verificação inicial sem instalar ou alterar configurações: identifique a ferramenta e os recursos de navegador disponíveis, se a sessão executa no meu computador, a interface web existente, a URL e os pré-requisitos já prontos. Confira comandos do projeto antes de propor iniciar um servidor. Não presuma que uma prévia estática ou uma tela de API representa o aplicativo completo.
2. Apresente um plano de cenários priorizados. Para cada cenário, informe ID, critério ou risco e fonte, pré-condições, dados fictícios, passos, resultado esperado observável e possíveis alterações nos dados. Cubra caso feliz, limites e erros relevantes confirmados. Considere navegação entre telas, voltar/avançar ou recarregar quando aplicáveis e regressões nos fluxos envolvidos. Não invente regras para saldo insuficiente, repetição de compra, cancelamento ou persistência: confirme-as nas fontes e exponha dúvidas. Pare e aguarde minha aprovação dos cenários, ambiente e efeitos nos dados antes de executar.
3. Após a aprovação, execute somente os cenários autorizados, um de cada vez, mantendo o navegador local visível. Identifique o cenário antes de iniciá-lo e relate o resultado observado. Reutilize o servidor em execução; só inicie o comando existente se aprovado e se não exigir downloads, instalações, migrações ou alterações de configuração. Faça a jornada pela interface; não substitua cliques por chamadas diretas à API para afirmar que a navegação passou.
4. Capture evidências disponíveis em cada ponto relevante: screenshots reais, URL, passos, valores observados e erros de console/rede quando acessíveis. Registre início, fim, ambiente, versão/commit quando disponível e tamanho da janela. Salve imagens e logs somente se a ferramenta permitir. Se algum recurso ou evidência não estiver disponível, informe a limitação; não simule sua produção.
5. Classifique cada cenário como passou, falhou, bloqueado ou não executado. Pare diante de risco ou efeito fora do aprovado. Documente falhas com reprodução, esperado versus observado, impacto e evidência; não corrija o produto automaticamente. Ao final, gere e abra o relatório no navegador visível.

Restrições
Não instale, atualize ou baixe pacotes, browsers, extensões, plugins, MCP, runtimes ou ferramentas. Não execute npx ou equivalentes que possam baixar dependências. Não use navegador remoto, execução headless, emulador ou automação invisível como substituto. Se o navegador local controlável ou a interface web pronta não existir, pare e explique o bloqueio; entregue os cenários e marque a execução como não realizada. Não altere código, testes automatizados, regras, configurações ou dados reais. Alterações em dados fictícios somente dentro dos cenários e efeitos aprovados. Exclusões, reset de base, migrações, pagamentos, envios externos ou qualquer efeito destrutivo exigem decisão humana explícita antes da ação; nunca use contas ou dinheiro reais nesta demonstração. Não contorne login, CAPTCHA ou permissões. Escreva apenas os relatórios e evidências previstos; preserve o conteúdo anterior do review. Não publique ou envie arquivos. Não exponha senhas, tokens, cookies ou dados pessoais nos artefatos.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Faça a verificação de viabilidade exigida e consulte apenas critérios, cenários/evidências já existentes e instruções para executar o ambiente pronto. Proponha inicialmente 3 cenários: fluxo principal, um limite/erro confirmado e uma navegação/regressão relevante. Não invente regra para preencher o trio; registre os demais critérios como fora desta rodada.
Entrega para este exemplo: Mantenha a aprovação antes da execução e todos os limites de ambiente/dados. O relatório HTML e o Markdown devem conter os mesmos fatos, ao menos 3 parágrafos desenvolvidos no total sobre escopo, resultados e limitações, e fichas compactas dos cenários. Alvo: 450–650 palavras de conteúdo, sem contar marcação/código. Preserve filtros, índice, contagens, links e evidências reais; evite duplicar capturas e logs. Atualize 09 apenas com síntese e links. Não declare cobertura completa a partir dos três cenários.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Primeiro, diagnóstico de viabilidade e plano de cenários para aprovação. Depois da execução autorizada, crie uma pasta nova e identificável em docs/demandas/CP-001-compra-com-saldo/evidencias/navegacao/ com relatorio.html, relatorio.md e as evidências realmente capturadas. O HTML deve funcionar offline, sem bibliotecas, fontes ou serviços externos, ter boa legibilidade, contraste, layout responsivo, resumo de resultados, filtros por status, índice de cenários, esperado versus observado, evidências com legendas e links relativos, falhas, bloqueios e próximos passos. Markdown e HTML devem apresentar os mesmos fatos. Atualize 09-review-e-testes.md com um resumo desta rodada e links, sem apagar registros anteriores. Não crie imagens fictícias ou links quebrados. Vídeos e traces são opcionais e só entram se realmente capturados pelos recursos já disponíveis.

Critérios de qualidade
Todo cenário se liga a um critério confirmado ou risco justificado. Só marque “passou” quando o resultado esperado tiver sido observado nesta execução; planos, leitura de código e screenshots isoladas não bastam. Diferencie defeito do produto, problema do ambiente e falta de evidência. Informe separadamente total planejado, executado, passou, falhou, bloqueado e não executado, sem contar bloqueios como sucesso. Não afirme cobertura completa, segurança ou compatibilidade Android/iOS com base apenas nessa navegação web. Outra pessoa deve conseguir reproduzir os passos e encontrar a evidência. Confira a consistência dos números e os arquivos vinculados e, quando os recursos permitirem, abra o HTML para verificar sua apresentação. A decisão de aceitar a entrega continua humana.
```

---

## Etapa 10 — Entrega e aprendizados

### 10.1 — Entrega profissional

```text
Objetivo
Preparar a entrega profissional da compra com saldo, para que outra pessoa compreenda o problema, revise a mudança e confira as evidências e limitações.

Contexto
Leia personas/tech-lead.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use história, critérios, Plan, diff e testes efetivamente executados. Consulte os registros disponíveis em docs/demandas/CP-001-compra-com-saldo/, incluindo 02-historia-rica.md, 03-criterios-de-aceite.md, 06-plan.md, 07-execucao.md, 08-validacao.md e 09-review-e-testes.md. Compare os registros com a mudança real e sinalize divergências. Aplique síntese técnica de entrega com rastreabilidade e comunicação de riscos.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Consolide a entrega em seis blocos: Problema, Solução, Alterações, Validação, Riscos e Próximos passos. Explique o problema resolvido, a solução realmente adotada e as alterações principais com seus arquivos ou fluxos. Relacione validações aos critérios, informe resultados e pendências e registre limitações, decisões confirmadas e próximos passos já identificados.

Restrições
Não invente mudanças, decisões, testes ou validações. Não declare a demanda concluída quando houver critérios sem evidência suficiente. Não execute novas validações, altere o produto ou realize o backlog durante a preparação do documento. A única escrita permitida é criar ou atualizar docs/demandas/CP-001-compra-com-saldo/10-entrega.md; não publique nem envie a entrega a terceiros.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Comece pelas sínteses e pendências de 08–09 e pelo resumo das alterações em 07/diff. Consulte a história, os critérios e o Plan somente nos pontos necessários à entrega; não releia todos os artefatos nem transcreva testes e logs.
Entrega para este exemplo: Mantenha os seis blocos do artefato 10. Desenvolva ao menos 3 parágrafos entre Problema, Solução e Validação, com análise sustentada; use listas compactas para Alterações, Riscos e Próximos passos. Alvo: 350–550 palavras. Referencie a evidência em vez de copiá-la e mantenha todo critério pendente visível. A resposta final indica o arquivo, sem repetir a entrega.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Arquivo docs/demandas/CP-001-compra-com-saldo/10-entrega.md, conciso e revisável, com os seis blocos pedidos. Inclua referências localizáveis para alterações e evidências, resultados realmente observados, critérios ainda pendentes, riscos conhecidos e próximos passos separados do que foi entregue.

Critérios de qualidade
As afirmações sobre alterações e validação são sustentadas pelo diff, pelos resultados e pelos critérios. Outra pessoa consegue entender o que mudou, por quê e como foi verificado. Limites e pendências ficam visíveis, sem apresentar trabalho planejado como concluído ou evidência parcial como comprovação total.
```

### 10.2 — Retomada do refinamento

```text
Objetivo
Retomar o refinamento da demanda de compra com saldo no CardPlay, tornando claros o problema, as regras confirmadas, as dúvidas, os riscos e os critérios antes de planejar ou implementar.

Contexto
Leia personas/po.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

A demanda é permitir que o usuário utilize o saldo do cartão para adquirir produtos disponíveis na plataforma. Use o contexto fornecido e os registros já disponíveis em docs/demandas/CP-001-compra-com-saldo/, sem presumir que toda a trilha 01–10 já foi produzida. Quando houver análise técnica, use 04-exploracao-repositorio.md como registro da arquitetura atual e confira as evidências pertinentes. Aplique refinamento de requisitos e curadoria de conhecimento conforme o objetivo deste prompt.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Analise quem é atendido, qual problema precisa ser resolvido, o resultado esperado e o que deve ser preservado no fluxo existente de cartão, saldo e catálogo. Organize regras confirmadas, perguntas de esclarecimento, riscos, critérios de aceite propostos e possíveis impactos técnicos. Diferencie requisitos confirmados, propostas para revisão e hipóteses ainda sem evidência.

Restrições
Não implemente, não crie nem execute um Plan e não altere arquivos nesta retomada de análise. Não invente respostas para lacunas, não transforme hipótese em regra e não trate componentes prováveis como existentes. Preserve decisões já confirmadas e exponha qualquer conflito antes de sugerir sua revisão.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Parta do contexto fornecido e do último entendimento disponível. Consulte apenas as fontes de regras/decisões que precisem de conferência; use o mapa 04 só se uma dúvida técnica exigir. Não suponha nem leia toda a trilha 01–10.
Entrega para este exemplo: Na resposta, escreva ao menos 3 parágrafos desenvolvidos sobre problema/valor, regras/limites e riscos/decisões. Complete com poucos critérios propostos e perguntas bloqueadoras, rastreados às fontes. Alvo: 350–500 palavras; não produza história rica, impacto e plano completos nesta retomada.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Análise na resposta com problema e resultado esperado, regras confirmadas e suas fontes, dúvidas prioritárias, riscos, critérios de aceite propostos e possíveis impactos técnicos. Indique quais perguntas precisam de decisão humana para o refinamento continuar.

Critérios de qualidade
A análise mantém rastreabilidade às informações recebidas e distingue fato, hipótese e proposta. Critérios descrevem comportamentos observáveis; impactos técnicos respeitam o conhecimento disponível do sistema. O escopo permanece na compra com saldo e a ausência de informação gera uma pergunta, não uma decisão silenciosa.
```

### 10.3 — Aprendizados para o AGENTS.md

```text
Objetivo
Identificar aprendizados duráveis da entrega validada que ajudem em demandas futuras e preparar uma proposta de atualização do AGENTS.md para revisão.

Contexto
Leia personas/tech-lead.md e aplique esse perfil apenas à tarefa delimitada abaixo. Se o perfil estiver ausente, solicite sua configuração antes de continuar; não invente seu conteúdo. O perfil não amplia as permissões deste pedido.

Use a entrega validada e o AGENTS.md atual. Consulte docs/demandas/CP-001-compra-com-saldo/10-entrega.md e suas evidências referenciadas quando necessário para confirmar o aprendizado. Considere o conhecimento já documentado no projeto; detalhes temporários da compra com saldo não devem virar instruções permanentes. Aplique refinamento de requisitos e curadoria de conhecimento conforme o objetivo deste prompt.

Localize títulos, caminhos e símbolos antes de abrir arquivos extensos. Leia trechos com contexto e amplie para a função, arquivo ou dependência completa sempre que a conclusão exigir. Não presuma cobertura a partir de uma amostra; registre o que não verificou. Evite releituras e arquivos gerados, dependências instaladas ou logs integrais sem uma pergunta concreta.

Tarefa
Compare a entrega com o AGENTS.md e selecione apenas conhecimentos verificáveis, reutilizáveis e ainda não registrados que ajudem a trabalhar corretamente neste projeto. Proponha um diff focado nos aprendizados novos para o AGENTS.md. Para cada inclusão, explique a evidência de origem, por que será útil na próxima demanda e por que merece permanecer no documento.

Restrições
Não aplique o diff e não altere nenhum arquivo antes da revisão humana. Não repita conteúdo já documentado, não inclua status da demanda, pendências temporárias ou regras não confirmadas. Não generalize uma decisão específica sem evidência de que vale para o projeto. Se não houver aprendizado durável novo, não proponha alterações apenas para produzir um diff.

 
 
  Carregue somente a persona indicada neste prompt e as instruções aplicáveis do projeto. Leia a síntese de 10 e a seção pertinente do AGENTS.md. Abra somente a evidência que confirma um aprendizado candidato e o trecho onde ele poderia estar duplicado. Não releia a implementação inteira.
Entrega para este exemplo: Priorize até 3 inclusões duráveis e mostre um diff mínimo, com fonte e utilidade. Use justificativas compactas sobre aprendizado, destino e limites, sem reproduzir o AGENTS.md inteiro ou forçar um ensaio. Alvo: 150–300 palavras, além do diff. Se nada novo for comprovado, informe isso sem criar alterações ou preenchimento. Nunca inclua este bloco, metas de palavras ou limites da aula no AGENTS.md.
Identifique a saída como exemplo educacional e explicite o recorte. As faixas são metas: condense repetições antes de ampliar, sem omitir regras, evidências, falhas ou riscos relevantes. Não fabrique conteúdo para atingir tamanho. Se gravar arquivo, responda apenas com caminho, síntese e pendências, sem duplicá-lo no chat. 
 

Saída esperada
Na resposta, proposta de diff para AGENTS.md com os aprendizados novos e justificativa de cada inclusão, com fonte e utilidade futura. Se nenhuma inclusão for necessária, informe isso e explique brevemente. O resultado é uma proposta revisável, não uma atualização aplicada.

Critérios de qualidade
Cada inclusão é durável, concisa, verificável e útil fora desta demanda, sem duplicar orientações existentes. A proposta preserva a coerência do AGENTS.md e separa conhecimento do projeto de detalhes temporários. Nenhuma mudança é apresentada como aprovada ou aplicada.
```
