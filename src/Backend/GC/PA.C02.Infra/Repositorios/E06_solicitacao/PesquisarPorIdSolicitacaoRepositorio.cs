using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class PesquisarPorIdSolicitacaoRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<SolicitacaoModel>
{
    public async Task<(SolicitacaoModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var solicitacao = await context.TabelaSolicitacao.FindAsync(id);
            return solicitacao is not null ?
                (solicitacao, "Solicitacao encontrada com sucesso", 200) :
                (null, "Solicitacao nao encontrada", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
