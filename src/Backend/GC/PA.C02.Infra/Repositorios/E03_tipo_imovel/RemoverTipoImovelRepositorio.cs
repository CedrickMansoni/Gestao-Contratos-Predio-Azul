using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;

public class RemoverTipoImovelRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var tipoImovel = await context.TabelaTipoImovel.FindAsync(id);
            if (tipoImovel is null)
                return ("Tipo de imovel nao encontrado", 404);

            context.TabelaTipoImovel.Remove(tipoImovel);
            return await context.SaveChangesAsync() > 0 ?
                ("Tipo de imovel removido com sucesso", 200) :
                ("Nao foi possivel remover o tipo de imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
