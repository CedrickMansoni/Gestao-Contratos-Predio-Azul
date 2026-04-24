using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class RemoverSolicitacaoRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var solicitacao = await context.TabelaSolicitacao.FindAsync(id);
            if (solicitacao is null)
                return ("Solicitacao nao encontrada", 404);

            context.TabelaSolicitacao.Remove(solicitacao);
            return await context.SaveChangesAsync() > 0 ?
                ("Solicitacao removida com sucesso", 200) :
                ("Nao foi possivel remover a solicitacao", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
