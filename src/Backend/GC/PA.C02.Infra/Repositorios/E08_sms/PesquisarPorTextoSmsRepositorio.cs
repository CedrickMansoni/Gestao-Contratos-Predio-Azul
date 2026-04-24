using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class PesquisarPorTextoSmsRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<SmsModel>
{
    public async Task<(IEnumerable<SmsModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaSms
                .Where(s => s.Mensagem.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "SMS encontrados com sucesso", 200) :
                ([], "Nenhum SMS encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
