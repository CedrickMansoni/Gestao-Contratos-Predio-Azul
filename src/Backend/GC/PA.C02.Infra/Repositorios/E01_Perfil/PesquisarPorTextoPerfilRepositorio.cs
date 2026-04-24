using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E01_Perfil;

public class PesquisarPorTextoPerfilRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<PerfilModel>
{
    public async Task<(IEnumerable<PerfilModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaPerfil
                .Where(p => p.Descricao.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Perfis encontrados com sucesso", 200) :
                ([], "Nenhum perfil encontrado", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
