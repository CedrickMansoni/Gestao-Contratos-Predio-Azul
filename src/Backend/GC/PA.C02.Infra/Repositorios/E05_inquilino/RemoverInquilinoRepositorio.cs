using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class RemoverInquilinoRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var inquilino = await context.TabelaInquilino.FindAsync(id);
            if (inquilino is null)
                return ("Inquilino nao encontrado", 404);

            context.TabelaInquilino.Remove(inquilino);
            return await context.SaveChangesAsync() > 0 ?
                ("Inquilino removido com sucesso", 200) :
                ("Nao foi possivel remover o inquilino", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
