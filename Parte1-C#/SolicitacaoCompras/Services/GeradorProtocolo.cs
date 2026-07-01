namespace SolicitacaoCompras.Services;

public class GeradorProtocolo
{
    private int _sequencial;
    private readonly int _ano;

    public GeradorProtocolo(int ano)
    {
        _ano = ano;
        _sequencial = 0;
    }

    public string ProximoProtocolo()
    {
        _sequencial++;
        return $"COMP-{_sequencial:D4}/{_ano}";
    }
}
