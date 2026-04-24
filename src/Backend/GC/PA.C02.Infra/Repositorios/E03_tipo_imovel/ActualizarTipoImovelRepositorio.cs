using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;

public class ActualizarTipoImovelRepositorio(PADbContext context) : IActualizarRepositorio<TipoImovelModel>
{
    public async Task<(TipoImovelModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, TipoImovelModel model)
    {
        try
        {
            var tipoImovel = await context.TabelaTipoImovel.FindAsync(id);
            if (tipoImovel is null)
                return (null, "Tipo de imovel nao encontrado", 404);

            tipoImovel.Descricao = model.Descricao;

            return await context.SaveChangesAsync() > 0 ?
                (tipoImovel, "Tipo de imovel actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o tipo de imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
