using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class CadastrarSmsRepositorio(PADbContext context) : ICadastrarRepositorio<SmsModel>
{
    public async Task<(SmsModel? dado, string mensagem, int codigo)> CadastrarAsync(SmsModel model)
    {
        try
        {
            await context.TabelaSms.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "SMS cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o SMS", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
