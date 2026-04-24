using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class PesquisarTodosSolicitacaoRepositorio(PADbContext context) : IPesquisarTodosRepositorio<SolicitacaoModel>
{
    public async Task<(IEnumerable<SolicitacaoModel> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaSolicitacao
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Solicitacoes pesquisadas com sucesso", 200) :
                ([], "Nenhuma solicitacao encontrada", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
