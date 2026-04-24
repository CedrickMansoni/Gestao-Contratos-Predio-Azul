using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class RemoverFuncionarioRepositorio(PADbContext context) : IRemoverRepositorio
{
    public async Task<(string mensagem, int codigo)> RemoverAsync(int id)
    {
        try
        {
            var funcionario = await context.TabelaFuncionario.FindAsync(id);
            if (funcionario is null)
                return ("Funcionario nao encontrado", 404);

            context.TabelaFuncionario.Remove(funcionario);
            return await context.SaveChangesAsync() > 0 ?
                ("Funcionario removido com sucesso", 200) :
                ("Nao foi possivel remover o funcionario", 500);
        }
        catch (DbUpdateException ex)
        {
            return (ex.ToString(), 500);
        }
    }
}
