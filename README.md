# Candeeiro

Usina virtual de demonstração: 100 casas simuladas, com painel solar e bateria, coordenadas para cobrir a falta de energia quando uma usina cai.

O projeto está no começo. Por enquanto, há só a estrutura da solução e os serviços locais.

## Compilar e testar

É preciso ter o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), versão 10.0.405 ou posterior da linha 10.

```bash
dotnet build
dotnet test
dotnet format --verify-no-changes
```

O CI executa os mesmos comandos em cada PR.

## Banco e broker locais

É preciso ter o Docker com o Compose. Copie o arquivo de exemplo, troque as senhas em `.env` e suba o PostgreSQL e o Mosquitto:

```bash
cp .env.exemplo .env
docker compose up -d --wait
```

O PostgreSQL atende em `127.0.0.1:5433` e o Mosquitto em `127.0.0.1:1883`. As portas podem ser trocadas em `.env`.

O broker recusa conexão anônima. Os usuários `api` e `simulador` acessam só os tópicos do próprio papel.

A senha do banco vale a partir da criação do volume. Para trocá-la depois, apague os dados locais com `docker compose down -v` e suba de novo.

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `src/Candeeiro.Api` | Hospeda os módulos |
| `src/Candeeiro.Ingestao` | Simulações, casas, baterias e medições |
| `src/Candeeiro.Despacho` | Balanço da rede e ordens para as baterias |
| `src/Candeeiro.Painel` | Envio do estado ao painel web |
| `src/Candeeiro.Contratos` | Mensagens trocadas entre a API e o simulador |
| `src/Candeeiro.Simulador` | Casas simuladas, em processo separado |
| `infra/` | Configuração do Mosquitto |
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
