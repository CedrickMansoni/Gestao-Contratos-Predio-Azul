using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E07_contrato;

public class CadastrarContratoRepositorio(PADbContext context) : ICadastrarRepositorio<ContratoModel>
{
    public async Task<(ContratoModel? dado, string mensagem, int codigo)> CadastrarAsync(ContratoModel model)
    {
        try
        {
            await context.TabelaContrato.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Contrato cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o contrato", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
