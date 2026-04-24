using GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ContratoUseCase.Queries;

public class PesquisarTodosContrato(IPesquisarTodosRepositorio<ContratoModel> pesquisar)
{
    public async Task<(IEnumerable<ContratoDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);
        var dtos = dados.Select(c => new ContratoDTO
        {
            ContratoId = c.Id,
            ContratoDataInicio = c.DataInicio,
            ContratoDataFinal = c.DataFinal,
            ContratoDataAssinatura = c.DataAssinatura,
            ContratoIdFuncionario = c.IdFuncionario,
            ContratoFuncionario = c.Funcionario?.Nome ?? string.Empty,
            ContratoIdImovel = c.IdImovel,
            ContratoImovel = c.Imovel?.Descricao ?? string.Empty,
            ContratoIdInquilino = c.IdInquilino,
            ContratoInquilino = c.Inquilino?.Nome ?? string.Empty
        });
        return (dtos, mensagem, codigo);
    }
}
