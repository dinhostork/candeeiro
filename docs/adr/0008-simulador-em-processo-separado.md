---
status: aceita
data: 2026-12-23
---

# 0008. Simulador em processo separado, com relógio acelerado

## Contexto

O projeto não tem equipamentos reais. O simulador precisa se comportar como um conjunto de casas de verdade: enviar medições, receber ordens e falhar. Uma bateria residencial leva horas para descarregar, tempo demais para uma demo.

## Alternativas

1. **Simulação dentro da API.** Menos um processo, mas as falhas de comunicação deixariam de ser reais.
2. **Simulador que só envia medições.** Mais simples. As ordens não teriam efeito, e o painel mostraria uma descarga inventada pela API.
3. **Simulador que envia medições e obedece a ordens.** O efeito do despacho volta pelas medições.
4. **Tempo real, com baterias pequenas.** Evita acelerar o relógio, mas usa valores que não existem numa casa.

## Decisão

Um .NET Worker separado, que se comunica somente por MQTT e obedece às ordens. O relógio é acelerado em 60 vezes: 1 segundo real equivale a 1 minuto simulado.

- A API publica a configuração de cada simulação em uma mensagem retida. O simulador não acessa a API nem o banco.
- A carga da bateria só existe no simulador. A API a conhece pelas medições.
- Cada bateria simulada protege o próprio piso de 20%, além da proteção feita no despacho.
- Atrasos, prazos e validade usam tempo real. Só energia e hora do dia usam tempo simulado.
- A usina é um estado do módulo Despacho, porque não envia medições na v1.0.

## Consequências

- O painel mostra o efeito medido, com o atraso real de ida e volta.
- Reiniciar o simulador devolve as baterias à carga inicial.
- O fator de tempo entra no cálculo do piso. Trocar tempo real por simulado é um erro provável e precisa de teste.
- O painel precisa informar que o tempo está acelerado.
