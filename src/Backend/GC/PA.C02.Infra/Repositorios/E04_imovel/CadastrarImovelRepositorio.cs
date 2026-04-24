using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E04_imovel;

public class CadastrarImovelRepositorio(PADbContext context) : ICadastrarRepositorio<ImovelModel>
{
    public async Task<(ImovelModel? dado, string mensagem, int codigo)> CadastrarAsync(ImovelModel model)
    {
        try
        {
            await context.TabelaImovel.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Imovel cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
