using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class CadastrarSolicitacaoRepositorio(PADbContext context) : ICadastrarRepositorio<SolicitacaoModel>
{
    public async Task<(SolicitacaoModel? dado, string mensagem, int codigo)> CadastrarAsync(SolicitacaoModel model)
    {
        try
        {
            await context.TabelaSolicitacao.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Solicitacao cadastrada com sucesso", 201) :
                (null, "Nao foi possivel cadastrar a solicitacao", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
