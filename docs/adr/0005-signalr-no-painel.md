---
status: aceita
data: 2026-12-23
---

# 0005. SignalR no painel ao vivo

## Contexto

O painel recebe um retrato da simulação a cada segundo, com o balanço e as 100 casas. Cada visitante só pode receber a própria simulação. As ações do visitante são poucas e cabem em requisições HTTP.

## Alternativas

1. **Consultas periódicas.** Simples e robusta. Repete requisições e soma o intervalo de consulta ao atraso.
2. **Server-Sent Events.** Atende bem ao fluxo em um só sentido e tem suporte no ASP.NET Core 10. Grupos, presença e recuperação ficariam por conta do projeto.
3. **WebSocket puro.** Controle total, com protocolo, reconexão e grupos feitos à mão.
4. **SignalR.** Traz grupos, reconexão no cliente e eventos de conexão. Exige biblioteca própria no navegador.

## Decisão

SignalR, com um grupo por simulação. O servidor envia o retrato completo, não só as diferenças. Comandos continuam na API REST.

## Consequências

- O isolamento entre visitantes usa os grupos, e a presença usa os eventos de conexão.
- Após uma reconexão, o próximo retrato já traz o estado inteiro. Não é preciso recuperar mensagens perdidas.
- O retrato completo gasta mais banda que o envio de diferenças. O tamanho será medido no teste de carga.
- SSE também resolveria. SignalR foi escolhido pelos grupos, pela presença e por ser um dos conceitos de .NET que o projeto quer exercitar.
- Mais de uma instância da API exigiria um mecanismo para distribuir as mensagens entre elas.
