# Arquitetura da v1.0

O Candeeiro é um monólito modular em ASP.NET Core. O simulador roda em outro processo e conversa com ele somente por MQTT. As decisões e alternativas estão nos [ADRs](adr/README.md).

## a) Contexto (C4 nível 1)

```mermaid
flowchart TB
    visitante["<b>Visitante</b><br/>[Pessoa]<br/>Usa a demo sem cadastro"]
    mantenedor["<b>Mantenedor</b><br/>[Pessoa]<br/>Publica e acompanha o sistema"]
    candeeiro["<b>Candeeiro</b><br/>[Sistema]<br/>Coordena casas com bateria<br/>como uma usina só"]
    github["<b>GitHub</b><br/>[Sistema externo]<br/>Código, CI e imagens"]

    visitante -->|"Derruba e religa a usina,<br/>acompanha a rede [HTTPS]"| candeeiro
    mantenedor -->|"Envia código"| github
    github -->|"Implanta novas versões [SSH]"| candeeiro
```

Não há equipamento real nem serviço externo de energia. Casas e usina são simuladas.

## b) Contêineres (C4 nível 2)

```mermaid
flowchart TB
    visitante["<b>Visitante</b><br/>[Pessoa]"]

    subgraph candeeiro["Candeeiro"]
        caddy["<b>Proxy</b><br/>[Caddy]<br/>HTTPS e encaminhamento"]
        painel["<b>Painel web</b><br/>[React, TypeScript]<br/>Roda no navegador"]
        api["<b>API</b><br/>[ASP.NET Core, .NET 10]<br/>Ingestão, Despacho e Painel"]
        simulador["<b>Simulador</b><br/>[.NET Worker]<br/>Casas, baterias e relógio acelerado"]
        broker["<b>Broker</b><br/>[Mosquitto]<br/>Mensagens MQTT"]
        banco[("<b>Banco</b><br/>[PostgreSQL]<br/>Simulações, medições e ordens")]
    end

    visitante -->|"Usa"| painel
    painel -->|"REST e SignalR [HTTPS]"| caddy
    caddy -->|"HTTP e WebSocket"| api
    api -->|"EF Core e SQL"| banco
    simulador -->|"Publica medições [MQTT]"| broker
    broker -->|"Entrega configurações e ordens [MQTT]"| simulador
    broker -->|"Entrega medições [MQTT]"| api
    api -->|"Publica configurações e ordens [MQTT]"| broker
```

A API também serve os arquivos estáticos do painel, então tudo fica na mesma origem e não é preciso configurar CORS.

### Tópicos MQTT

| Tópico | Sentido | QoS | Retida | Conteúdo |
|---|---|---|---|---|
| `candeeiro/v1/{simulacaoId}/configuracao` | API → simulador | 1 | Sim | Casas, baterias e relógio. Conteúdo vazio encerra a simulação |
| `candeeiro/v1/{simulacaoId}/casas/{casaId}/medicao` | Simulador → API | 1 | Não | `medidaEm`, `consumoKw`, `solarKw`, `cargaPercentual`, `potenciaBateriaKw` |
| `candeeiro/v1/{simulacaoId}/casas/{casaId}/ordem` | API → simulador | 1 | Não | `potenciaKw`, `validaAte` |

`potenciaBateriaKw` é positiva na descarga e negativa na recarga. Uma ordem de 0 kW é válida: ela impede a recarga enquanto falta energia na rede.

## c) Módulos do monólito

```mermaid
flowchart TB
    subgraph api["Candeeiro.Api (hospedeiro)"]
        direction TB
        painel["<b>Painel</b><br/>Hub SignalR, retrato periódico<br/>e presença de espectadores"]
        despacho["<b>Despacho</b><br/>Estado da usina, balanço, frequência,<br/>escolha das baterias e ordens"]
        ingestao["<b>Ingestão</b><br/>Simulações, casas, baterias,<br/>medições e estado atual"]
    end
    contratos["<b>Candeeiro.Contratos</b><br/>Tópicos e mensagens MQTT"]
    simulador["<b>Candeeiro.Simulador</b><br/>(processo separado)"]
    esquemaIngestao[("esquema ingestao")]
    esquemaDespacho[("esquema despacho")]

    painel -->|"lê o balanço"| despacho
    painel -->|"lê as casas e informa presença"| ingestao
    despacho -->|"lê o estado das casas"| ingestao
    ingestao --> esquemaIngestao
    despacho --> esquemaDespacho
    ingestao --> contratos
    despacho --> contratos
    simulador --> contratos
```

Regras entre módulos:

- As dependências seguem só o sentido das setas. As referências entre projetos impedem ciclos na compilação.
- Um módulo expõe interfaces públicas pequenas; o resto é `internal`.
- Cada módulo lê e grava somente o próprio esquema do banco.
- O cálculo do despacho é uma função pura: não acessa banco, MQTT nem relógio.

## d) Sequência: medição do simulador ao painel

```mermaid
sequenceDiagram
    autonumber
    participant S as Simulador
    participant B as Mosquitto
    participant I as Ingestão
    participant P as PostgreSQL
    participant D as Despacho
    participant H as Painel (hub)
    participant N as Navegador

    loop A cada 2 s, por casa
        S->>B: publica medição (QoS 1)
        B->>I: entrega medição
        alt repetida
            I->>I: descarta e conta
        else atrasada
            I->>I: marca como atrasada, sem alterar o estado
            I-)P: põe na fila de gravação
        else válida
            I->>I: atualiza o estado atual em memória
            I-)P: põe na fila de gravação
        end
        I-->>B: confirma o recebimento
    end

    Note over I,P: A fila é gravada em lotes,<br/>a cada 500 ms ou 500 medições

    loop A cada 1 s, por simulação
        D->>I: lê o estado das casas
        D->>D: calcula o balanço e a frequência
        H->>D: lê o último balanço
        H->>I: lê o estado das casas
        H-)N: envia o retrato ao grupo da simulação
    end
```

## e) Sequência: queda da usina, despacho e recuperação

```mermaid
sequenceDiagram
    autonumber
    actor V as Visitante
    participant N as Navegador
    participant D as Despacho
    participant I as Ingestão
    participant B as Mosquitto
    participant S as Simulador

    V->>N: clica em "derrubar usina"
    N->>D: POST /api/simulacoes/{id}/usina/queda
    D->>D: registra a queda e antecipa o ciclo
    D-->>N: 200 OK

    loop Enquanto a usina está fora
        D->>I: lê casas com sinal
        D->>D: falta = consumo - solar
        D->>D: escolhe a partir da faixa mais cheia,<br/>respeitando potência e piso de 20%
        D->>B: publica ordens novas, alteradas ou perto de vencer
        B->>S: entrega ordens
        S->>S: descarrega ou segura a recarga
        S->>B: publica medições com a nova potência
        B->>I: entrega medições
        D-)N: balanço e frequência atualizados, pelo hub
        opt baterias não bastam
            D-)N: falta restante e percentual atendido
        end
    end

    V->>N: clica em "religar usina"
    N->>D: POST /api/simulacoes/{id}/usina/retorno
    D->>D: registra o retorno
    D->>B: para de renovar as ordens e publica 0 kW com vencimento imediato
    B->>S: entrega o encerramento
    S->>S: baterias voltam à espera
    Note over S: Se o encerramento se perder,<br/>a ordem vence em até 5 s
    S->>B: publica medições sem descarga
    B->>I: entrega medições
    D-)N: usina atende todo o consumo e a frequência volta a 60 Hz
```

## f) Modelo entidade-relacionamento

```mermaid
erDiagram
    SIMULACAO ||--o{ CASA : tem
    CASA ||--|| BATERIA : tem
    CASA ||--o{ MEDICAO : envia
    SIMULACAO ||--o{ EVENTO_USINA : registra
    SIMULACAO ||--o{ BALANCO : acumula
    CASA ||--o{ ORDEM : recebe

    SIMULACAO {
        uuid id PK "aleatório, não sequencial"
        timestamptz criada_em
        timestamptz expira_em
        timestamptz encerrada_em "nulo se ativa"
        int semente
        int fator_tempo "60"
        time hora_simulada_inicial
        numeric capacidade_usina_kw
    }
    CASA {
        uuid id PK
        uuid simulacao_id FK
        text nome
        numeric consumo_medio_kw
        numeric solar_pico_kw
    }
    BATERIA {
        uuid casa_id PK, FK
        numeric capacidade_kwh
        numeric potencia_maxima_kw
        numeric carga_inicial_percentual
    }
    MEDICAO {
        uuid casa_id PK, FK
        timestamptz medida_em PK
        timestamptz recebida_em
        numeric consumo_kw
        numeric solar_kw
        numeric carga_percentual
        numeric potencia_bateria_kw "positiva descarrega"
        boolean atrasada
    }
    EVENTO_USINA {
        bigint id PK
        uuid simulacao_id
        text tipo "queda ou retorno"
        timestamptz ocorrido_em
    }
    BALANCO {
        uuid simulacao_id PK
        timestamptz instante PK
        numeric consumo_kw
        numeric solar_kw
        numeric usina_kw
        numeric baterias_kw
        numeric falta_kw
        numeric frequencia_hz "simulada"
        int casas_sem_sinal
    }
    ORDEM {
        bigint id PK
        uuid simulacao_id
        uuid casa_id
        numeric potencia_kw
        timestamptz emitida_em
        timestamptz valida_ate
    }
```

`SIMULACAO`, `CASA`, `BATERIA` e `MEDICAO` ficam no esquema `ingestao`. `EVENTO_USINA`, `BALANCO` e `ORDEM` ficam em `despacho`, sem chave estrangeira entre esquemas: a ligação é lógica, e cada módulo apaga os próprios dados quando a simulação termina. `ORDEM` guarda só mudanças de potência, não renovações.

## g) Estados da bateria

```mermaid
stateDiagram-v2
    state "Em espera" as Espera
    state "Recarregando" as Recarga
    state "Descarregando" as Descarga
    state "No piso (20%)" as Piso
    state "Sem sinal" as SemSinal

    [*] --> SemSinal : simulação criada
    SemSinal --> Espera : primeira medição válida
    Espera --> Recarga : sobra solar e nenhuma ordem válida
    Recarga --> Espera : carga em 100%, fim da sobra ou ordem de 0 kW
    Espera --> Descarga : ordem acima de 0 kW
    Recarga --> Descarga : ordem acima de 0 kW
    Descarga --> Espera : ordem de 0 kW ou vencida
    Descarga --> Piso : carga chega a 20%
    Piso --> Recarga : sobra solar e nenhuma ordem válida
    Espera --> SemSinal : 10 s sem medição válida
    Recarga --> SemSinal : 10 s sem medição válida
    Descarga --> SemSinal : 10 s sem medição válida
    Piso --> SemSinal : 10 s sem medição válida
```

O estado é calculado a partir da última medição e da idade dela; não é gravado no banco. Depois de "sem sinal", a primeira medição válida leva ao estado que ela descreve. O diagrama mostra só a volta para "em espera".

## h) Implantação

```mermaid
flowchart TB
    navegador["Navegador do visitante"]

    subgraph gh["GitHub"]
        actions["GitHub Actions"]
        ghcr["GHCR<br/>(imagens)"]
    end

    subgraph vps["VPS pequena, Linux"]
        subgraph publica["Rede pública do Compose"]
            caddy["caddy<br/>portas 80 e 443"]
        end
        subgraph interna["Rede interna do Compose"]
            api["api<br/>.NET 10 e painel estático"]
            simulador["simulador<br/>.NET 10"]
            mosquitto["mosquitto<br/>1883, só interna"]
            postgres[("postgres<br/>5432, só interna")]
        end
        volumes[/"Volumes: dados do PostgreSQL<br/>e certificados do Caddy"/]
    end

    navegador -->|"HTTPS e WebSocket"| caddy
    caddy --> api
    api --> postgres
    api <--> mosquitto
    simulador <--> mosquitto
    postgres --- volumes
    caddy --- volumes
    actions -->|"envia imagens"| ghcr
    actions -->|"SSH: atualiza o Compose"| vps
    ghcr -->|"baixa imagens"| vps
```

A demo usa uma só instância da API. O estado atual das casas fica em memória, então uma segunda instância exigiria outra solução; esse é um dos temas da v2.0.

## Como as falhas são tratadas

| Falha | Como é percebida | O que acontece |
|---|---|---|
| Medição repetida | Mesma casa e mesmo `medidaEm` | Descartada; a chave primária garante isso também no banco |
| Medição atrasada | Mais antiga que a última aplicada, ou com mais de 10 s | Vai para o histórico, sem afetar estado ou despacho |
| Casa que some | 10 s sem medição válida | Sai do balanço e do despacho; a ordem dela vence em até 5 s |
| API reiniciada | Conexão com o broker cai | Lê simulações ativas do banco e refaz o estado com as próximas medições |
| Simulador reiniciado | Medições param | Recebe as configurações retidas e recomeça da carga inicial |
| Broker reiniciado | Conexão cai nos dois lados | Ambos reconectam; a API publica as configurações outra vez |
