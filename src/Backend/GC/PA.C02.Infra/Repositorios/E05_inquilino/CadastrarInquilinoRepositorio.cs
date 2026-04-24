using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class CadastrarInquilinoRepositorio(PADbContext context) : ICadastrarRepositorio<InquilinoModel>
{
    public async Task<(InquilinoModel? dado, string mensagem, int codigo)> CadastrarAsync(InquilinoModel model)
    {
        try
        {
            await context.TabelaInquilino.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Inquilino cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o inquilino", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
