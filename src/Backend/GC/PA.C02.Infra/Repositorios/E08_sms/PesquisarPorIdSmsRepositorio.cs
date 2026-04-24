using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class PesquisarPorIdSmsRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<SmsModel>
{
    public async Task<(SmsModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var sms = await context.TabelaSms.FindAsync(id);
            return sms is not null ?
                (sms, "SMS encontrado com sucesso", 200) :
                (null, "SMS nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
