using GC.PA.C02.Infra.Data;
using GC.PA.C04.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GC.PA.C02.Infra.Repositorios.E07_contrato;

public class ActualizarContratoRepositorio(PADbContext context) : IActualizarRepositorio<ContratoModel>
{
    public async Task<(ContratoModel? dado, string mensagem, int codigo)> ActualizarAsync(int id, ContratoModel model)
    {
        try
        {
            var contrato = await context.TabelaContrato.FindAsync(id);
            if (contrato is null)
                return (null, "Contrato nao encontrado", 404);

            contrato.DataInicio = model.DataInicio;
            contrato.DataFinal = model.DataFinal;
            contrato.DataAssinatura = model.DataAssinatura;
            contrato.IdFuncionario = model.IdFuncionario;
            contrato.IdImovel = model.IdImovel;
            contrato.IdInquilino = model.IdInquilino;

            return await context.SaveChangesAsync() > 0 ?
                (contrato, "Contrato actualizado com sucesso", 200) :
                (null, "Nao foi possivel actualizar o contrato", 500);
        }
        catch (DbUpdateException ex)
        {
            return (null, ex.ToString(), 500);
        }
    }
}
