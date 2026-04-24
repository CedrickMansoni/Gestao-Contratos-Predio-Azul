using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E02_Funcionario;

public class PesquisarPorTextoFuncionarioRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<FuncionarioModel>
{
    public async Task<(IEnumerable<FuncionarioModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaFuncionario
                .Where(f => f.Telefone.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Funcionarios encontrados com sucesso", 200) :
                ([], "Nenhum funcionario encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
