using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E04_imovel;

public class ActualizarImovelRepositorio(PADbContext context) : IActualizarRepositorio<ImovelModel>
{
    public async Task<(ImovelModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, ImovelModel model)
    {
        try
        {
            var imovel = await context.TabelaImovel.FindAsync(id);
            if (imovel is null)
                return (null, "Imovel nao encontrado", 404);

            imovel.Descricao = model.Descricao;
            imovel.Tipologia = model.Tipologia;
            imovel.Preco = model.Preco;
            imovel.Estado = model.Estado;
            imovel.IdFuncionario = model.IdFuncionario;
            imovel.IdTipoImovel = model.IdTipoImovel;

            return await context.SaveChangesAsync() > 0 ?
                (imovel, "Imovel actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o imovel", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
