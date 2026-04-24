using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E09_resposta;

public class CadastrarRespostaRepositorio(PADbContext context) : ICadastrarRepositorio<RespostaModel>
{
    public async Task<(RespostaModel? dado, string mensagem, int codigo)> CadastrarAsync(RespostaModel model)
    {
        try
        {
            await context.TabelaResposta.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Resposta cadastrada com sucesso", 201) :
                (null, "Nao foi possivel cadastrar a resposta", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
