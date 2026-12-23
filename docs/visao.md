# Visão

Candeeiro (nome provisório) é uma usina virtual: um sistema que coordena casas com painel solar e bateria como se fossem uma usina só.

## Problema

Quando uma usina sai do ar, falta energia até que outra fonte assuma. Baterias residenciais poderiam cobrir parte dessa falta, mas cada uma, sozinha, é pequena demais para fazer diferença. Para que ajudem, alguém precisa saber quanta carga cada bateria tem, decidir quais descarregam e com que potência, e refazer essa conta continuamente enquanto casas perdem o sinal e medições chegam fora de ordem.

Esse trabalho é difícil de enxergar. O Candeeiro o torna visível: a pessoa clica em "derrubar usina" e acompanha 100 casas segurarem a rede ao vivo.

## Público

| Quem | O que procura |
|---|---|
| Visitante da demo | Entender em poucos minutos o que é uma usina virtual, sem cadastro |
| Pessoa que avalia o portfólio | Ver código, decisões e números que se sustentem numa conversa técnica |
| Pessoa que estuda .NET, IoT ou energia | Um exemplo pequeno, em português, que rode com um comando |
| Mantenedor | Aprender .NET construindo um sistema completo |

## Objetivos

1. Mostrar a queda da usina, a reação das baterias e a recuperação em uma única tela.
2. Dar a cada visitante uma simulação própria, para que um não interfira no que o outro vê.
3. Tratar três falhas comuns em sistemas com dispositivos: medição atrasada, medição repetida e casa que some da rede.
4. Registrar as decisões relevantes com as alternativas descartadas.
5. Publicar desempenho medido, com o método descrito.

## Fora de escopo da v1.0

- Login, contas e perfis (v1.1).
- Mapa das casas (v1.2).
- Orleans e 10 mil casas (v2.0).
- Previsão do tempo (v2.1) e preço de energia (v2.2).
- Microsserviços e RabbitMQ (v3.0, se houver justificativa).
- Equipamentos reais: todas as casas são simuladas.
- Modelo elétrico detalhado. A demo usa o balanço de potência e uma frequência simulada, com fins didáticos ([ADR 0011](adr/0011-balanco-em-kw-e-frequencia-simulada.md)). Tensão, perdas e proteção não são calculadas.

## Métricas de sucesso

As metas técnicas ficam em [requisitos.md](requisitos.md). Aqui estão as que dizem se o projeto cumpriu seu papel.

| Métrica | Meta | Resultado |
|---|---|---|
| Demo pública acessível sem cadastro | Sim | a medir |
| Pessoas de fora que explicam o que viram após usar a demo sem ajuda | 4 de 5 | a medir |
| Comandos para rodar tudo localmente, depois de clonar | 1 | a medir |
| Requisitos não funcionais com resultado publicado no README | todos | a medir |
| Decisões relevantes com ADR | todas | a medir |
| Conceitos de .NET do backlog que o mantenedor consegue explicar usando o código | todos os da v1.0 | a medir |
