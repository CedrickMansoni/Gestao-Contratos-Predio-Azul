using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class PesquisarTodosSmsRepositorio(PADbContext context) : IPesquisarTodosRepositorio<SmsModel>
{
    public async Task<(IEnumerable<SmsModel> dados, string mensagem, int codigo)> PesquisarTodosAsync(int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaSms
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "SMS pesquisados com sucesso", 200) :
                ([], "Nenhum SMS encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
