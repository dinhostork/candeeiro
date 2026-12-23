---
status: aceita
data: 2026-12-23
---

# 0006. Orleans adiado para a v2.0

## Contexto

Orleans combina com o domínio: cada bateria poderia ser um grain, com estado e identidade próprios. A v1.0 coordena até 1.000 casas em uma máquina, e o mantenedor está começando em .NET.

## Alternativas

1. **Orleans desde a v1.0.** Evita uma migração, mas soma o modelo de atores ao aprendizado de C#, ASP.NET Core e EF Core, sem carga que o exija.
2. **Não usar Orleans.** Mantém a simplicidade e abre mão de comparar as duas abordagens.
3. **Adiar para a v2.0.** Primeiro uma versão simples e medida, depois a comparação.

## Decisão

Adiar. A v1.0 guarda o estado das casas em um dicionário em memória, em uma única instância. A v2.0 leva cada bateria para um grain, com 10 mil casas.

## Consequências

- A comparação da v2.0 terá uma linha de base real, com o mesmo teste de carga.
- O cálculo do despacho, por ser função pura, deve ser reaproveitado.
- O acesso ao estado das casas passa por uma interface, o que reduz a mudança futura.
- Até lá, a API não escala horizontalmente.
- Se a v1.x já suportar 10 mil casas, a v2.0 deve dizer isso no resultado.
