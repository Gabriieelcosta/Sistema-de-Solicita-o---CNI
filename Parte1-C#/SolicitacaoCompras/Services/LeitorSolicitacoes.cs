using SolicitacaoCompras.Models;

namespace SolicitacaoCompras.Services;

public class LeitorSolicitacoes
{
    private readonly GeradorProtocolo _geradorProtocolo;

    public LeitorSolicitacoes(GeradorProtocolo geradorProtocolo)
    {
        _geradorProtocolo = geradorProtocolo;
    }

    public List<SolicitacaoCompra> LerArquivo(string caminhoArquivo)
    {
        var solicitacoes = new List<SolicitacaoCompra>();

        if (!File.Exists(caminhoArquivo))
        {
            Console.WriteLine($"Arquivo não encontrado: {caminhoArquivo}");
            return solicitacoes;
        }

        var linhas = File.ReadAllLines(caminhoArquivo);

        for (int i = 0; i < linhas.Length; i++)
        {
            var linha = linhas[i].Trim();

            if (string.IsNullOrWhiteSpace(linha))
                continue;

            var campos = linha.Split(';');

            if (campos.Length != 4)
            {
                Console.WriteLine($"Linha {i + 1} ignorada (formato inválido): \"{linha}\"");
                continue;
            }

            var nomeSolicitante = campos[0].Trim();
            var item = campos[1].Trim();
            var quantidadeTexto = campos[2].Trim();
            var prioridadeTexto = campos[3].Trim();

            if (!int.TryParse(quantidadeTexto, out var quantidade))
            {
                Console.WriteLine($"Linha {i + 1} ignorada (quantidade inválida): \"{linha}\"");
                continue;
            }

            if (!Enum.TryParse<Prioridade>(prioridadeTexto, ignoreCase: true, out var prioridade))
            {
                Console.WriteLine($"Linha {i + 1} ignorada (prioridade inválida, use Baixa/Media/Alta): \"{linha}\"");
                continue;
            }

            var numeroProtocolo = _geradorProtocolo.ProximoProtocolo();
            solicitacoes.Add(new SolicitacaoCompra(numeroProtocolo, nomeSolicitante, item, quantidade, prioridade));
        }

        return solicitacoes;
    }
}
