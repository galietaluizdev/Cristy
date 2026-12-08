# Rodada 01 · CT-001 · E1 · 08/12/2026

> Comportamento atual, antes de qualquer alteração de código. Navegador conduzido pela sessão principal (Playwright MCP), fuso `America/Sao_Paulo`, `pt-BR`, 1366×800. API em `http://localhost:5219` apontada para o banco de teste `Cristy_CT001`; web em `http://localhost:5173`.

## Resultado

| Cenário | Esperado pela leitura do código | Observado | Situação |
|---|---|---|---|
| **T1** Data da consulta de 01/12/2026 na lista e no detalhe | Lista 01/12/2026; detalhe 30/11/2026 | Lista **01/12/2026**; detalhe **30/11/2026** | Defeito BK-10 reproduzido |
| **T2** Cadastro pela tela, data de hoje, descrição com 1018 caracteres | Envio e gravação, sem bloqueio | 1 `POST /Consulta/Cadastrar` → 200; volta à lista; banco com 1018 caracteres | Linha de base do CA-18 registrada |

Planejados 2 · executados 2 · reproduziram o comportamento previsto 2 · bloqueados 0 · não executados 0.

## Evidências

- T1: [lista](T1-lista.png) e [detalhe](T1-detalhe.png)
- T2: [formulário](T2-formulario.png) e [depois de salvar](T2-depois-de-salvar.png)
- [Rede e conferência no banco](rede.txt) · [Console](console.log)

## Observações

- O BK-10 deixa de ser hipótese: a diferença de um dia aparece no detalhe com o navegador no horário de Brasília. A lista, que usa `timeZone: "UTC"`, mostra a data certa.
- A tela de cadastro aceita descrição com mais de 1000 caracteres e a API grava inteira. Este é o comportamento que o CA-18 manda preservar.
- O cabeçalho `Content-Type` malformado enviado pela tela (`application/json:charset=UTF-8`) foi aceito pela API.
- A tela escreve os dados da consulta no console (BK-06, fora do escopo).
- O banco principal `Cristy` continua com zero registros.

## O que não foi validado

Outros navegadores, outros fusos e a tela de edição (fora do E1).
