# Avaliação Técnica – Automação de Processos

Solução das duas partes da avaliação: um sistema de solicitação de compras em C#
(console) e um formulário de solicitação de serviços internos em JavaScript/HTML.

## Parte 1 – C# (Sistema de Solicitação de Compras)

**Como executar:**
```bash
cd "Parte1-C#/SolicitacaoCompras"
dotnet run
```

**Lógica aplicada:**
- O programa lê `solicitacoes.txt` (linhas no formato `NomeSolicitante;Item;Quantidade;Prioridade`),
  ignorando e avisando sobre linhas mal formatadas em vez de travar.
- Cada linha válida vira um objeto `SolicitacaoCompra`, com número de protocolo gerado
  automaticamente e sequencialmente pela classe `GeradorProtocolo`, no formato `COMP-0001/2026`.
- Todas as solicitações ficam em uma `List<SolicitacaoCompra>`.
- Ao final, o programa pergunta se você quer ordenar por **Item** ou por **Solicitante**
  (usando `OrderBy` do LINQ) e exibe a lista formatada.
- Código dividido em `Models` (dados) e `Services` (leitura do arquivo e geração de
  protocolo), separando responsabilidades.

## Parte 2 – JavaScript (Formulário de Solicitação de Serviços Internos)

**Como executar:** abra `Parte2-JavaScript/index.html` diretamente no navegador.

**Lógica aplicada:**
- O formulário tem 4 campos: nome do solicitante, tipo de serviço, descrição e setor.
- Ao clicar em **Enviar**, o JavaScript intercepta o envio (`preventDefault`) e valida
  se todos os campos foram preenchidos.
- Se faltar algum campo, exibe uma mensagem de erro dizendo exatamente quais campos
  faltam.
- Se estiver tudo certo, esconde o erro e monta dinamicamente (via DOM) um resumo da
  solicitação logo abaixo do formulário.
