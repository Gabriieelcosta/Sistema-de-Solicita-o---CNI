namespace SolicitacaoCompras.Models;

public class SolicitacaoCompra
{
    public string NumeroProtocolo { get; }
    public string NomeSolicitante { get; }
    public string Item { get; }
    public int Quantidade { get; }
    public Prioridade Prioridade { get; }

    public SolicitacaoCompra(string numeroProtocolo, string nomeSolicitante, string item, int quantidade, Prioridade prioridade)
    {
        NumeroProtocolo = numeroProtocolo;
        NomeSolicitante = nomeSolicitante;
        Item = item;
        Quantidade = quantidade;
        Prioridade = prioridade;
    }

    public override string ToString()
    {
        return $"{NumeroProtocolo,-14} | {NomeSolicitante,-20} | {Item,-15} | Qtde: {Quantidade,-5} | Prioridade: {Prioridade}";
    }
}
