using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class RemoverSmsRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var sms = await context.TabelaSms.FindAsync(id);
            if (sms is null)
                return ("SMS nao encontrado", 404);

            context.TabelaSms.Remove(sms);
            return await context.SaveChangesAsync() > 0 ?
                ("SMS removido com sucesso", 200) :
                ("Nao foi possivel remover o SMS", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
