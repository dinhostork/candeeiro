---
status: aceita
data: 2026-12-23
---

# 0003. Mosquitto como broker MQTT

## Contexto

Casas simuladas enviam medições e recebem ordens por MQTT. A v1.0 precisa de QoS 1, mensagens retidas, usuário e senha, permissão por tópico e baixo uso de memória. A carga prevista é de cerca de 500 medições por segundo, a medir.

## Alternativas

1. **Mosquitto.** Pequeno, com configuração em um arquivo. Não tem painel de administração nem cluster na edição aberta.
2. **EMQX.** Traz painel, regras e cluster, com mais recursos e mais configuração do que a demo exige.
3. **RabbitMQ com plugin MQTT.** É conhecido pelo mantenedor e volta à pauta na v3.0. Hoje traria um segundo modelo de mensagens sem uso.
4. **Broker embutido com MQTTnet.** Elimina um contêiner, mas junta broker e API: reiniciar a API derrubaria as casas, e o caso de reconexão deixaria de ser realista.

## Decisão

Mosquitto 2, na rede interna do Compose. A API e o simulador usam MQTTnet 5, com usuários diferentes e permissão restrita aos tópicos de cada um.

## Consequências

- O broker roda igual na máquina local, no CI e na VPS.
- QoS 1 permite entrega repetida. O sistema já precisa tratar isso ([ADR 0010](0010-falhas-de-medicao.md)).
- O broker é um ponto único de falha, aceitável na demo.
- Trocar de broker deve afetar só a configuração, porque o código usa apenas recursos padrão do MQTT.
