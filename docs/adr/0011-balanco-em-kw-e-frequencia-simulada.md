---
status: aceita
data: 2026-12-23
---

# 0011. Balanço em kW e frequência simulada

## Contexto

A demo precisa mostrar que as baterias "seguraram a rede". Em uma rede real, a falta de geração aparece na frequência, que no Brasil é de 60 Hz: ela cai enquanto falta potência e volta quando o equilíbrio é refeito.

Há um limite físico a respeitar na explicação. Em uma rede isolada, perder toda a geração derrubaria a frequência em frações de segundo, antes de um ciclo de despacho de 1 segundo reagir. Um modelo fiel mostraria só o colapso.

## Alternativas

1. **Só balanço em kW.** Todo número vem das medições, mas o efeito da queda fica menos evidente.
2. **Balanço e frequência com modelo simplificado.** Uma equação conhecida, com parâmetros escolhidos para que a queda seja visível e recuperável.
3. **Modelo elétrico detalhado.** Exige geradores, reguladores e proteção, muito além do objetivo.
4. **Frequência decorativa.** Um número sem modelo por trás seria enganoso.

## Decisão

A v1.0 mostra o balanço em kW, que decide o despacho, e uma frequência simulada, que só ilustra o efeito.

O modelo é a equação de oscilação linearizada para uma rede agregada, com um termo de amortecimento:

```
p     = falta restante ÷ consumo              (de 0 a 1)
df/dt = -(f0 ÷ 2H) × p - (f - f0) ÷ T

f0 = 60 Hz    H = 30 s    T = 3 s
```

Como `p` só muda a cada ciclo, o cálculo usa a solução exata para o intervalo `dt`:

```
alvo   = f0 - (f0 × T ÷ 2H) × p               (60 - 3p)
f nova = alvo + (f - alvo) × e^(-dt ÷ T)
```

- `H` é a inércia. O valor de 30 s foi aumentado de propósito, bem acima do de uma usina real, para que a queda dure alguns segundos na tela.
- `T` reúne amortecimento e resposta da carga.
- Com esses valores, a frequência fica entre 57 e 60 Hz.
- O cálculo usa tempo real, não o tempo acelerado da simulação.
- É uma função pura do módulo Despacho. Não influencia a escolha das baterias.

## Consequências

- A tela mostra a queda e a recuperação de forma direta, e a conta pode ser conferida.
- O painel e o README devem identificar o valor como simulado e didático. Ele não prevê o comportamento de uma rede real.
- Os textos não devem afirmar que o sistema controla a frequência. O despacho reage à falta de potência.
- Frequência acima de 60 Hz, por sobra de geração, não é representada.
- Tensão, perdas, proteção e desligamento automático de carga ficam fora do modelo.
