using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Command;

public class ActualizarContrato(
    IPesquisarPorIdRepositorio<ContratoModel> pesquisarPorId,
    IActualizarRepositorio<ContratoModel> actualizar)
{
    public async Task<(ActualizarContratoDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarContratoDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Contrato nao encontrado", 404);

        var model = new ContratoModel
        {
            DataInicio = dto.ContratoDataInicio,
            DataFinal = dto.ContratoDataFinal,
            DataAssinatura = dto.ContratoDataAssinatura,
            IdFuncionario = dto.ContratoIdFuncionario,
            IdImovel = dto.ContratoIdImovel,
            IdInquilino = dto.ContratoIdInquilino
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
