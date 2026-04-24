using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E10_foto;

public class RemoverFotoRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var foto = await context.TabelaFoto.FindAsync(id);
            if (foto is null)
                return ("Foto nao encontrada", 404);

            context.TabelaFoto.Remove(foto);
            return await context.SaveChangesAsync() > 0 ?
                ("Foto removida com sucesso", 200) :
                ("Nao foi possivel remover a foto", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
