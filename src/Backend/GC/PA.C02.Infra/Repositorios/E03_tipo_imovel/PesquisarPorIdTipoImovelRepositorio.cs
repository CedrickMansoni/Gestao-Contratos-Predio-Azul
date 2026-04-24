using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;

public class PesquisarPorIdTipoImovelRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<TipoImovelModel>
{
    public async Task<(TipoImovelModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var tipoImovel = await context.TabelaTipoImovel.FindAsync(id);
            return tipoImovel is not null ?
                (tipoImovel, "Tipo de imovel encontrado com sucesso", 200) :
                (null, "Tipo de imovel nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
