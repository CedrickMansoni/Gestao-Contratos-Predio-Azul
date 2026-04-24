using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Queries;

public class PesquisarPorTextoSolicitacao(IPesquisarPorTextoRepositorio<SolicitacaoModel> pesquisar)
{
    public async Task<(IEnumerable<SolicitacaoDTO> dados, string mensagem, int codigo)> Executar(string texto, int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarPorTextoAsync(texto, pagina, quantidade);
        var dtos = dados.Select(s => new SolicitacaoDTO
        {
            SolicitacaoId = s.Id,
            SolicitacaoNome = s.Nome,
            SolicitacaoTelefone = s.Telefone,
            SolicitacaoData = s.Data,
            SolicitacaoEstado = s.Estado
        });
        return (dtos, mensagem, codigo);
    }
}
