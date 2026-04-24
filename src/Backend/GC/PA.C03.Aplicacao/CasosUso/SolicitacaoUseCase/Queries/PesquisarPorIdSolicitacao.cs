using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Queries;

public class PesquisarPorIdSolicitacao(IPesquisarPorIdRepositorio<SolicitacaoModel> pesquisar)
{
    public async Task<(SolicitacaoDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new SolicitacaoDTO
        {
            SolicitacaoId = dado.Id,
            SolicitacaoNome = dado.Nome,
            SolicitacaoTelefone = dado.Telefone,
            SolicitacaoData = dado.Data,
            SolicitacaoEstado = dado.Estado
        };
        return (dto, mensagem, codigo);
    }
}
