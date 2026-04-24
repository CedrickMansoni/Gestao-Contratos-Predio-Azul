using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class ActualizarSolicitacaoRepositorio(PADbContext context) : IActualizarRepositorio<SolicitacaoModel>
{
    public async Task<(SolicitacaoModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, SolicitacaoModel model)
    {
        try
        {
            var solicitacao = await context.TabelaSolicitacao.FindAsync(id);
            if (solicitacao is null)
                return (null, "Solicitacao nao encontrada", 404);

            solicitacao.Nome = model.Nome;
            solicitacao.Telefone = model.Telefone;
            solicitacao.Data = model.Data;
            solicitacao.Estado = model.Estado;

            return await context.SaveChangesAsync() > 0 ?
                (solicitacao, "Solicitacao actualizada com sucesso", 200) :
                (null, "Nao foi possivel actualizar a solicitacao", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
