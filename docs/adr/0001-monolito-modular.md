---
status: aceita
data: 2026-12-23
---

# 0001. Monólito modular com três módulos

## Contexto

O sistema recebe medições, decide o despacho e mostra o resultado. Uma pessoa vai construí-lo e operá-lo em uma VPS pequena enquanto aprende .NET. As três partes têm responsabilidades claras, mas trabalham sobre os mesmos dados e na mesma escala.

## Alternativas

1. **Monólito sem divisão interna.** É o mais rápido no começo. As regras de despacho tendem a se misturar com MQTT e banco, o que dificulta testar e explicar.
2. **Monólito modular.** Um processo, com fronteiras verificadas na compilação.
3. **Microsserviços.** Implantação e escala independentes, ao custo de rede, consistência e operação que a v1.0 não precisa pagar.

## Decisão

Monólito modular, com os projetos `Candeeiro.Ingestao`, `Candeeiro.Despacho` e `Candeeiro.Painel`, hospedados por `Candeeiro.Api`.

- Dependências permitidas: Painel → Despacho → Ingestão e Painel → Ingestão.
- Módulos conversam por interfaces em processo, sem barramento de eventos.
- Ingestão e Despacho têm, cada um, seu `DbContext` e seu esquema no mesmo banco. O Painel não grava dados.
- Simulações, casas e baterias pertencem à Ingestão, para não criar um quarto módulo.

## Consequências

- Há um só artefato para implantar, depurar e observar.
- O despacho pode ser testado sem infraestrutura.
- Dois `DbContext` exigem indicar o contexto ao criar migrações.
- Não há transação nem chave estrangeira entre os esquemas.
- Uma falha grave em um módulo derruba os três.
- Separar um módulo no futuro continua possível, mas exige trocar chamadas em processo por mensagens. A v3.0 só fará isso se um teste de carga justificar.
