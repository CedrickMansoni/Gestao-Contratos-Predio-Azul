using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E06_solicitacao;

public class PesquisarPorTextoSolicitacaoRepositorio(PADbContext context) : IPesquisarPorTextoRepositorio<SolicitacaoModel>
{
    public async Task<(IEnumerable<SolicitacaoModel> dados, string mensagem, int codigo)> PesquisarPorTextoAsync(string texto, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var dados = await context.TabelaSolicitacao
                .Where(s => s.Nome.Contains(texto) || s.Telefone.Contains(texto))
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync();

            return dados.Count > 0 ?
                (dados, "Solicitacoes encontradas com sucesso", 200) :
                ([], "Nenhuma solicitacao encontrada", 404);
        }
        catch (Exception ex)
        {
            return ([], ex.ToString(), 500);
        }
    }
}
