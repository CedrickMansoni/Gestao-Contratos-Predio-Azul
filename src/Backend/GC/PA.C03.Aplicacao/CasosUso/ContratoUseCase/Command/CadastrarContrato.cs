using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Command;

public class CadastrarContrato(ICadastrarRepositorio<ContratoModel> cadastrar)
{
    public async Task<(CadastrarContratoDTO? dados, string mensagem, int codigo)> Executar(CadastrarContratoDTO dto)
    {
        var model = new ContratoModel
        {
            DataInicio = dto.ContratoDataInicio,
            DataFinal = dto.ContratoDataFinal,
            DataAssinatura = dto.ContratoDataAssinatura,
            IdFuncionario = dto.ContratoIdFuncionario,
            IdImovel = dto.ContratoIdImovel,
            IdInquilino = dto.ContratoIdInquilino
        };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
