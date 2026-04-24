using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E09_resposta;

public class ActualizarRespostaRepositorio(PADbContext context) : IActualizarRepositorio<RespostaModel>
{
    public async Task<(RespostaModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, RespostaModel model)
    {
        try
        {
            var resposta = await context.TabelaResposta.FindAsync(id);
            if (resposta is null)
                return (null, "Resposta nao encontrada", 404);

            resposta.Resposta = model.Resposta;
            resposta.IdSolicitacao = model.IdSolicitacao;
            resposta.IdFuncionario = model.IdFuncionario;

            return await context.SaveChangesAsync() > 0 ?
                (resposta, "Resposta actualizada com sucesso", 200) :
                (null, "Nao foi possivel actualizar a resposta", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
