---
status: aceita
data: 2026-12-23
---

# 0007. Simulação isolada por visitante, sem login

## Contexto

A demo é pública e sem cadastro. Se todos dividissem a mesma simulação, o clique de uma pessoa mudaria a tela das outras. O plano inicial previa o isolamento para a v1.1, junto com o login.

## Alternativas

1. **Simulação única e compartilhada.** Custo baixo e fixo. Visitantes simultâneos interferem uns nos outros.
2. **Simulação isolada por visitante.** Cada um controla o próprio cenário. O custo cresce com o número de visitantes e exige limite e limpeza.
3. **Simulação inteira no navegador.** Isola sem custo no servidor, mas elimina MQTT, API e despacho, que são o objetivo do projeto.

## Decisão

Uma simulação por visitante, já na v1.0.

- `simulacao_id` faz parte do modelo, dos tópicos MQTT e das rotas desde a etapa 1.
- O identificador é um UUID aleatório e aparece no endereço da página. Quem o conhece pode ver e controlar a simulação. Não há dado pessoal nela.
- Limites iniciais: 10 simulações simultâneas, 5 criações por minuto por IP, 2 minutos sem espectador e 30 minutos de duração total.
- Ao encerrar, os dados são apagados.

## Consequências

- Compartilhar o endereço permite que outra pessoa acompanhe a mesma simulação.
- O UUID identifica a simulação, mas não substitui autenticação. A v1.1 trata de contas e permissões.
- O décimo primeiro visitante simultâneo vê um aviso de demo cheia. O limite será revisto após o teste de carga.
- A carga máxima da demo é conhecida: 1.000 casas.
