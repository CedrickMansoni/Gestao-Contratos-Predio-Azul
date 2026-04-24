using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Queries;

public class PesquisarPorTextoResposta(IPesquisarPorTextoRepositorio<RespostaModel> pesquisar)
{
    public async Task<(IEnumerable<RespostaDTO> dados, string mensagem, int codigo)> Executar(string texto, int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarPorTextoAsync(texto, pagina, quantidade);
        var dtos = dados.Select(r => new RespostaDTO
        {
            RespostaId = r.Id,
            RespostaTexto = r.Resposta,
            RespostaIdSolicitacao = r.IdSolicitacao,
            RespostaIdFuncionario = r.IdFuncionario,
            RespostaFuncionario = r.Funcionario?.Nome ?? string.Empty
        });
        return (dtos, mensagem, codigo);
    }
}
