using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class PesquisarTodosPerfilRepositorio(PADbContext context) : IPesquisarTodosRepositorio<PerfilModel>
{
    public async Task<(IEnumerable<PerfilModel> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaPerfil
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Perfis pesquisados com sucesso", 200) :
                ([], "Nenhum perfil encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
