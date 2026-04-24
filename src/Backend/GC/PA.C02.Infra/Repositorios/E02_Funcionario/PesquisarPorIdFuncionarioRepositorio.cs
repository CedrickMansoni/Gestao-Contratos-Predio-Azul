using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class PesquisarPorIdFuncionarioRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<FuncionarioModel>
{
    public async Task<(FuncionarioModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var funcionario = await context.TabelaFuncionario.FindAsync(id);
            return funcionario is not null ?
                (funcionario, "Funcionario encontrado com sucesso", 200) :
                (null, "Funcionario nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
