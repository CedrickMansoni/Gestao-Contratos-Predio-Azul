using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E07_contrato;

public class RemoverContratoRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var contrato = await context.TabelaContrato.FindAsync(id);
            if (contrato is null)
                return ("Contrato nao encontrado", 404);

            context.TabelaContrato.Remove(contrato);
            return await context.SaveChangesAsync() > 0 ?
                ("Contrato removido com sucesso", 200) :
                ("Nao foi possivel remover o contrato", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
