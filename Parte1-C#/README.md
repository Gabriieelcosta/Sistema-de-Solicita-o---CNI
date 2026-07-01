# Parte 1 – Sistema de Solicitação de Compras (C#)

## Como executar

```bash
cd Parte1-CSharp/SolicitacaoCompras
dotnet run
```

O programa lê o arquivo `solicitacoes.txt` (na raiz do projeto), processa as linhas e pede
para escolher o critério de ordenação (item ou solicitante) antes de exibir o resultado.

## Formato do arquivo de entrada

Cada linha representa uma solicitação, com campos separados por `;`:

```
NomeSolicitante;Item;Quantidade;Prioridade
```

`Prioridade` aceita: `Baixa`, `Media` ou `Alta` (sem acento, case-insensitive).

## Lógica aplicada

- **Models/Prioridade.cs**: enum com os níveis de prioridade aceitos.
- **Models/SolicitacaoCompra.cs**: classe imutável que representa uma solicitação já
  processada (já com número de protocolo atribuído).
- **Services/GeradorProtocolo.cs**: responsável exclusivamente por gerar o número de
  protocolo sequencial no formato `COMP-0001/2026`. O contador é incrementado a cada
  chamada e o ano é fixado na criação do gerador (ano atual).
- **Services/LeitorSolicitacoes.cs**: lê o `.txt` linha a linha, valida o formato
  (4 campos, quantidade numérica, prioridade válida) e ignora linhas inválidas com um
  aviso no console, sem interromper o processamento das demais.
- **Program.cs**: orquestra a leitura do arquivo, monta a lista de solicitações,
  pergunta o critério de ordenação (`OrderBy` do LINQ) e exibe o resultado formatado.

## Decisões de organização

Separar leitura de arquivo (I/O), geração de protocolo (regra de negócio) e modelo de
dados em classes distintas facilita testes e leitura do código — cada classe tem uma
única responsabilidade.
