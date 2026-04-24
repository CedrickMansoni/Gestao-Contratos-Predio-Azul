using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E05_inquilino;

public class PesquisarPorIdInquilinoRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<InquilinoModel>
{
    public async Task<(InquilinoModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var inquilino = await context.TabelaInquilino.FindAsync(id);
            return inquilino is not null ?
                (inquilino, "Inquilino encontrado com sucesso", 200) :
                (null, "Inquilino nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
