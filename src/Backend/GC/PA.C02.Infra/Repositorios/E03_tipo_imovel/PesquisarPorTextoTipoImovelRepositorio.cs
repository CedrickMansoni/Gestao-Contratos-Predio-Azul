using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E03_tipo_imovel;

public class PesquisarPorTextoTipoImovelRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<TipoImovelModel>
{
    public async Task<(IEnumerable<TipoImovelModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaTipoImovel
                .Where(t => t.Descricao.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Tipos de imovel encontrados com sucesso", 200) :
                ([], "Nenhum tipo de imovel encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
