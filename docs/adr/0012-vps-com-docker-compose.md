---
status: aceita
data: 2026-12-23
---

# 0012. VPS pequena com Docker Compose e Caddy

## Contexto

A demo tem API, simulador, broker e banco, todos em execução contínua. Ela precisa de HTTPS e WebSocket, com custo baixo e previsível.

## Alternativas

1. **VPS com Docker Compose.** O mesmo arquivo base serve para desenvolvimento e produção. Atualização, segurança e cópias ficam com o mantenedor.
2. **Plataforma gerenciada.** Menos operação, mas quatro serviços contínuos costumam sair mais caros, e nem toda plataforma aceita um broker MQTT interno.
3. **Kubernetes.** Operação desproporcional para uma máquina.
4. **Camada gratuita de nuvem.** Sem custo, mas com regras que podem mudar e risco de perder a máquina.

## Decisão

Uma VPS pequena, com referência de 2 vCPU e 4 GB de memória. Caddy recebe o tráfego e cuida dos certificados. O GitHub Actions compila as imagens, publica no GHCR e atualiza a VPS por SSH, com acionamento manual.

O provedor não está definido. Preço e disponibilidade devem ser conferidos na contratação.

## Consequências

- As imagens precisam ser compiladas para a arquitetura da VPS, x86 ou ARM.
- Há alguns segundos de indisponibilidade a cada implantação, e as simulações em andamento são interrompidas.
- Não há cópia de segurança, porque os dados são temporários e podem ser recriados.
- O sistema operacional precisa de atualizações automáticas de segurança.
- O teste de carga deve rodar nessa máquina, para que os números descrevam a demo real.
