using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class ActualizarPerfilRepositorio(PADbContext context) : IActualizarRepositorio<PerfilModel>
{
    public async Task<(PerfilModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, PerfilModel model)
    {
        try
        {
            var perfil = await context.TabelaPerfil.FindAsync(id);
            if (perfil is null)
                return (null, "Perfil nao encontrado", 404);

            perfil.Descricao = model.Descricao;

            return await context.SaveChangesAsync() > 0 ?
                (perfil, "Perfil actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o perfil", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
