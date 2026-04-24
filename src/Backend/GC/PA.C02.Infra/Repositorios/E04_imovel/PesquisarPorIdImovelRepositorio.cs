using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E04_imovel;

public class PesquisarPorIdImovelRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<ImovelModel>
{
    public async Task<(ImovelModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var imovel = await context.TabelaImovel.FindAsync(id);
            return imovel is not null ?
                (imovel, "Imovel encontrado com sucesso", 200) :
                (null, "Imovel nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
