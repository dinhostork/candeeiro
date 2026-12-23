---
status: aceita
data: 2026-12-23
---

# 0009. Regra e ciclo de despacho

## Contexto

Quando falta energia, as baterias mais cheias descarregam primeiro, dentro da potência máxima de cada uma e sem passar de 20% de carga. É preciso definir quando a conta é refeita e o que acontece se uma ordem se perder.

## Alternativas

1. **Decidir uma vez, na queda.** Simples, mas ignora baterias que esvaziam, casas que somem e consumo que muda.
2. **Refazer a conta em ciclos, pela carga exata.** Corrige erros sozinho. Quem descarrega fica menos cheia que a vizinha e perde a vez no ciclo seguinte, então há muitas trocas.
3. **Refazer a conta em ciclos, com faixas de carga.** Mantém a prioridade das mais cheias e troca menos, com uma pequena tolerância na ordem.
4. **Dividir a falta por todas, em proporção à carga.** Distribui o uso e evita trocas, mas é outra regra.
5. **Otimização matemática.** Sem ganho visível para um cenário com um só objetivo.

## Decisão

Alternativa 3. Ciclo de 1 segundo por simulação, antecipado quando a usina cai ou volta. A escolha é uma função pura:

1. `falta = max(0, consumo - solar - capacidade disponível da usina)`, só com casas com sinal.
2. Ordena as baterias por faixa de carga de 5 pontos percentuais, da mais cheia para a menos cheia. Dentro da faixa, vêm primeiro as que já estão descarregando, depois as de maior carga. O identificador desempata.
3. Para cada bateria, `limite = min(potência máxima, energia acima de 20% ÷ horizonte)`.
4. Pede a cada uma o menor valor entre o limite e a falta restante, até zerar a falta.
5. Devolve as ordens e a falta que sobrou.

O horizonte é a idade da medição somada à validade da ordem, convertido para tempo simulado. Assim, se nenhuma mensagem nova chegar, a ordem vence antes de consumir a energia que havia acima do piso. A proteção local da bateria ([ADR 0008](0008-simulador-em-processo-separado.md)) cobre a diferença que sobra quando a potência muda entre uma medição e outra.

A ordem vale 5 segundos. Ela é publicada quando muda mais de 0,1 kW ou faltam 3 segundos ou menos para vencer. Durante a falta, baterias não escolhidas recebem 0 kW, para não recarregarem.

## Consequências

- Uma casa que some é compensada no ciclo seguinte à detecção.
- Perto do piso, a potência permitida cai aos poucos, em vez de cortar de uma vez.
- A mesma entrada sempre gera a mesma saída. O conjunto que já está descarregando faz parte da entrada.
- Uma bateria com 81% pode continuar no lugar de outra com 84%, porque as duas estão na faixa de 80% a 85%.

As faixas foram escolhidas a partir de um rascunho da regra, sem rede nem banco, com três cenários sorteados. Ele indica ordem de grandeza, não desempenho do sistema:

| Ordenação | Baterias que ligam ou desligam por ciclo | Tempo sustentando a rede |
|---|---|---|
| Carga exata | 23 a 28 | 105 a 112 s |
| Faixas de 5 pontos | 2,5 a 3,1 | 104 a 111 s |
