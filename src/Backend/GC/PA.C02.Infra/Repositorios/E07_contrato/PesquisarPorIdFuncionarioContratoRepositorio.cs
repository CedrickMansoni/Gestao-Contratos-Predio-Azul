using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E07_contrato;

public class PesquisarPorIdFuncionarioContratoRepositorio(PADbContext context) : IPesquisarPorIdRepositorio<ContratoModel>
{
    public async Task<(ContratoModel? dado, string mensagem, int codigo)> PesquisarPorIdAsync(int idFuncionario, int pagina = 1, int quantidade = 20)
    {
        try
        {
            var contrato = await context.TabelaContrato
                .Where(c => c.IdFuncionario == idFuncionario)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .FirstOrDefaultAsync();

            return contrato is not null ?
                (contrato, "Contrato encontrado com sucesso", 200) :
                (null, "Nenhum contrato encontrado para este funcionario", 404);
        }
        catch (Exception ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
