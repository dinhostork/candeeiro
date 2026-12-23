---
status: aceita
data: 2026-12-23
---

# 0002. .NET 10, a versão LTS atual

## Contexto

O projeto deve usar a versão LTS atual. Segundo o [índice oficial de versões](https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json), consultado em 23/12/2026:

| Versão | Tipo | Fim do suporte |
|---|---|---|
| .NET 11 | STS | 14/11/2028 |
| .NET 10 | LTS | 14/11/2028 |
| .NET 8 | LTS | encerrado em 10/11/2026 |

## Alternativas

1. **.NET 11.** É o mais recente e tem a mesma data de fim de suporte, mas não é LTS e saiu há pouco tempo.
2. **.NET 10.** É a LTS atual, com um ano de correções e bibliotecas já compatíveis.
3. **.NET 8.** Ainda aparece em muitas empresas, mas não recebe mais correções.

## Decisão

.NET 10 com EF Core 10, em toda a solução. A versão do SDK fica fixada em `global.json`.

## Consequências

- MQTTnet 5 e o provedor Npgsql para EF Core 10 atendem a essa versão.
- Pacotes ligados à plataforma, como o provedor Npgsql e `Microsoft.AspNetCore.*`, precisam ficar na linha 10, mesmo que exista a 11.
- A atualização para a próxima LTS será tratada em outro ADR.
