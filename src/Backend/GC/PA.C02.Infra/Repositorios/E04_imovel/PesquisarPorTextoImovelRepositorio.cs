using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E04_imovel;

public class PesquisarPorTextoImovelRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<ImovelModel>
{
    public async Task<(IEnumerable<ImovelModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaImovel
                .Where(i => i.Descricao.Contains(texto) || i.Tipologia.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Imoveis encontrados com sucesso", 200) :
                ([], "Nenhum imovel encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
