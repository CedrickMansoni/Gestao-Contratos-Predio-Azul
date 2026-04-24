using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class RemoverPerfilRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var perfil = await context.TabelaPerfil.FindAsync(id);
            if (perfil is null)
                return ("Perfil nao encontrado", 404);

            context.TabelaPerfil.Remove(perfil);
            return await context.SaveChangesAsync() > 0 ?
                ("Perfil removido com sucesso", 200) :
                ("Nao foi possivel remover o perfil", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
