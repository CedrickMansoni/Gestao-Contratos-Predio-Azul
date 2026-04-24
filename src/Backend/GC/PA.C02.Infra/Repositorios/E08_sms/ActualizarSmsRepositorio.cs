using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E08_sms;

public class ActualizarSmsRepositorio(PADbContext context) : IActualizarRepositorio<SmsModel>
{
    public async Task<(SmsModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, SmsModel model)
    {
        try
        {
            var sms = await context.TabelaSms.FindAsync(id);
            if (sms is null)
                return (null, "SMS nao encontrado", 404);

            sms.Mensagem = model.Mensagem;
            sms.Estado = model.Estado;
            sms.Data = model.Data;
            sms.IdFuncionario = model.IdFuncionario;
            sms.IdInquilino = model.IdInquilino;

            return await context.SaveChangesAsync() > 0 ?
                (sms, "SMS actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o SMS", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
