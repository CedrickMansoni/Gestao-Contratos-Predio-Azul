using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E09_resposta;

public class PesquisarPorIdRespostaRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<RespostaModel>
{
    public async Task<(RespostaModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var resposta = await context.TabelaResposta.FindAsync(id);
            return resposta is not null ?
                (resposta, "Resposta encontrada com sucesso", 200) :
                (null, "Resposta nao encontrada", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
