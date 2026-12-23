# Roadmap

As versões seguem uma ordem, sem datas. Uma versão termina quando todos os seus critérios de pronto são atendidos.

## v1.0: a demo da queda

### Etapa 1: Base
API de casas e baterias, banco, Docker, CI e uma medição indo do simulador ao banco.

- [ ] Um único comando sobe banco, broker, API e simulador.
- [ ] Um teste automatizado prova que a medição publicada por MQTT chegou ao banco.
- [ ] O CI bloqueia PR com erro de compilação, teste ou formato.

### Etapa 2: Simulador
100 casas enviando geração, consumo e carga por MQTT.

- [ ] Duas simulações de 100 casas rodam ao mesmo tempo sem misturar dados.
- [ ] Medições repetidas e atrasadas são tratadas conforme RF-18 e RF-19.
- [ ] Reiniciar o broker, a API ou o simulador não exige ação manual.

### Etapa 3: Despacho e testes
- [ ] Derrubar a usina pela API faz as baterias cobrirem a falta, com o efeito visível nas medições.
- [ ] Todos os requisitos de RF-11 a RF-21 têm teste automatizado.
- [ ] A frequência simulada cai na queda e volta a 60 Hz na recuperação.
- [ ] O piso de 20% resiste a testes com cenários aleatórios.

### Etapa 4: Painel ao vivo
- [ ] Um visitante abre a demo, derruba a usina, vê a reação e religa, sem instrução externa.
- [ ] Dois navegadores têm simulações independentes.
- [ ] O painel se recupera sozinho de queda de conexão.

### Etapa 5: Publicação
- [ ] Demo no ar com HTTPS, em uma VPS pequena.
- [ ] Teste de carga executado e todos os RNF com resultado publicado, inclusive os que não atingirem a meta.
- [ ] README com números e vídeo curto.

## Versões futuras

O detalhamento em issues só acontece quando a versão anterior terminar.

| Versão | Entrega | Critérios de pronto |
|---|---|---|
| v1.1 Login | Identity, JWT e perfis operador e visitante | Operador entra e acompanha todas as simulações; visitante continua sem cadastro; testes cobrem o que cada perfil pode fazer |
| v1.2 Mapa | Casas ao vivo em um mapa com Leaflet | As 100 casas mudam de estado no mapa durante a queda; existe alternativa acessível ao mapa |
| v2.0 Orleans | Cada bateria é um grain, com 10 mil casas | Mesmo teste de carga executado na v1.x e na v2.0, com comparação publicada |
| v2.1 Previsão do tempo | Estimativa de geração solar a partir da previsão | Estimativa comparada ao gerado, com erro publicado; o sistema funciona se a fonte externa cair |
| v2.2 Preço de energia | Carregar na hora barata e descarregar na cara | Economia comparada a um cenário sem a regra; o piso de 20% continua garantido |
| v3.0 Microsserviços | Separação com RabbitMQ, somente se um teste de carga justificar | Ganho demonstrado no teste, ou ADR explicando por que o monólito foi mantido |

A simulação isolada estava prevista para a v1.1 e foi antecipada para a v1.0 ([ADR 0007](adr/0007-simulacao-isolada-sem-login.md)). A v1.1 passa a tratar só de contas e permissões.
