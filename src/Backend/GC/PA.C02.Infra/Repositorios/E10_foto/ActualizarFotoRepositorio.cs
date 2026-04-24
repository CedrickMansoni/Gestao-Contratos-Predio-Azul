using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E10_foto;

public class ActualizarFotoRepositorio(PADbContext context) : IActualizarRepositorio<FotoModel>
{
    public async Task<(FotoModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, FotoModel model)
    {
        try
        {
            var foto = await context.TabelaFoto.FindAsync(id);
            if (foto is null)
                return (null, "Foto nao encontrada", 404);

            foto.IdImovel = model.IdImovel;
            foto.Ficheiro = model.Ficheiro;

            return await context.SaveChangesAsync() > 0 ?
                (foto, "Foto actualizada com sucesso", 200) :
                (null, "Nao foi possivel actualizar a foto", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
