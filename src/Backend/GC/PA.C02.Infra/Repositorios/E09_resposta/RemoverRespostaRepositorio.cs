using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E09_resposta;

public class RemoverRespostaRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var resposta = await context.TabelaResposta.FindAsync(id);
            if (resposta is null)
                return ("Resposta nao encontrada", 404);

            context.TabelaResposta.Remove(resposta);
            return await context.SaveChangesAsync() > 0 ?
                ("Resposta removida com sucesso", 200) :
                ("Nao foi possivel remover a resposta", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
