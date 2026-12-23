---
status: aceita
data: 2026-12-23
---

# 0004. Medições em uma tabela comum do PostgreSQL

## Contexto

Cada simulação gera cerca de 50 medições por segundo e dura no máximo 30 minutos, o que dá até 90 mil linhas. Depois, os dados são apagados. Com 10 simulações, o total simultâneo fica abaixo de 1 milhão de linhas. As consultas pedem as medições recentes de uma casa.

## Alternativas

1. **Tabela comum no PostgreSQL.** Não acrescenta tecnologia. Precisa de gravação em lote e limpeza.
2. **TimescaleDB.** Oferece partição por tempo, compressão e retenção. São vantagens para histórico longo, que não existe aqui.
3. **Banco de séries temporais separado, como InfluxDB.** Traz outra linguagem de consulta e outro serviço para operar.
4. **Só memória.** É a mais simples, mas perde a verificação do teste de carga, os detalhes por casa e boa parte do aprendizado de EF Core.

## Decisão

Uma tabela `medicao` no PostgreSQL, com chave primária `(casa_id, medida_em)`.

- O último estado de cada casa fica em memória. O despacho e o painel não consultam medições no banco.
- As medições passam por uma fila limitada (`Channel<T>`) e são gravadas em lotes, a cada 500 ms ou 500 itens.
- A gravação usa SQL com `ON CONFLICT DO NOTHING`. O restante do acesso usa EF Core.
- Os dados são apagados quando a simulação termina.

## Consequências

- O ciclo de despacho não depende da velocidade do banco.
- Se a API cair, as medições que ainda estavam na fila se perdem. Isso é aceitável, porque novas medições chegam em 2 segundos.
- Se o banco ficar lento, a fila enche e a API demora a confirmar mensagens ao broker. O teste de carga deve observar esse ponto.
- Se uma versão futura guardar histórico longo, esta decisão deve ser revista.
