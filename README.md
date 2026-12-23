# Candeeiro

Usina virtual de demonstração: 100 casas simuladas, com painel solar e bateria, coordenadas para cobrir a falta de energia quando uma usina cai.

O projeto está no começo. Por enquanto, há só a estrutura da solução.

## Compilar e testar

É preciso ter o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), versão 10.0.405 ou posterior da linha 10.

```bash
dotnet build
dotnet test
```

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `src/Candeeiro.Api` | Hospeda os módulos |
| `src/Candeeiro.Ingestao` | Simulações, casas, baterias e medições |
| `src/Candeeiro.Despacho` | Balanço da rede e ordens para as baterias |
| `src/Candeeiro.Painel` | Envio do estado ao painel web |
| `src/Candeeiro.Contratos` | Mensagens trocadas entre a API e o simulador |
| `src/Candeeiro.Simulador` | Casas simuladas, em processo separado |
| `tests/` | Testes de unidade e de integração |

## Documentação

- [Visão](docs/visao.md)
- [Requisitos](docs/requisitos.md)
- [Arquitetura](docs/arquitetura.md)
- [Decisões (ADRs)](docs/adr/README.md)
- [Roadmap](docs/roadmap.md)
- [Backlog](docs/backlog.md)

## Licença

[MIT](LICENSE)
