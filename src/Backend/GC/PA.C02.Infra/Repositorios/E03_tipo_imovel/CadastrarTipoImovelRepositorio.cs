using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;

public class CadastrarTipoImovelRepositorio(PADbContext context) : ICadastrarRepositorio<TipoImovelModel>
{
    public async Task<(TipoImovelModel? dado, string mensagem, int codigo)> CadastrarAsync(TipoImovelModel model)
    {
        try
        {
            await context.TabelaTipoImovel.AddAsync(model);
            return await context.SaveChangesAsync() > 0 ?
                (model, "Tipo de imovel cadastrado com sucesso", 201) :
                (null, "Nao foi possivel cadastrar o tipo de imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
