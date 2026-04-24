using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class PesquisarTodosInquilinoRepositorio(PADbContext context) : IPesquisarTodosRepositorio<InquilinoModel>
{
    public async Task<(IEnumerable<InquilinoModel> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaInquilino
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Inquilinos pesquisados com sucesso", 200) :
                ([], "Nenhum inquilino encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
