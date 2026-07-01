using SolicitacaoCompras.Models;
using SolicitacaoCompras.Services;

var caminhoArquivo = "solicitacoes.txt";

var geradorProtocolo = new GeradorProtocolo(DateTime.Now.Year);
var leitor = new LeitorSolicitacoes(geradorProtocolo);

List<SolicitacaoCompra> solicitacoes = leitor.LerArquivo(caminhoArquivo);

if (solicitacoes.Count == 0)
{
    Console.WriteLine("Nenhuma solicitação válida foi carregada.");
    return;
}

Console.WriteLine($"\n{solicitacoes.Count} solicitação(ões) carregada(s) com sucesso.\n");

Console.WriteLine("Ordenar solicitações por:");
Console.WriteLine("1 - Item");
Console.WriteLine("2 - Solicitante");
Console.Write("Escolha uma opção: ");
var opcao = Console.ReadLine();

List<SolicitacaoCompra> solicitacoesOrdenadas = opcao == "2"
    ? solicitacoes.OrderBy(s => s.NomeSolicitante).ToList()
    : solicitacoes.OrderBy(s => s.Item).ToList();

var criterio = opcao == "2" ? "SOLICITANTE" : "ITEM";
Console.WriteLine($"\n=== SOLICITAÇÕES DE COMPRA (ordenado por {criterio}) ===\n");

foreach (var solicitacao in solicitacoesOrdenadas)
{
    Console.WriteLine(solicitacao);
}
