using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Queries;

public class PesquisarPorIdContrato(IPesquisarPorIdRepositorio<ContratoModel> pesquisar)
{
    public async Task<(ContratoDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new ContratoDTO
        {
            ContratoId = dado.Id,
            ContratoDataInicio = dado.DataInicio,
            ContratoDataFinal = dado.DataFinal,
            ContratoDataAssinatura = dado.DataAssinatura,
            ContratoIdFuncionario = dado.IdFuncionario,
            ContratoFuncionario = dado.Funcionario?.Nome ?? string.Empty,
            ContratoIdImovel = dado.IdImovel,
            ContratoImovel = dado.Imovel?.Descricao ?? string.Empty,
            ContratoIdInquilino = dado.IdInquilino,
            ContratoInquilino = dado.Inquilino?.Nome ?? string.Empty
        };
        return (dto, mensagem, codigo);
    }
}
