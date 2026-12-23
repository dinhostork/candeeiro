# Requisitos da v1.0

## Termos

| Termo | Significado |
|---|---|
| Simulação | Cenário isolado de um visitante, com suas casas, sua usina e seu relógio |
| Usina | Fonte convencional simulada que atende o consumo das casas até cair |
| Medição | Leitura enviada por uma casa: consumo, geração solar, carga e potência da bateria |
| Carga | Energia armazenada, em % da capacidade da bateria |
| Frequência simulada | Indicador didático, em Hz, calculado a partir da falta restante ([ADR 0011](adr/0011-balanco-em-kw-e-frequencia-simulada.md)) |
| Falta | Potência, em kW, que o consumo exige além do que a geração solar e a usina entregam |
| Ordem | Potência de descarga pedida a uma bateria, com prazo de validade |
| Percentual atendido | Parte do consumo coberta por solar, usina e baterias |

## Requisitos funcionais

### Simulação

| ID | Requisito |
|---|---|
| RF-01 | Ao abrir a demo, o visitante recebe uma simulação própria com 100 casas, sem cadastro. |
| RF-02 | Ações em uma simulação não alteram nem revelam dados de outra. |
| RF-03 | O relógio da simulação é acelerado: 1 segundo real equivale a 1 minuto simulado. |
| RF-04 | A simulação é encerrada, e seus dados apagados, após 2 minutos sem espectador ou 30 minutos de duração total. |
| RF-05 | Quando o limite de simulações simultâneas é atingido, o visitante vê uma mensagem clara. As simulações em andamento não são afetadas. |
| RF-06 | O visitante pode reiniciar: a simulação atual termina e outra começa. |

### Casas e baterias

| ID | Requisito |
|---|---|
| RF-07 | A API lista, detalha, cadastra, altera e remove casas e suas baterias dentro de uma simulação, com no máximo 100 casas. |
| RF-08 | Cada casa tem uma bateria com capacidade (kWh), potência máxima (kW) e carga inicial (%). |
| RF-09 | O simulador envia, por MQTT, consumo, geração e carga de cada casa a cada 2 segundos. |
| RF-10 | Uma bateria sem ordem válida recarrega somente com a sobra solar da própria casa. |

### Despacho

| ID | Requisito |
|---|---|
| RF-11 | O visitante pode derrubar e religar a usina. |
| RF-12 | Quando há falta, as baterias mais cheias são acionadas primeiro, até cobrir a falta. A carga é comparada em faixas de 5 pontos percentuais; dentro da mesma faixa, quem já está descarregando continua. |
| RF-13 | Nenhuma ordem passa da potência máxima da bateria. |
| RF-14 | Nenhuma ordem pode levar a bateria a menos de 20% de carga. |
| RF-15 | Se as baterias não bastarem, o sistema entrega o máximo possível e mostra a falta restante. |
| RF-16 | Quando a usina volta, as ordens de descarga são encerradas. |
| RF-17 | Uma ordem não renovada vence em 5 segundos, e a bateria para de descarregar sozinha. |

### Falhas

| ID | Requisito |
|---|---|
| RF-18 | Medição repetida não gera novo registro nem altera o estado da casa. |
| RF-19 | Medição mais antiga que a última aplicada, ou com mais de 10 segundos, vai para o histórico marcada como atrasada e não altera o estado nem o despacho. |
| RF-20 | Casa sem medição válida há mais de 10 segundos fica "sem sinal", sai do balanço e do despacho, e as outras baterias cobrem sua parte no ciclo seguinte. |
| RF-21 | Casa que volta a enviar medições retorna ao balanço e ao despacho sem ação manual. |

### Painel

| ID | Requisito |
|---|---|
| RF-22 | O painel mostra, ao vivo, consumo, solar, usina, baterias, falta e percentual atendido. |
| RF-23 | O painel mostra cada bateria com sua carga e seu estado. |
| RF-24 | O painel mostra um gráfico da simulação com a queda e a recuperação. |
| RF-25 | O visitante pode ver os detalhes e as medições recentes de uma casa. |
| RF-26 | Se a conexão cair, o painel avisa, reconecta sozinho e volta ao estado atual. |
| RF-27 | O painel mostra a frequência da rede, que parte de 60 Hz, cai enquanto há falta e se recupera quando ela é coberta. O valor é identificado como simulado. |

## Parâmetros do cenário

São escolhas de projeto, não resultados de desempenho. Um rascunho fora do repositório indicou que, com eles, a queda aciona cerca de 80 baterias e elas sustentam a rede por pouco mais de 100 segundos reais. Os testes da etapa 3 devem confirmar isso no sistema.

| Parâmetro | Valor |
|---|---|
| Hora simulada inicial | 18h, com pouca geração solar e consumo perto do pico |
| Consumo médio às 18h | 3,5 kW por casa |
| Capacidade da bateria | 8 a 14 kWh |
| Potência máxima | 35% a 45% da capacidade por hora (cerca de 2,8 a 6,3 kW) |
| Carga inicial | 70% a 100% |
| Capacidade da usina | 500 kW |
| Frequência nominal | 60 Hz |
| Inércia e amortecimento da frequência | 30 s e 3 s |

A regra aciona só as baterias necessárias. Por isso, o texto da demo deve dizer que 100 casas são coordenadas, e não que as 100 descarregam ao mesmo tempo.

## Requisitos não funcionais

"VPS" é a máquina da demo pública. Todas as medições são feitas nela, salvo indicação em contrário.

| ID | Meta | Como medir | Resultado |
|---|---|---|---|
| RNF-01 Reação | Do pedido de queda até 99% do consumo atendido: até 5 s em p95 | 30 quedas, com horário do pedido e do primeiro balanço que atende à meta | a medir |
| RNF-02 Atualização | Da medição até a chegada ao cliente do painel: até 2 s em p95 | Horário da medição comparado ao recebimento, com relógios sincronizados | a medir |
| RNF-03 Capacidade | 10 simulações simultâneas (1.000 casas, cerca de 500 medições/s) por 15 min sem perder medições | Medições únicas publicadas comparadas às gravadas | a medir |
| RNF-04 Recursos | Sob a carga do RNF-03: CPU até 70% e memória total até 3 GB | `docker stats` e métricas da VPS | a medir |
| RNF-05 Cálculo | Decisão de despacho para 100 baterias: até 10 ms em p99 | Métrica da aplicação | a medir |
| RNF-06 Piso | Nenhuma medição abaixo de 20%, com tolerância de 0,1 ponto percentual | Consulta às medições do teste de carga | a medir |
| RNF-07 Recuperação | Após reiniciar o broker ou a API, medições voltam a ser aplicadas em até 30 s | Reinício manual de cada contêiner | a medir |
| RNF-08 Carregamento | Largest Contentful Paint até 2,5 s no perfil móvel | Lighthouse, mediana de 5 execuções | a medir |
| RNF-09 Acessibilidade | Nenhum problema crítico ou sério no axe; fluxo principal completo por teclado; estado nunca indicado só por cor | axe e roteiro manual | a medir |
| RNF-10 Segurança | Só as portas 22, 80 e 443 expostas; nenhum segredo no repositório; criação de simulação limitada a 5 por minuto por IP | Varredura externa, verificação de segredos do GitHub e teste automatizado | a medir |
| RNF-11 Testes | Cada requisito de RF-11 a RF-21, e o cálculo do RF-27, coberto por teste automatizado | Tabela de rastreio no fim da etapa 3 | a medir |
| RNF-12 CI | Compilação, testes e verificação de formato em até 10 min por PR | Duração no GitHub Actions | a medir |
| RNF-13 Dados | Dados de simulação encerrada apagados em até 5 min | Teste de integração e consulta na VPS | a medir |
