using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E04_imovel;

public class RemoverImovelRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var imovel = await context.TabelaImovel.FindAsync(id);
            if (imovel is null)
                return ("Imovel nao encontrado", 404);

            context.TabelaImovel.Remove(imovel);
            return await context.SaveChangesAsync() > 0 ?
                ("Imovel removido com sucesso", 200) :
                ("Nao foi possivel remover o imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
