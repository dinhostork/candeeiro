#!/bin/sh
# Gera o arquivo de senhas a partir das variáveis de ambiente e inicia o broker.
# Os arquivos são copiados para que só o usuário do broker possa lê-los.
set -eu

umask 077
rm -f /mosquitto/senhas
touch /mosquitto/senhas
mosquitto_passwd -b /mosquitto/senhas api "$MQTT_SENHA_API"
mosquitto_passwd -b /mosquitto/senhas simulador "$MQTT_SENHA_SIMULADOR"
cp /mosquitto/config/permissoes.acl /mosquitto/permissoes
chown mosquitto:mosquitto /mosquitto/senhas /mosquitto/permissoes

exec mosquitto -c /mosquitto/config/mosquitto.conf
