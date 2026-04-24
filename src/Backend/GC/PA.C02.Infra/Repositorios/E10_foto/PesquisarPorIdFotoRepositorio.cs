using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E10_foto;

public class PesquisarPorIdFotoRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<FotoModel>
{
    public async Task<(FotoModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var foto = await context.TabelaFoto.FindAsync(id);
            return foto is not null ?
                (foto, "Foto encontrada com sucesso", 200) :
                (null, "Foto nao encontrada", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
