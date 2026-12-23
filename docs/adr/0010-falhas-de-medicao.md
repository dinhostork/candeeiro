---
status: aceita
data: 2026-12-23
---

# 0010. Tratamento de falhas de medição

## Contexto

A entrega com QoS 1 pode repetir mensagens. Filas e reconexões podem atrasá-las. Uma casa também pode parar de enviar. O despacho não pode decidir com dados errados nem parar por causa de uma casa.

## Alternativas para identificar repetição

1. **Número de sequência por casa.** Mostra lacunas, mas recomeça quando o simulador reinicia e pode descartar medições novas.
2. **Identificador único por mensagem.** Exige guardar os já vistos.
3. **Casa e horário da medição.** Já existe na mensagem, resiste a reinícios e serve de chave primária.

## Alternativas para casa sem sinal

1. **Manter o último valor.** O despacho contaria com uma bateria que talvez não responda.
2. **Manter só o consumo no balanço.** É mais conservador, mas usa um valor cada vez mais velho.
3. **Retirar a casa do balanço e do despacho.** Simples e coerente com uma casa desligada da rede.

## Decisão

- **Repetida:** mesma casa e mesmo `medida_em`. É descartada em memória e, como garantia, pela chave primária.
- **Atrasada:** anterior à última aplicada, ou com mais de 10 segundos. É gravada com `atrasada = true` e não altera o estado.
- **Inválida:** horário mais de 5 segundos no futuro, valor fora da faixa ou casa desconhecida. É descartada e contada.
- **Sem sinal:** 10 segundos sem medição válida, o que equivale a cinco envios. A casa sai do balanço e do despacho até enviar outra medição válida.

## Consequências

- O despacho usa medições com no máximo 10 segundos.
- Se a casa continuar consumindo sem sinal, o balanço subestima o consumo. O painel mostra quantas casas estão fora da conta.
- Os relógios da API e do simulador precisam estar próximos. Na v1.0, ambos rodam na mesma máquina.
- O simulador precisa saber provocar cada falha, para que os testes cubram o caminho inteiro.
