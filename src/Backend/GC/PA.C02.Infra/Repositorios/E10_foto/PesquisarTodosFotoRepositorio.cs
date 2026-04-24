using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E10_foto;

public class PesquisarTodosFotoRepositorio(PADbContext context) : IPesquisarTodosRepositorio<FotoModel>
{
    public async Task<(IEnumerable<FotoModel> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaFoto
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Fotos pesquisadas com sucesso", 200) :
                ([], "Nenhuma foto encontrada", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
