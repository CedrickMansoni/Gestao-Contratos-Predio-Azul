using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C02.Infra.Repositorios.E07_contrato;

public class PesquisarPorIdContratoRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<ContratoModel>
{
    public async Task<(ContratoModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int id, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var contrato = await context.TabelaContrato.FindAsync(id);
            return contrato is not null ?
                (contrato, "Contrato encontrado com sucesso", 200) :
                (null, "Contrato nao encontrado", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
