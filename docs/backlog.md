# Backlog

As issues da v1.0 estão detalhadas. Cada versão futura tem só um épico.

**Estimativas:** P até 1 hora, M até 2 horas, G até 4 horas. São tamanhos, não prazos. Se uma issue passar de G durante o trabalho, deve ser dividida.

**Labels:**

| Grupo | Valores |
|---|---|
| Tipo | `tipo:funcionalidade`, `tipo:tarefa`, `tipo:teste`, `tipo:docs`, `tipo:epico` |
| Módulo | `modulo:ingestao`, `modulo:despacho`, `modulo:painel`, `modulo:simulador`, `modulo:infra` |
| Prioridade | `prioridade:alta`, `prioridade:media`, `prioridade:baixa` |

A prioridade diz o que proteger se algo precisar esperar. A ordem de execução vem das dependências.

- **Alta:** sem ela, não há demo da queda, regra de despacho confiável ou tratamento das três falhas.
- **Média:** a v1.0 precisa dela, mas a demo principal já funciona sem.
- **Baixa:** melhora a v1.0 e pode ficar para o fim da etapa.

Os códigos (E1-01) servem para as dependências neste arquivo. No GitHub, cada um vira o número da issue correspondente.

**Vale para todas as issues:** o CI passa, o código novo tem teste quando há regra a verificar, e a documentação afetada é atualizada no mesmo PR.

---

## Etapa 1: Base

### E1-01. Criar a solução e a estrutura de projetos

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: nenhuma

**Tarefa técnica:** preparar o repositório para receber os módulos definidos no [ADR 0001](adr/0001-monolito-modular.md).

**Contexto:** o SDK do .NET ainda não está instalado na máquina de desenvolvimento. As referências entre projetos são o que impede um módulo de usar outro no sentido errado.

**Critérios de aceite**
- [ ] `dotnet --version` mostra um SDK 10, fixado em `global.json`.
- [ ] A solução contém `Candeeiro.Api`, `Candeeiro.Ingestao`, `Candeeiro.Despacho`, `Candeeiro.Painel`, `Candeeiro.Contratos` e `Candeeiro.Simulador` em `src/`, e um projeto de testes de unidade e um de integração em `tests/`.
- [ ] As referências entre projetos seguem o diagrama de módulos.
- [ ] `dotnet build` termina sem avisos e `dotnet test` executa ao menos um teste.
- [ ] O repositório tem `.gitignore`, `.editorconfig`, licença MIT e um README com o comando para compilar.

**Notas técnicas:** usar `Directory.Build.props` para ativar `Nullable` e `TreatWarningsAsErrors` em todos os projetos. Usar xUnit v3.

**Fora de escopo:** código de domínio, banco e Docker.

**Conceito de .NET:** solução, projetos e tipos de referência anuláveis. [global.json](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) · [Nullable reference types](https://learn.microsoft.com/en-us/dotnet/csharp/nullable-references)

### E1-02. Subir PostgreSQL e Mosquitto com Docker Compose

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: P · Dependências: E1-01

**Tarefa técnica:** oferecer banco e broker locais com um comando.

**Contexto:** a API e o simulador dependem dos dois serviços. A configuração do broker deve ser próxima da usada em produção ([ADR 0003](adr/0003-mosquitto-como-broker-mqtt.md)).

**Critérios de aceite**
- [ ] `docker compose up -d` deixa os dois serviços saudáveis.
- [ ] O broker recusa conexão anônima e tem usuários separados para a API e o simulador.
- [ ] Os dados do banco continuam após `docker compose restart`.
- [ ] As credenciais ficam em `.env`, fora do git, com um `.env.exemplo` no repositório.

**Notas técnicas:** fixar a versão principal das imagens. Expor as portas só em `127.0.0.1`.

**Fora de escopo:** contêineres da API e do simulador (E1-12) e produção (E5-01).

**Conceito de .NET:** configuração por ambiente e segredos locais. [Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/) · [App secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)

### E1-03. Configurar a integração contínua

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: E1-01

**Tarefa técnica:** verificar cada PR automaticamente.

**Contexto:** com uma pessoa só no projeto, o CI faz o papel da primeira revisão.

**Critérios de aceite**
- [ ] Todo PR executa compilação, testes e verificação de formato.
- [ ] Um erro proposital em cada verificação faz o CI falhar.
- [ ] Os pacotes NuGet ficam em cache entre execuções.
- [ ] A `main` só aceita PR com o CI aprovado.

**Notas técnicas:** usar `dotnet format --verify-no-changes`. Dar ao fluxo só permissão de leitura do conteúdo.

**Fora de escopo:** publicação de imagens e implantação (E5-04).

**Conceito de .NET:** ferramentas de linha de comando e formatação. [GitHub Actions e .NET](https://learn.microsoft.com/en-us/dotnet/devops/github-actions-overview) · [dotnet format](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-format)

### E1-04. Modelar simulação, casa e bateria

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:alta` · Estimativa: G · Dependências: E1-02

**Tarefa técnica:** criar as entidades, o `IngestaoDbContext` e a primeira migração.

**Contexto:** a simulação entra no modelo desde o início, para que o isolamento por visitante não exija refazer tabelas e rotas ([ADR 0007](adr/0007-simulacao-isolada-sem-login.md)).

**Critérios de aceite**
- [ ] A migração cria `simulacao`, `casa` e `bateria` no esquema `ingestao`, conforme o [modelo](arquitetura.md#f-modelo-entidade-relacionamento).
- [ ] Não é possível criar bateria com capacidade ou potência menor ou igual a zero, nem com carga inicial fora de 20% a 100%.
- [ ] Remover uma simulação remove suas casas e baterias.
- [ ] Testes cobrem os valores aceitos e recusados.

**Notas técnicas:** configurar o mapeamento em classes `IEntityTypeConfiguration<T>`. Usar `Guid.NewGuid()` para o identificador da simulação, para que não seja previsível.

**Fora de escopo:** tabela de medições (E1-10) e tabelas do Despacho.

**Conceito de .NET:** `DbContext`, mapeamento e migrações no EF Core. [Modeling](https://learn.microsoft.com/en-us/ef/core/modeling/) · [Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/) · [Relação um para um](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-one)

### E1-05. Criar uma simulação com 100 casas

Labels: `tipo:funcionalidade` `modulo:ingestao` `prioridade:alta` · Estimativa: M · Dependências: E1-04

**História:** como visitante, quero receber um cenário pronto para usar a demo sem configurar nada.

**Contexto:** as casas são geradas a partir de uma semente, para que o mesmo cenário possa ser repetido em testes. Os intervalos estão em [requisitos.md](requisitos.md#parâmetros-do-cenário).

**Critérios de aceite**
- [ ] `POST /api/simulacoes` responde 201 com o identificador, o horário de expiração e o cabeçalho `Location`.
- [ ] A simulação criada tem 100 casas, cada uma com uma bateria dentro dos intervalos definidos.
- [ ] A mesma semente gera sempre as mesmas casas.
- [ ] `GET /api/simulacoes/{id}` responde 200, ou 404 quando não existe.

**Notas técnicas:** usar Minimal APIs agrupadas por módulo. Passar um `Random` com semente ao gerador, em vez de usar `Random.Shared`.

**Fora de escopo:** limite de simulações (E4-12) e envio da configuração ao simulador (E2-01).

**Conceito de .NET:** Minimal APIs e injeção de dependência. [Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis) · [Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)

### E1-06. Consultar casas e baterias pela API

Labels: `tipo:funcionalidade` `modulo:ingestao` `prioridade:alta` · Estimativa: M · Dependências: E1-05

**História:** como visitante, quero consultar as casas da minha simulação para saber o que está sendo coordenado.

**Contexto:** o painel usa estas rotas para montar a tela antes da primeira atualização ao vivo.

**Critérios de aceite**
- [ ] `GET /api/simulacoes/{id}/casas` lista as casas com os dados da bateria.
- [ ] `GET /api/simulacoes/{id}/casas/{casaId}` detalha uma casa.
- [ ] Pedir uma casa por meio de outra simulação responde 404.
- [ ] A descrição OpenAPI inclui as rotas, os formatos de resposta e os erros.

**Notas técnicas:** projetar para DTOs com `Select` e usar `AsNoTracking`. Não devolver entidades do EF Core.

**Fora de escopo:** paginação, porque há no máximo 100 casas.

**Conceito de .NET:** LINQ, consultas sem rastreamento e OpenAPI. [LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/) · [Tracking](https://learn.microsoft.com/en-us/ef/core/querying/tracking) · [OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview)

### E1-07. Cadastrar, alterar e remover casas

Labels: `tipo:funcionalidade` `modulo:ingestao` `prioridade:baixa` · Estimativa: M · Dependências: E1-06

**História:** como visitante, quero mudar as casas da minha simulação para testar outros cenários pela API.

**Contexto:** esta issue completa a API de casas e baterias. Casa e bateria são gravadas juntas.

**Critérios de aceite**
- [ ] `POST`, `PUT` e `DELETE` funcionam nas rotas de casas e respondem 201, 200 e 204.
- [ ] A 101ª casa é recusada com 409.
- [ ] Dados inválidos respondem 400, indicando o campo e o motivo.
- [ ] Todos os erros usam o formato `ProblemDetails`.

**Notas técnicas:** repetir na API as validações do domínio apenas para dar mensagens claras. A regra continua no domínio.

**Fora de escopo:** tela de edição no painel e efeito no simulador (E2-01).

**Conceito de .NET:** resultados tipados e tratamento de erros. [Respostas em Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses) · [Erros em APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api)

### E1-08. Definir o contrato das mensagens MQTT

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: E1-01

**Tarefa técnica:** escrever tópicos e mensagens em um projeto usado pela API e pelo simulador.

**Contexto:** os dois processos só se conhecem por este contrato. Os tópicos estão em [arquitetura.md](arquitetura.md#tópicos-mqtt).

**Critérios de aceite**
- [ ] `Candeeiro.Contratos` tem tipos para configuração, medição e ordem.
- [ ] Os tópicos são montados e interpretados em um só lugar, com testes para tópicos válidos e inválidos.
- [ ] Testes confirmam o JSON exato de cada mensagem, com datas em UTC.
- [ ] Unidades e sinal da potência estão documentados nos tipos.

**Notas técnicas:** usar `record` e `DateTimeOffset`. Considerar o gerador de código do `System.Text.Json`.

**Fora de escopo:** conexão com o broker.

**Conceito de .NET:** `record` e serialização JSON. [Records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record) · [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to)

### E1-09. Publicar a medição de uma casa pelo simulador

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: M · Dependências: E1-02, E1-08

**Tarefa técnica:** criar o Worker do simulador e enviar uma medição periódica.

**Contexto:** é a primeira metade do caminho do simulador ao banco. Os valores podem ser fixos.

**Critérios de aceite**
- [ ] O simulador conecta com o próprio usuário e publica uma medição a cada 2 segundos, com QoS 1.
- [ ] A mensagem aparece em `mosquitto_sub` no tópico e no formato do contrato.
- [ ] Endereço, credenciais, simulação e casa vêm da configuração.
- [ ] `Ctrl+C` encerra o processo sem erro.

**Notas técnicas:** usar MQTTnet 5 dentro de um `BackgroundService` e repassar o `CancellationToken`.

**Fora de escopo:** 100 casas, curvas de consumo e reconexão, que ficam na etapa 2.

**Conceito de .NET:** Worker Service e cancelamento. [Workers](https://learn.microsoft.com/en-us/dotnet/core/extensions/workers) · [Cancelamento](https://learn.microsoft.com/en-us/dotnet/standard/threading/cancellation-in-managed-threads)

### E1-10. Receber a medição e gravar no banco

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:alta` · Estimativa: G · Dependências: E1-04, E1-08, E1-09

**Tarefa técnica:** assinar o tópico de medições na API e gravar cada uma no PostgreSQL.

**Contexto:** completa o primeiro caminho de ponta a ponta. A gravação em lotes vem depois, em E2-08.

**Critérios de aceite**
- [ ] Com o simulador em execução, a tabela `medicao` recebe uma linha a cada 2 segundos.
- [ ] A chave primária é `(casa_id, medida_em)`, conforme o [ADR 0004](adr/0004-medicoes-no-postgresql.md).
- [ ] Mensagem com JSON inválido ou casa desconhecida é descartada com aviso no log, sem parar a assinatura.
- [ ] `GET /api/simulacoes/{id}/casas/{casaId}/medicoes` devolve as mais recentes, com limite de quantidade.

**Notas técnicas:** o serviço em segundo plano é singleton e o `DbContext` é scoped. Criar um escopo com `IServiceScopeFactory` a cada gravação.

**Fora de escopo:** lotes, repetição e atraso, que ficam na etapa 2.

**Conceito de .NET:** serviços em segundo plano e tempo de vida das dependências. [Hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) · [DbContext](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)

### E1-11. Testar o caminho da medição com contêineres reais

Labels: `tipo:teste` `modulo:ingestao` `prioridade:alta` · Estimativa: G · Dependências: E1-03, E1-10

**Tarefa técnica:** criar a base dos testes de integração, com PostgreSQL e Mosquitto reais.

**Contexto:** banco em memória não tem o mesmo comportamento do PostgreSQL. Os testes das próximas etapas usam esta base.

**Critérios de aceite**
- [ ] Um teste publica uma medição por MQTT e a encontra no banco.
- [ ] Um teste percorre a criação e a consulta de uma simulação pela API.
- [ ] Os testes rodam no CI e na máquina local, sem depender do Compose.
- [ ] A espera por resultado usa condição com tempo limite, não pausa fixa.

**Notas técnicas:** usar Testcontainers e `WebApplicationFactory`. Compartilhar os contêineres entre os testes e isolar cada teste por simulação.

**Fora de escopo:** testes de navegador e de carga.

**Conceito de .NET:** testes de integração no ASP.NET Core. [Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests) · [Testes com o banco real](https://learn.microsoft.com/en-us/ef/core/testing/testing-with-the-database) · [Testcontainers](https://dotnet.testcontainers.org/)

### E1-12. Empacotar a API e o simulador em contêineres

Labels: `tipo:tarefa` `modulo:infra` `prioridade:media` · Estimativa: M · Dependências: E1-02, E1-10

**Tarefa técnica:** subir o sistema inteiro com um comando.

**Contexto:** quem visita o repositório deve conseguir rodar o projeto sem instalar o .NET.

**Critérios de aceite**
- [ ] `docker compose up` em um clone limpo inicia banco, broker, API e simulador.
- [ ] As migrações são aplicadas antes de a API receber requisições.
- [ ] Os contêineres da API e do simulador não rodam como root.
- [ ] O CI compila as duas imagens.
- [ ] O README explica como rodar tudo.

**Notas técnicas:** usar Dockerfile em estágios, com cópia dos arquivos de projeto antes do código para aproveitar o cache.

**Fora de escopo:** proxy, HTTPS e publicação das imagens (etapa 5).

**Conceito de .NET:** publicação e imagens oficiais. [.NET em contêineres](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)

---

## Etapa 2: Simulador

### E2-01. Publicar a configuração de cada simulação

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:alta` · Estimativa: M · Dependências: E1-05, E1-07, E1-10

**Tarefa técnica:** informar ao simulador, por mensagem retida, quais casas existem.

**Contexto:** o simulador não acessa o banco nem a API ([ADR 0008](adr/0008-simulador-em-processo-separado.md)). A mensagem retida permite que ele recupere tudo após reiniciar.

**Critérios de aceite**
- [ ] Criar uma simulação publica a configuração retida com casas, baterias, semente e relógio.
- [ ] Cadastrar, alterar ou remover uma casa publica a configuração atualizada.
- [ ] Encerrar uma simulação com `DELETE /api/simulacoes/{id}` publica conteúdo vazio e remove a mensagem retida.
- [ ] Ao iniciar, a API publica outra vez as configurações das simulações ativas.

**Notas técnicas:** publicar depois de salvar no banco. A republicação ao iniciar corrige o caso em que a API cai entre as duas operações.

**Fora de escopo:** padrão outbox.

**Conceito de .NET:** interfaces e opções tipadas para o cliente MQTT. [Options](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options)

### E2-02. Executar várias simulações ao mesmo tempo

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: G · Dependências: E1-09, E2-01

**Tarefa técnica:** iniciar, atualizar e encerrar simulações conforme as configurações recebidas.

**Contexto:** cada visitante tem uma simulação. Uma não pode atrasar nem alterar a outra.

**Critérios de aceite**
- [ ] Duas simulações com 100 casas enviam medições ao mesmo tempo, cada uma nos próprios tópicos.
- [ ] Uma configuração nova acrescenta, altera ou remove casas, sem mudar a carga das que continuam.
- [ ] Conteúdo vazio encerra apenas aquela simulação.
- [ ] Um erro em uma simulação é registrado e não interrompe as outras.
- [ ] Os envios das casas são espalhados no intervalo de 2 segundos, sem rajada de 100 mensagens.

**Notas técnicas:** manter um `ConcurrentDictionary` de simulações, cada uma com sua tarefa e seu `CancellationTokenSource`. Não criar uma tarefa por casa.

**Fora de escopo:** curvas de consumo e bateria (E2-04 e E2-05).

**Conceito de .NET:** `async`/`await`, `Task` e coleções concorrentes. [Programação assíncrona](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/) · [Coleções seguras](https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe/)

### E2-03. Criar o relógio acelerado

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: P · Dependências: E1-08

**Tarefa técnica:** converter tempo real em tempo simulado.

**Contexto:** 1 segundo real equivale a 1 minuto simulado. Trocar os dois tempos é um erro provável, por isso a conversão fica em um só lugar.

**Critérios de aceite**
- [ ] Dados início, fator e hora inicial, o relógio informa a hora simulada, inclusive após a meia-noite.
- [ ] O relógio converte uma duração real em horas simuladas para cálculos de energia.
- [ ] Os testes controlam o tempo e não usam pausas.

**Notas técnicas:** colocar em `Candeeiro.Contratos`, porque o Despacho também precisa da conversão. Usar `FakeTimeProvider` nos testes.

**Fora de escopo:** pausar ou mudar a velocidade durante a simulação.

**Conceito de .NET:** abstração do tempo. [TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)

### E2-04. Simular consumo e geração solar

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: M · Dependências: E2-02, E2-03

**Tarefa técnica:** gerar valores plausíveis conforme a hora simulada.

**Contexto:** às 18h, o consumo fica perto do pico e a geração é pequena. É o momento em que a queda da usina mais pesa.

**Critérios de aceite**
- [ ] O consumo médio às 18h fica entre 3,3 e 3,7 kW por casa e nunca é negativo.
- [ ] A geração é zero à noite e máxima perto do meio-dia.
- [ ] A variação entre casas é repetível com a mesma semente.
- [ ] Um teste percorre 24 horas simuladas e verifica esses limites.

**Notas técnicas:** funções puras que recebem hora, casa e fonte de aleatoriedade. Curvas por interpolação são suficientes.

**Fora de escopo:** nuvens, estações do ano e previsão do tempo (v2.1).

**Conceito de .NET:** funções puras, expressões `switch` e `Random` com semente. [Expressão switch](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression) · [Random](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-random)

### E2-05. Simular a bateria

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: M · Dependências: E2-04

**Tarefa técnica:** calcular a carga ao longo do tempo.

**Contexto:** a carga real só existe no simulador. A API a conhece pelas medições.

**Critérios de aceite**
- [ ] Sem ordem, a bateria recarrega só com a sobra solar da casa, até 100%.
- [ ] A recarga respeita a potência máxima.
- [ ] A bateria nunca fica abaixo de 20%, mesmo com uma ordem que peça isso.
- [ ] Um teste confere um caso calculado à mão: 10 kWh a 5 kW por 12 minutos simulados perdem 10 pontos percentuais.
- [ ] As medições trazem carga e potência com o sinal do contrato.

**Notas técnicas:** energia = potência × horas simuladas. Preparar o método que recebe a potência de descarga; a ordem por MQTT vem em E3-08.

**Fora de escopo:** perdas, desgaste e temperatura.

**Conceito de .NET:** classes, encapsulamento e testes parametrizados. [Tipos em C#](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/) · [Testes com xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit)

### E2-06. Provocar falhas no simulador

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: M · Dependências: E2-02

**Tarefa técnica:** fazer o simulador repetir, atrasar e deixar de enviar medições.

**Contexto:** as três falhas da v1.0 precisam ser provocadas de propósito para que os testes percorram o caminho real.

**Critérios de aceite**
- [ ] É possível configurar o percentual de medições repetidas, o percentual e a duração do atraso, e quantas casas ficam mudas.
- [ ] Uma casa muda pode voltar a enviar.
- [ ] Com tudo em zero, o comportamento não muda.
- [ ] O padrão em produção é zero.

**Notas técnicas:** aplicar as falhas em uma camada entre o cálculo e a publicação. Usar a semente da simulação.

**Fora de escopo:** controles no painel.

**Conceito de .NET:** decorador com injeção de dependência. [Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)

### E2-07. Manter o estado atual das casas em memória

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:alta` · Estimativa: M · Dependências: E1-10

**Tarefa técnica:** guardar a última medição válida de cada casa e expor a leitura por uma interface.

**Contexto:** o despacho e o painel leem o estado a cada segundo e não devem consultar o banco para isso.

**Critérios de aceite**
- [ ] A leitura devolve todas as casas de uma simulação, com a última medição e o horário dela.
- [ ] Casas sem nenhuma medição aparecem como "sem sinal".
- [ ] Ao iniciar, a API carrega as simulações ativas do banco.
- [ ] Um teste lê e atualiza o estado ao mesmo tempo, sem erro nem leitura parcial.

**Notas técnicas:** guardar `record` imutável por casa e trocar a referência inteira. A interface pública será o ponto de troca na v2.0.

**Fora de escopo:** estado distribuído.

**Conceito de .NET:** imutabilidade e concorrência. [Coleções seguras](https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe/) · [Records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)

### E2-08. Gravar medições em lotes

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:alta` · Estimativa: G · Dependências: E1-11, E2-07

**Tarefa técnica:** trocar a gravação individual por uma fila com lotes.

**Contexto:** a meta é de cerca de 500 medições por segundo. Uma gravação por medição desperdiça idas ao banco.

**Critérios de aceite**
- [ ] O lote é gravado a cada 500 ms ou 500 medições, o que vier primeiro.
- [ ] A fila tem tamanho máximo. Quando enche, a recepção espera em vez de descartar.
- [ ] Um erro temporário do banco é tentado de novo, sem perder o lote.
- [ ] Ao encerrar a API, a fila é esvaziada.
- [ ] Um teste publica 1.000 medições e encontra as 1.000 no banco.

**Notas técnicas:** usar `Channel.CreateBounded<T>` e `INSERT ... SELECT FROM unnest(...) ON CONFLICT DO NOTHING`, com parâmetros.

**Fora de escopo:** `COPY` binário, a menos que o teste de carga mostre necessidade.

**Conceito de .NET:** produtor e consumidor com canais. [Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) · [SQL no EF Core](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)

### E2-09. Tratar medição repetida e atrasada

Labels: `tipo:funcionalidade` `modulo:ingestao` `prioridade:alta` · Estimativa: M · Dependências: E2-06, E2-08

**História:** como visitante, quero que o painel mostre a situação atual mesmo quando as mensagens chegam repetidas ou fora de ordem.

**Contexto:** as regras estão no [ADR 0010](adr/0010-falhas-de-medicao.md).

**Critérios de aceite**
- [ ] A mesma medição enviada duas vezes gera uma linha e não altera o estado.
- [ ] Uma medição mais antiga que a última aplicada é gravada com `atrasada = true`, sem alterar o estado.
- [ ] O mesmo vale para uma medição com mais de 10 segundos.
- [ ] Uma medição com horário mais de 5 segundos no futuro ou valor impossível é descartada.
- [ ] Contadores separados mostram repetidas, atrasadas e inválidas.
- [ ] Um teste de integração usa as falhas do simulador.

**Notas técnicas:** separar a classificação em uma função pura, que recebe a medição, a última aplicada e a hora atual.

**Fora de escopo:** casa sem sinal (E3-09).

**Conceito de .NET:** pattern matching. [Pattern matching](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching)

### E2-10. Reconectar sozinho ao broker

Labels: `tipo:tarefa` `modulo:infra` `prioridade:media` · Estimativa: M · Dependências: E2-02, E2-08

**Tarefa técnica:** recuperar a comunicação após queda do broker, da API ou do simulador.

**Contexto:** a demo roda sem ninguém acompanhando. Nenhum reinício pode exigir ação manual.

**Critérios de aceite**
- [ ] API e simulador iniciam mesmo com o broker fora e conectam quando ele volta.
- [ ] As tentativas usam espera crescente, com limite de 10 segundos.
- [ ] Após reconectar, as assinaturas são refeitas e a API publica outra vez as configurações.
- [ ] O simulador não acumula medições antigas durante a queda.
- [ ] Um teste reinicia o broker e confirma que as medições voltam.

**Notas técnicas:** colocar a conexão em um componente usado pelos dois processos. Acrescentar variação aleatória à espera.

**Fora de escopo:** broker em cluster.

**Conceito de .NET:** ciclo de vida de serviços e logs estruturados. [Hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) · [Logging](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging)

### E2-11. Encerrar simulações vencidas e apagar os dados

Labels: `tipo:tarefa` `modulo:ingestao` `prioridade:media` · Estimativa: M · Dependências: E2-01, E2-07

**Tarefa técnica:** impedir que simulações antigas ocupem a máquina.

**Contexto:** a duração máxima é de 30 minutos. O encerramento por falta de espectador vem em E4-11.

**Critérios de aceite**
- [ ] Uma simulação vencida é encerrada, sai da memória e para de gerar medições.
- [ ] Todos os seus dados são apagados em até 5 minutos.
- [ ] Medições que chegam após o encerramento são descartadas sem erro.
- [ ] Outros módulos podem limpar os próprios dados por uma interface pública da Ingestão.
- [ ] Reiniciar a API durante a limpeza não deixa dados para trás.

**Notas técnicas:** usar `PeriodicTimer` e `ExecuteDeleteAsync`.

**Fora de escopo:** histórico permanente.

**Conceito de .NET:** tarefas periódicas e exclusão em massa. [PeriodicTimer](https://learn.microsoft.com/en-us/dotnet/api/system.threading.periodictimer) · [ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)

---

## Etapa 3: Despacho e testes

### E3-01. Calcular o balanço de potência

Labels: `tipo:tarefa` `modulo:despacho` `prioridade:alta` · Estimativa: M · Dependências: E2-07

**Tarefa técnica:** calcular falta e percentual atendido a partir do estado das casas.

**Contexto:** é a conta que alimenta tanto a decisão quanto o painel.

**Critérios de aceite**
- [ ] A função recebe casas e usina e devolve consumo, solar, usina, baterias, falta e percentual atendido.
- [ ] Com a usina ativa e capacidade suficiente, a falta é zero.
- [ ] A geração da usina nunca passa da capacidade nem fica negativa.
- [ ] A recarga conta como consumo adicional, e o percentual fica entre 0 e 100.
- [ ] Testes cobrem usina ativa, usina fora, sobra solar e nenhuma casa com sinal.

**Notas técnicas:** separar a falta antes das baterias, usada na decisão, da falta restante, mostrada no painel.

**Fora de escopo:** escolher baterias (E3-02).

**Conceito de .NET:** LINQ em memória e `record`. [LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/)

### E3-02. Escolher as baterias que cobrem a falta

Labels: `tipo:funcionalidade` `modulo:despacho` `prioridade:alta` · Estimativa: G · Dependências: E2-03, E3-01

**História:** como visitante, quero que as baterias mais cheias assumam primeiro para que a rede seja sustentada sem esgotar nenhuma casa.

**Contexto:** é a regra central do projeto. O cálculo, com as faixas de carga, está no [ADR 0009](adr/0009-regra-e-ciclo-de-despacho.md).

**Critérios de aceite**
- [ ] As baterias são escolhidas por faixa de carga de 5 pontos percentuais, da mais cheia para a menos cheia.
- [ ] Dentro da faixa, quem já está descarregando vem primeiro, depois a de maior carga, com desempate pelo identificador.
- [ ] Nenhuma ordem passa da potência máxima.
- [ ] Bateria com 20% ou menos não descarrega.
- [ ] Perto do piso, a potência é reduzida conforme o horizonte.
- [ ] A soma das ordens é igual à falta quando há potência suficiente.
- [ ] Quando não há, todas as disponíveis entregam o limite e a falta restante é informada.
- [ ] Com falta zero, nenhuma bateria é acionada.

**Notas técnicas:** escrever os testes antes do código. Função pura, sem banco, MQTT ou relógio. Converter o horizonte para horas simuladas.

**Fora de escopo:** ciclo e envio das ordens.

**Conceito de .NET:** testes de unidade com `Theory`. [Testes com xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit)

### E3-03. Testar o despacho com cenários aleatórios

Labels: `tipo:teste` `modulo:despacho` `prioridade:media` · Estimativa: M · Dependências: E3-02

**Tarefa técnica:** verificar as regras que nunca podem ser quebradas.

**Contexto:** exemplos escritos à mão não cobrem todas as combinações de carga, potência e falta.

**Critérios de aceite**
- [ ] 1.000 cenários com sementes conhecidas respeitam potência máxima, piso e soma menor ou igual à falta.
- [ ] Nenhuma bateria é acionada enquanto outra, de faixa mais cheia, ainda tem potência disponível.
- [ ] Com consumo constante, uma bateria só é trocada por outra da mesma faixa quando deixa de ter potência disponível.
- [ ] A mesma entrada, em outra ordem, gera o mesmo resultado.
- [ ] Uma falha informa a semente que a reproduz.
- [ ] Uma simulação de vários ciclos termina sem bateria abaixo de 20%.

**Notas técnicas:** xUnit e `Random` com semente bastam. Não acrescentar biblioteca de testes por propriedades.

**Fora de escopo:** medição de desempenho.

**Conceito de .NET:** dados de teste gerados e asserções próprias. [Random](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-random)

### E3-04. Derrubar e religar a usina pela API

Labels: `tipo:funcionalidade` `modulo:despacho` `prioridade:alta` · Estimativa: M · Dependências: E1-05

**História:** como visitante, quero derrubar e religar a usina para ver como a rede reage.

**Contexto:** a usina é um estado do Despacho, sem medições próprias na v1.0. Esta issue cria também o `DespachoDbContext`.

**Critérios de aceite**
- [ ] `POST .../usina/queda` e `POST .../usina/retorno` mudam o estado e registram o evento com horário.
- [ ] Repetir a mesma ação responde 200 sem criar outro evento.
- [ ] Simulação inexistente ou encerrada responde 404.
- [ ] Uma simulação nova começa com a usina ativa.
- [ ] Após reiniciar a API, o estado é o do último evento.

**Notas técnicas:** esquema `despacho`, com migrações separadas. Indicar o contexto com `--context`.

**Fora de escopo:** reação das baterias (E3-05) e botão (E4-08).

**Conceito de .NET:** vários `DbContext` e operações idempotentes. [DbContext](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)

### E3-05. Executar o ciclo de despacho

Labels: `tipo:tarefa` `modulo:despacho` `prioridade:alta` · Estimativa: G · Dependências: E3-02, E3-04

**Tarefa técnica:** refazer balanço e escolha a cada segundo, em cada simulação ativa.

**Contexto:** recalcular tudo a cada ciclo corrige sozinho mudanças de consumo, baterias vazias e casas perdidas.

**Critérios de aceite**
- [ ] Cada simulação ativa é processada uma vez por segundo.
- [ ] Derrubar ou religar a usina antecipa o ciclo daquela simulação.
- [ ] Nunca há dois ciclos ao mesmo tempo na mesma simulação.
- [ ] Um erro em uma simulação é registrado e não afeta as outras.
- [ ] O último balanço fica disponível por uma interface pública.

**Notas técnicas:** um `BackgroundService` percorre as simulações. A antecipação pode usar um `Channel`. Usar `TimeProvider`.

**Fora de escopo:** publicação das ordens (E3-07).

**Conceito de .NET:** serviço periódico e sincronização. [PeriodicTimer](https://learn.microsoft.com/en-us/dotnet/api/system.threading.periodictimer) · [Hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services)

### E3-06. Calcular a frequência simulada da rede

Labels: `tipo:tarefa` `modulo:despacho` `prioridade:media` · Estimativa: M · Dependências: E3-05

**Tarefa técnica:** transformar a falta restante de cada ciclo em uma frequência que cai e se recupera.

**Contexto:** a frequência ilustra o efeito da queda e não decide o despacho. A equação e os parâmetros estão no [ADR 0011](adr/0011-balanco-em-kw-e-frequencia-simulada.md).

**Critérios de aceite**
- [ ] Sem falta, a frequência permanece em 60 Hz.
- [ ] Com falta total constante, ela se aproxima de 57 Hz, sem passar disso.
- [ ] Um teste confere um caso calculado à mão: partindo de 60 Hz, com falta total por 3 segundos, o resultado é 58,10 Hz.
- [ ] Um passo de 2 segundos dá o mesmo resultado que dois passos de 1 segundo com a mesma falta.
- [ ] Quando a falta é coberta, ela volta a 60 Hz, com tolerância de 0,1 Hz, em até 12 segundos.
- [ ] Cada simulação tem a própria frequência, publicada junto com o balanço.

**Notas técnicas:** função pura que recebe frequência anterior, falta, consumo e intervalo. Usar tempo real, não o simulado, e tratar consumo zero. Reiniciar a API pode recomeçar em 60 Hz.

**Fora de escopo:** usar a frequência no despacho, frequência acima de 60 Hz e desligamento automático de carga.

**Conceito de .NET:** funções puras e comparação de números com tolerância em testes. [Testes com xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit)

### E3-07. Publicar as ordens de descarga

Labels: `tipo:tarefa` `modulo:despacho` `prioridade:alta` · Estimativa: M · Dependências: E3-05

**Tarefa técnica:** enviar as decisões às casas por MQTT.

**Contexto:** toda ordem tem validade de 5 segundos. Se a comunicação cair, a bateria para sozinha.

**Critérios de aceite**
- [ ] A ordem é publicada quando muda mais de 0,1 kW ou faltam 3 segundos ou menos para vencer.
- [ ] Durante a falta, baterias não escolhidas recebem 0 kW.
- [ ] Quando a usina volta, as ordens são encerradas com 0 kW e vencimento imediato.
- [ ] As ordens não são retidas no broker.
- [ ] Falha ao publicar não interrompe o ciclo.

**Notas técnicas:** guardar em memória a última ordem enviada a cada casa. Separar a decisão de publicar em uma função testável.

**Fora de escopo:** confirmação de recebimento. A medição seguinte mostra o efeito.

**Conceito de .NET:** interfaces para isolar infraestrutura. [Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)

### E3-08. Obedecer às ordens no simulador

Labels: `tipo:tarefa` `modulo:simulador` `prioridade:alta` · Estimativa: M · Dependências: E2-05, E3-07

**Tarefa técnica:** aplicar a potência pedida e respeitar o vencimento.

**Contexto:** fecha o ciclo entre decisão e efeito medido.

**Critérios de aceite**
- [ ] A bateria descarrega na potência pedida, limitada pela potência máxima e pelo piso.
- [ ] Uma ordem de 0 kW impede a recarga enquanto for válida.
- [ ] Sem renovação, a descarga para em até 5 segundos.
- [ ] Uma ordem já vencida é ignorada.
- [ ] Ordem para casa ou simulação desconhecida é ignorada sem erro.

**Notas técnicas:** comparar a validade com o tempo real, e não com o simulado.

**Fora de escopo:** recusa de ordens pela casa.

**Conceito de .NET:** `DateTimeOffset` e testes com tempo controlado. [TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)

### E3-09. Compensar casas que somem da rede

Labels: `tipo:funcionalidade` `modulo:despacho` `prioridade:alta` · Estimativa: M · Dependências: E2-06, E3-08

**História:** como visitante, quero que as outras baterias assumam quando uma casa some para que a rede continue atendida.

**Contexto:** uma casa sem medição válida há mais de 10 segundos sai do balanço e do despacho ([ADR 0010](adr/0010-falhas-de-medicao.md)).

**Critérios de aceite**
- [ ] Após 10 segundos, a casa passa a "sem sinal" e deixa de receber ordens.
- [ ] No ciclo seguinte, as outras cobrem a falta, se houver potência.
- [ ] Ao voltar a enviar, a casa retorna sem ação manual.
- [ ] O balanço informa quantas casas estão sem sinal.
- [ ] Um teste silencia 10 casas durante a queda e verifica a compensação e o retorno.

**Notas técnicas:** calcular o estado pela idade da última medição, ao ler. Não criar um temporizador por casa.

**Fora de escopo:** estimar o consumo de casas sem sinal.

**Conceito de .NET:** estados com `enum` e expressões `switch`. [Expressão switch](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression)

### E3-10. Registrar balanço e ordens

Labels: `tipo:tarefa` `modulo:despacho` `prioridade:media` · Estimativa: M · Dependências: E2-11, E3-06, E3-07

**Tarefa técnica:** guardar o histórico usado pelo gráfico e pelas medições de desempenho.

**Contexto:** o painel precisa mostrar o passado recente ao carregar, e o teste de carga precisa do tempo de reação.

**Critérios de aceite**
- [ ] Cada simulação grava um balanço por segundo, com a frequência simulada.
- [ ] Mudanças de potência são gravadas em `ordem`; renovações, não.
- [ ] `GET /api/simulacoes/{id}/balanco` devolve os últimos minutos, com limite.
- [ ] Lentidão no banco não atrasa o ciclo de despacho.
- [ ] Os dados do Despacho são apagados quando a simulação termina.

**Notas técnicas:** usar uma fila limitada, como em E2-08. Se a fila encher, descartar o mais antigo e contar.

**Fora de escopo:** relatórios.

**Conceito de .NET:** políticas de fila cheia em canais. [Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)

### E3-11. Testar queda e recuperação de ponta a ponta

Labels: `tipo:teste` `modulo:despacho` `prioridade:alta` · Estimativa: G · Dependências: E1-11, E3-09, E3-10

**Tarefa técnica:** provar o cenário da demo com API, simulador, broker e banco reais.

**Contexto:** é o teste que protege a promessa do projeto. A meta de 5 segundos do RNF-01 é medida na VPS, em E5-08.

**Critérios de aceite**
- [ ] Após a queda, o balanço volta a pelo menos 99% de atendimento dentro do tempo limite do teste.
- [ ] A queda aciona pelo menos 70 baterias com os parâmetros padrão.
- [ ] Nenhuma medição fica abaixo de 20%.
- [ ] Após o retorno, nenhuma bateria descarrega.
- [ ] Com baterias quase vazias, o sistema mostra a falta restante.
- [ ] Uma tabela em `docs/` relaciona RF-11 a RF-21 e RF-27 aos testes.

**Notas técnicas:** usar um tempo limite folgado no CI, para que o teste não falhe por lentidão da máquina.

**Fora de escopo:** desempenho e interface.

**Conceito de .NET:** testes de integração com vários hospedeiros. [Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)

---

## Etapa 4: Painel ao vivo

### E4-01. Criar a aplicação React

Labels: `tipo:tarefa` `modulo:painel` `prioridade:alta` · Estimativa: M · Dependências: E1-03, E1-12

**Tarefa técnica:** preparar o projeto web e servi-lo pela API.

**Contexto:** o painel e a API ficam na mesma origem, sem CORS.

**Critérios de aceite**
- [ ] O projeto em `web/` usa React, TypeScript estrito e Vite.
- [ ] Em desenvolvimento, as chamadas a `/api` e `/hubs` chegam à API local.
- [ ] A imagem da API inclui e serve o painel compilado.
- [ ] Abrir diretamente um endereço interno do painel funciona, e uma rota de API inexistente continua respondendo 404.
- [ ] O CI verifica tipos, lint e compilação.

**Notas técnicas:** usar `MapFallbackToFile` para as rotas do painel.

**Fora de escopo:** biblioteca de componentes e renderização no servidor.

**Conceito de .NET:** middleware e arquivos estáticos. [Static files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files)

### E4-02. Abrir uma simulação própria ao entrar na demo

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:alta` · Estimativa: M · Dependências: E3-04, E4-01

**História:** como visitante, quero que a demo comece pronta e só minha para explorar sem cadastro nem interferência.

**Contexto:** o identificador fica no endereço, em `/s/{id}`, para que recarregar a página mantenha a simulação.

**Critérios de aceite**
- [ ] O botão "Iniciar simulação" cria uma simulação e leva a `/s/{id}`.
- [ ] Recarregar a página mantém a simulação.
- [ ] "Reiniciar" encerra a atual e abre outra.
- [ ] Dois navegadores recebem simulações diferentes.
- [ ] Clicar duas vezes não cria duas simulações.

**Notas técnicas:** gerar os tipos TypeScript a partir do OpenAPI, para que mudanças na API apareçam como erro de compilação.

**Fora de escopo:** limites (E4-12) e login (v1.1).

**Conceito de .NET:** OpenAPI como contrato entre C# e TypeScript. [OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview)

### E4-03. Transmitir o estado por SignalR

Labels: `tipo:tarefa` `modulo:painel` `prioridade:alta` · Estimativa: G · Dependências: E3-06, E3-09

**Tarefa técnica:** enviar um retrato por segundo ao grupo de cada simulação.

**Contexto:** o grupo garante que cada visitante receba só a própria simulação ([ADR 0005](adr/0005-signalr-no-painel.md)).

**Critérios de aceite**
- [ ] O cliente entra no grupo informando a simulação; um identificador inexistente é recusado.
- [ ] O grupo recebe um retrato por segundo, com balanço, frequência simulada, estado da usina, hora simulada e casas.
- [ ] Um teste com dois clientes prova que um não recebe dados do outro.
- [ ] Simulações sem espectador não geram envio.
- [ ] O retrato informa o horário da medição mais recente, para medir o RNF-02.

**Notas técnicas:** usar hub fortemente tipado e `IHubContext` a partir do serviço em segundo plano.

**Fora de escopo:** envio só das diferenças.

**Conceito de .NET:** hubs, grupos e `IHubContext`. [Hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs) · [Grupos](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups) · [HubContext](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubcontext)

### E4-04. Conectar o painel ao vivo e recuperar quedas

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:alta` · Estimativa: M · Dependências: E4-02, E4-03

**História:** como visitante, quero que o painel se recupere sozinho para não confundir uma queda da minha internet com a queda da usina.

**Contexto:** após reconectar, o cliente precisa entrar no grupo de novo.

**Critérios de aceite**
- [ ] A tela recebe o retrato e se atualiza a cada segundo.
- [ ] Ao perder a conexão, um aviso informa que os dados estão parados.
- [ ] Ao reconectar, o painel volta ao estado atual sem recarregar.
- [ ] Sair da página encerra a conexão.
- [ ] As tentativas continuam após as primeiras falhas, com espera crescente.

**Notas técnicas:** usar `@microsoft/signalr` na mesma versão principal do servidor e uma política própria em `withAutomaticReconnect`.

**Fora de escopo:** funcionamento sem internet.

**Conceito de .NET:** protocolo e ciclo de conexão do SignalR. [Cliente JavaScript](https://learn.microsoft.com/en-us/aspnet/core/signalr/javascript-client)

### E4-05. Mostrar o balanço da rede

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:alta` · Estimativa: M · Dependências: E4-04

**História:** como visitante, quero ver de onde vem a energia para entender quem está sustentando a rede.

**Contexto:** é a área principal da tela. A frequência simulada entra em E4-06.

**Critérios de aceite**
- [ ] A tela mostra consumo, solar, usina, baterias e falta em kW, além do percentual atendido.
- [ ] Uma frase resume a situação: usina ativa, baterias sustentando ou energia insuficiente.
- [ ] A hora simulada e o aviso de tempo acelerado ficam visíveis.
- [ ] Os números usam formato brasileiro e não fazem a tela mudar de lugar.

**Notas técnicas:** a API calcula; o painel só apresenta. A frase não deve ser anunciada por leitor de tela a cada segundo, só quando a situação muda.

**Fora de escopo:** gráfico (E4-09).

**Conceito de .NET:** desenho de DTOs para consumo externo. [Records](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)

### E4-06. Mostrar a frequência da rede

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:media` · Estimativa: M · Dependências: E3-06, E4-05

**História:** como visitante, quero ver a frequência cair e voltar para sentir a queda da usina e a reação das baterias.

**Contexto:** o valor é simulado e didático ([ADR 0011](adr/0011-balanco-em-kw-e-frequencia-simulada.md)). A tela precisa dizer isso.

**Critérios de aceite**
- [ ] A tela mostra a frequência em Hz, com duas casas decimais, perto do balanço.
- [ ] O valor é identificado como simulado, com uma explicação curta ao alcance do teclado e do toque.
- [ ] Queda, recuperação e normalidade são distinguíveis sem depender só de cor.
- [ ] Nenhum texto afirma que o sistema controla a frequência de uma rede real.

**Notas técnicas:** o servidor calcula. O painel pode suavizar o movimento entre dois valores, sem inventar outros.

**Fora de escopo:** linha da frequência no gráfico (E4-09).

**Conceito de .NET:** evolução de um contrato do hub sem quebrar o cliente. [Hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs)

### E4-07. Mostrar as 100 baterias

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:alta` · Estimativa: M · Dependências: E4-04

**História:** como visitante, quero ver todas as baterias de uma vez para perceber que muitas casas pequenas agem como uma usina.

**Contexto:** é a imagem central da demo e a base do vídeo.

**Critérios de aceite**
- [ ] As 100 baterias aparecem em uma grade, com carga e estado.
- [ ] Os estados são distinguíveis sem depender só de cor.
- [ ] Cada bateria mantém sua posição.
- [ ] A tela informa quantas estão em cada estado.
- [ ] As atualizações não travam a rolagem em um celular intermediário.

**Notas técnicas:** usar elementos HTML ou SVG. Evitar redesenhar baterias que não mudaram.

**Fora de escopo:** mapa (v1.2).

**Conceito de .NET:** serialização de `enum` como texto. [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to)

### E4-08. Derrubar e religar a usina pelo painel

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:alta` · Estimativa: P · Dependências: E3-04, E4-05

**História:** como visitante, quero derrubar a usina com um clique para ver as baterias reagirem.

**Contexto:** é a ação principal da demo.

**Critérios de aceite**
- [ ] O botão "Derrubar usina" tem destaque na tela.
- [ ] Após a confirmação da API, ele passa a "Religar usina".
- [ ] Durante a requisição, o botão não aceita outro clique.
- [ ] Um erro é mostrado em texto e permite tentar de novo.
- [ ] O estado do botão vem do servidor, inclusive após recarregar.

**Notas técnicas:** enviar por REST. O hub só transmite.

**Fora de escopo:** outros tipos de falha no painel.

**Conceito de .NET:** separação entre comandos HTTP e transmissão. [Introdução ao SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction)

### E4-09. Mostrar o gráfico da queda e da recuperação

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:media` · Estimativa: G · Dependências: E3-10, E4-06

**História:** como visitante, quero ver a linha do tempo para comparar o antes, a queda e a recuperação.

**Contexto:** o histórico vem da API e continua com os retratos ao vivo.

**Critérios de aceite**
- [ ] O gráfico mostra consumo e a contribuição de usina, solar e baterias nos últimos 5 minutos reais.
- [ ] Os momentos de queda e retorno aparecem marcados.
- [ ] A falta é visível quando as baterias não bastam.
- [ ] A frequência simulada aparece em um gráfico próprio, alinhado no tempo, sem dividir o eixo com os kW.
- [ ] Ao recarregar a página, o histórico recente reaparece, sem pontos duplicados.
- [ ] Um resumo em texto apresenta a mesma informação principal.

**Notas técnicas:** escolher uma biblioteca de gráficos já madura e verificar o peso no pacote final. Juntar histórico e ao vivo pelo horário.

**Fora de escopo:** exportação e seleção de período.

**Conceito de .NET:** consultas ordenadas e limitadas no EF Core. [Tracking](https://learn.microsoft.com/en-us/ef/core/querying/tracking) · [LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/)

### E4-10. Mostrar os detalhes de uma casa

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:baixa` · Estimativa: M · Dependências: E4-07

**História:** como visitante, quero abrir uma casa para entender por que a bateria dela foi ou não acionada.

**Contexto:** a API já oferece os dados da casa e as medições recentes.

**Critérios de aceite**
- [ ] Selecionar uma bateria abre consumo, solar, carga, potência atual, potência máxima e estado.
- [ ] As medições recentes aparecem em uma tabela, com as atrasadas identificadas.
- [ ] Os valores atuais seguem ao vivo.
- [ ] O detalhe abre e fecha pelo teclado, e o foco volta à bateria.

**Notas técnicas:** usar o elemento `<dialog>` ou uma área lateral.

**Fora de escopo:** editar a casa pelo painel.

**Conceito de .NET:** vínculo de parâmetros de rota e consulta. [Parameter binding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding)

### E4-11. Encerrar simulações sem espectador

Labels: `tipo:tarefa` `modulo:painel` `prioridade:media` · Estimativa: M · Dependências: E2-11, E4-03

**Tarefa técnica:** liberar a vaga de quem fechou a página.

**Contexto:** há só 10 vagas simultâneas. A Ingestão já sabe encerrar; falta informar a presença.

**Critérios de aceite**
- [ ] Uma simulação sem conexão por 2 minutos é encerrada.
- [ ] Recarregar a página ou perder a conexão por instantes não encerra a simulação.
- [ ] Com duas abas na mesma simulação, fechar uma não afeta a outra.
- [ ] Uma simulação criada e nunca aberta também é encerrada.
- [ ] Quem volta depois vê que ela terminou e pode criar outra.

**Notas técnicas:** contar conexões em `OnConnectedAsync` e `OnDisconnectedAsync` é sujeito a erro. Preferir registrar presença a cada retrato enviado.

**Fora de escopo:** retomar uma simulação encerrada.

**Conceito de .NET:** eventos de conexão do hub. [Hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs)

### E4-12. Limitar a criação de simulações

Labels: `tipo:funcionalidade` `modulo:ingestao` `prioridade:media` · Estimativa: M · Dependências: E4-02, E4-11

**História:** como visitante, quero saber quando a demo está cheia para tentar mais tarde em vez de achar que ela quebrou.

**Contexto:** a rota é pública e cada simulação consome recursos da VPS.

**Critérios de aceite**
- [ ] A 11ª simulação simultânea recebe 503 e uma mensagem que o painel mostra.
- [ ] Mais de 5 criações por minuto do mesmo IP recebem 429 com `Retry-After`.
- [ ] Dois pedidos simultâneos pela última vaga não passam do limite.
- [ ] Os limites vêm da configuração.
- [ ] Simulações em andamento não são afetadas.

**Notas técnicas:** usar o limitador do ASP.NET Core. Atrás do proxy, o IP real depende da configuração de E5-01.

**Fora de escopo:** fila de espera.

**Conceito de .NET:** middleware de limite de requisições. [Rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)

### E4-13. Tratar carregamento, erro e simulação encerrada

Labels: `tipo:funcionalidade` `modulo:painel` `prioridade:media` · Estimativa: M · Dependências: E4-08, E4-12

**História:** como visitante, quero entender o que está acontecendo quando algo não funciona para saber o que fazer.

**Contexto:** quem avalia o projeto pode chegar no pior momento. A tela nunca deve ficar em branco.

**Critérios de aceite**
- [ ] Há telas para carregando, aguardando as primeiras medições, demo cheia, simulação encerrada e servidor fora.
- [ ] Cada uma diz o que aconteceu e oferece uma ação.
- [ ] Um erro inesperado no painel mostra uma mensagem, não uma tela vazia.
- [ ] Um identificador inválido no endereço leva à tela de simulação não encontrada.

**Notas técnicas:** usar o `type` do `ProblemDetails` para diferenciar os casos, e não o texto.

**Fora de escopo:** página de status.

**Conceito de .NET:** `ProblemDetails` como contrato de erro. [Erros em APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api)

### E4-14. Revisar acessibilidade e uso no celular

Labels: `tipo:tarefa` `modulo:painel` `prioridade:baixa` · Estimativa: M · Dependências: E4-09, E4-10, E4-13

**Tarefa técnica:** atender ao RNF-09 e deixar o fluxo utilizável em tela pequena.

**Contexto:** é provável que muitas pessoas abram o link pelo celular.

**Critérios de aceite**
- [ ] O axe não aponta problema crítico ou sério em nenhuma tela.
- [ ] Iniciar, derrubar, religar e abrir uma casa funcionam só com teclado.
- [ ] O fluxo funciona a partir de 360 px, sem rolagem horizontal.
- [ ] As animações respeitam `prefers-reduced-motion`.
- [ ] O roteiro de verificação manual fica em `docs/`.

**Notas técnicas:** testar também com um leitor de tela, ao menos no fluxo principal.

**Fora de escopo:** aplicativo móvel e outros idiomas.

**Conceito de .NET:** compressão e cache dos arquivos do painel servidos pela API. [Static files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files)

---

## Etapa 5: Publicação

### E5-01. Preparar o Compose de produção com HTTPS

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: E4-01

**Tarefa técnica:** colocar o Caddy na frente da API e manter o resto na rede interna.

**Contexto:** a topologia está no [diagrama de implantação](arquitetura.md#h-implantação).

**Critérios de aceite**
- [ ] Só as portas 80 e 443 são publicadas pelo Compose de produção.
- [ ] O painel e o WebSocket do SignalR funcionam pelo proxy.
- [ ] A API enxerga o IP real do visitante e só aceita esse dado do proxy.
- [ ] Cada serviço tem limite de memória e reinício automático.
- [ ] O ambiente pode ser testado localmente, com certificado local.

**Notas técnicas:** configurar `ForwardedHeaders` com a rede do proxy. Confiar em qualquer origem permitiria burlar o limite por IP.

**Fora de escopo:** contratação da VPS (E5-02).

**Conceito de .NET:** ASP.NET Core atrás de proxy. [Proxy](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer) · [HTTPS no Caddy](https://caddyserver.com/docs/automatic-https)

### E5-02. Contratar e preparar a VPS

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: nenhuma

**Tarefa técnica:** ter uma máquina segura e um domínio apontando para ela.

**Contexto:** a referência é 2 vCPU e 4 GB. Provedor, custo mensal e domínio são decisões do mantenedor.

**Critérios de aceite**
- [ ] Provedor, plano, arquitetura e domínio estão registrados no [ADR 0012](adr/0012-vps-com-docker-compose.md).
- [ ] O acesso é só por chave SSH, sem login de root.
- [ ] O firewall permite apenas 22, 80 e 443.
- [ ] As atualizações automáticas de segurança estão ativas.
- [ ] Os passos para refazer a máquina estão em `docs/operacao.md`, sem segredos.

**Notas técnicas:** conferir preço, disponibilidade e localização na contratação. Portas publicadas pelo Docker podem ignorar regras do `ufw`: verificar de fora da máquina.

**Fora de escopo:** Terraform ou Ansible.

**Conceito de .NET:** imagens oficiais e arquiteturas suportadas. [Contêineres .NET](https://learn.microsoft.com/en-us/dotnet/core/containers/overview)

### E5-03. Verificar a saúde dos serviços

Labels: `tipo:tarefa` `modulo:infra` `prioridade:media` · Estimativa: P · Dependências: E2-10

**Tarefa técnica:** expor se a API está viva e pronta.

**Contexto:** o Compose e a implantação precisam saber quando o sistema pode receber tráfego.

**Critérios de aceite**
- [ ] `/saude/viva` responde enquanto o processo funciona.
- [ ] `/saude/pronta` falha se o banco ou o broker estiverem fora.
- [ ] As respostas não mostram endereços nem credenciais.
- [ ] O Compose usa as verificações.

**Notas técnicas:** a queda do broker não deve reiniciar a API, que já se reconecta sozinha.

**Fora de escopo:** monitoramento externo.

**Conceito de .NET:** health checks. [Health checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks)

### E5-04. Publicar imagens e implantar pelo GitHub Actions

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: G · Dependências: E5-01, E5-02, E5-03

**Tarefa técnica:** colocar uma versão no ar sem passos manuais na máquina.

**Contexto:** a implantação é acionada manualmente e interrompe as simulações por alguns segundos.

**Critérios de aceite**
- [ ] O fluxo compila, publica no GHCR e atualiza a VPS.
- [ ] As imagens são identificadas pelo commit e compiladas para a arquitetura da VPS.
- [ ] A implantação falha se a verificação de saúde não passar.
- [ ] Voltar à versão anterior exige só informar outra identificação.
- [ ] A chave de implantação fica nos segredos do GitHub e tem acesso restrito.

**Notas técnicas:** as migrações devem ser compatíveis com a versão anterior, para permitir o retorno.

**Fora de escopo:** implantação sem interrupção.

**Conceito de .NET:** publicação em contêiner e versão do aplicativo. [.NET em contêineres](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)

### E5-05. Revisar a segurança da demo pública

Labels: `tipo:tarefa` `modulo:infra` `prioridade:media` · Estimativa: M · Dependências: E4-12, E5-04

**Tarefa técnica:** confirmar o RNF-10 na máquina real.

**Contexto:** a demo aceita ações de qualquer pessoa, sem login.

**Critérios de aceite**
- [ ] Uma varredura externa mostra apenas as portas 22, 80 e 443.
- [ ] As permissões do broker impedem que o usuário do simulador publique ordens.
- [ ] As respostas têm política de conteúdo, `nosniff` e HSTS.
- [ ] O tamanho das requisições e das mensagens do hub é limitado.
- [ ] A verificação de segredos do GitHub está ativa, e o histórico não tem credenciais.
- [ ] Erros em produção não mostram detalhes internos.

**Notas técnicas:** repetir o teste do limite por IP através do proxy, com cabeçalho falsificado.

**Fora de escopo:** autenticação (v1.1) e teste de invasão completo.

**Conceito de .NET:** ambientes e tratamento de erros em produção. [Erros em APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api) · [Rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)

### E5-06. Instrumentar ingestão, despacho e painel

Labels: `tipo:tarefa` `modulo:infra` `prioridade:media` · Estimativa: M · Dependências: E2-09, E3-10, E4-03

**Tarefa técnica:** registrar as métricas exigidas pelos requisitos não funcionais.

**Contexto:** sem instrumentação, o teste de carga não explica onde está o gargalo.

**Critérios de aceite**
- [ ] Há contadores de medições recebidas, gravadas, repetidas, atrasadas e inválidas.
- [ ] Há histogramas do cálculo do despacho, da gravação de lotes e da idade da medição no retrato.
- [ ] O tamanho das filas e o número de simulações ativas são visíveis.
- [ ] Os valores podem ser lidos com `dotnet-counters` na VPS.
- [ ] Nenhuma métrica usa o identificador da casa como etiqueta.

**Notas técnicas:** usar `System.Diagnostics.Metrics` com `IMeterFactory`.

**Fora de escopo:** Prometheus e Grafana.

**Conceito de .NET:** métricas da plataforma. [Instrumentação](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation) · [dotnet-counters](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-counters)

### E5-07. Criar o gerador de carga

Labels: `tipo:teste` `modulo:infra` `prioridade:media` · Estimativa: G · Dependências: E4-08, E5-06

**Tarefa técnica:** reproduzir vários visitantes usando a demo.

**Contexto:** o simulador real gera as medições. Falta uma ferramenta que crie simulações, assista e derrube usinas.

**Critérios de aceite**
- [ ] Um programa em C# abre um número configurável de simulações, com espectadores conectados ao hub.
- [ ] Ele derruba e religa usinas em horários definidos.
- [ ] Ele registra tempo de reação e idade dos retratos, com p50, p95 e p99.
- [ ] O resultado sai em JSON, com data, commit e parâmetros.
- [ ] Um teste curto roda localmente.

**Notas técnicas:** usar o cliente .NET do SignalR. O limite por IP precisa ser ajustado pela configuração no ambiente de teste.

**Fora de escopo:** 10 mil casas (v2.0).

**Conceito de .NET:** cliente SignalR em C# e tarefas concorrentes. [Cliente .NET](https://learn.microsoft.com/en-us/aspnet/core/signalr/dotnet-client) · [Programação assíncrona](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)

### E5-08. Executar o teste de carga e registrar os resultados

Labels: `tipo:teste` `modulo:infra` `prioridade:media` · Estimativa: G · Dependências: E5-05, E5-07

**Tarefa técnica:** medir a v1.0 na VPS e preencher os campos "a medir".

**Contexto:** esses números também serão a linha de base da v2.0.

**Critérios de aceite**
- [ ] O cenário do RNF-03 roda por 15 minutos na VPS, com o gerador em outra máquina.
- [ ] O teste é repetido 3 vezes, e a variação é informada.
- [ ] `docs/desempenho.md` descreve máquina, commit, comandos, resultados e limitações.
- [ ] Todos os RNF têm resultado em [requisitos.md](requisitos.md), inclusive os que não atingiram a meta.
- [ ] Cada meta não atingida gera uma issue ou uma justificativa.
- [ ] O limite de 10 simulações é mantido ou revisto com base no resultado.

**Notas técnicas:** a banda e a distância entre gerador e VPS afetam a latência: registrar as duas.

**Fora de escopo:** otimizações maiores.

**Conceito de .NET:** diagnóstico em execução. [dotnet-counters](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-counters)

### E5-09. Escrever o README do projeto

Labels: `tipo:docs` `modulo:infra` `prioridade:alta` · Estimativa: M · Dependências: E5-08

**História:** como pessoa que avalia o portfólio, quero entender o projeto em poucos minutos para decidir se vale ver o código.

**Contexto:** para muita gente, o README será o único contato com o projeto.

**Critérios de aceite**
- [ ] O início explica o que é, mostra uma imagem e traz o link da demo.
- [ ] Há instruções para rodar localmente, testadas em um clone limpo.
- [ ] Os números citam máquina, data e método, com link para `docs/desempenho.md`.
- [ ] As limitações estão descritas: casas simuladas, tempo acelerado e frequência didática, com parâmetros ajustados.
- [ ] Há links para arquitetura, ADRs e roadmap.
- [ ] Os ADRs mostram a situação atual de cada decisão.

**Notas técnicas:** não descrever funcionalidades de versões futuras como se existissem.

**Fora de escopo:** versão em inglês.

**Conceito de .NET:** consolidar os comandos `dotnet` usados no projeto. [GitHub Actions e .NET](https://learn.microsoft.com/en-us/dotnet/devops/github-actions-overview)

### E5-10. Gravar o vídeo da demo

Labels: `tipo:docs` `modulo:painel` `prioridade:media` · Estimativa: M · Dependências: E4-14, E5-05

**História:** como pessoa que avalia o portfólio, quero ver a demo funcionando sem precisar abri-la.

**Contexto:** o vídeo também mostra o projeto caso a VPS esteja fora do ar.

**Critérios de aceite**
- [ ] O vídeo tem até 90 segundos e mostra queda, reação e recuperação na demo pública.
- [ ] Ele tem legendas em português e pode ser entendido sem som.
- [ ] Ele informa que as casas são simuladas e o tempo é acelerado.
- [ ] O README tem o link e uma imagem de prévia.

**Notas técnicas:** gravar sem cortes a sequência da queda, para não esconder o tempo de reação.

**Fora de escopo:** explicação do código.

**Conceito de .NET:** nenhum novo. Usar a gravação para revisar o caminho da ordem pelo sistema. [SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction)

### E5-11. Publicar a versão 1.0

Labels: `tipo:tarefa` `modulo:infra` `prioridade:alta` · Estimativa: P · Dependências: E5-09, E5-10

**Tarefa técnica:** conferir os critérios de pronto e marcar a versão.

**Contexto:** a v1.0 termina quando todos os critérios do [roadmap](roadmap.md) forem atendidos.

**Critérios de aceite**
- [ ] Todos os critérios das cinco etapas estão marcados ou têm exceção justificada.
- [ ] A versão implantada na VPS é a mesma da tag `v1.0.0`.
- [ ] A release no GitHub resume o que foi entregue e o que ficou de fora.
- [ ] Uma pessoa de fora usou a demo sem ajuda, e o retorno foi registrado.

**Notas técnicas:** criar a tag só depois da verificação na demo pública.

**Fora de escopo:** início da v1.1.

**Conceito de .NET:** política de suporte, para planejar as atualizações. [Suporte do .NET](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)

---

## Versões futuras

### EP-11. Adicionar login e perfis (v1.1)

Labels: `tipo:epico` `modulo:infra` `prioridade:media` · Dependências: E5-11

Identity e JWT, com perfis operador e visitante. O operador acompanha todas as simulações; o visitante continua usando a demo sem cadastro. O isolamento por simulação já existe desde a v1.0.

### EP-12. Mostrar as casas em um mapa ao vivo (v1.2)

Labels: `tipo:epico` `modulo:painel` `prioridade:media` · Dependências: E5-11

Mapa com Leaflet, em posições fictícias, com o estado de cada casa ao vivo e uma alternativa acessível.

### EP-20. Levar as baterias para o Orleans (v2.0)

Labels: `tipo:epico` `modulo:despacho` `prioridade:baixa` · Dependências: E5-11

Cada bateria vira um grain, com 10 mil casas. O mesmo teste de carga roda na v1.x e na v2.0, e a comparação é publicada seja qual for o resultado.

### EP-21. Estimar a geração solar pela previsão do tempo (v2.1)

Labels: `tipo:epico` `modulo:ingestao` `prioridade:baixa` · Dependências: E5-11

Uso de uma fonte externa de previsão, com cache e funcionamento garantido quando ela falhar. O erro da estimativa é medido e publicado.

### EP-22. Usar o preço da energia no despacho (v2.2)

Labels: `tipo:epico` `modulo:despacho` `prioridade:baixa` · Dependências: E5-11

Carregar na hora barata e descarregar na cara, sem abrir mão do piso de 20%. A economia é comparada a um cenário sem a regra.

### EP-30. Avaliar a separação em microsserviços (v3.0)

Labels: `tipo:epico` `modulo:infra` `prioridade:baixa` · Dependências: EP-20

Separação com RabbitMQ somente se um teste de carga justificar. Caso contrário, a entrega é um ADR que explica por que o monólito foi mantido.
