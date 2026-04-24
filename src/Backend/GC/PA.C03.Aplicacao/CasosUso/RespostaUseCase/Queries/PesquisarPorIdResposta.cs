using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Queries;

public class PesquisarPorIdResposta(IPesquisarPorIdRepositorio<RespostaModel> pesquisar)
{
    public async Task<(RespostaDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new RespostaDTO
        {
            RespostaId = dado.Id,
            RespostaTexto = dado.Resposta,
            RespostaIdSolicitacao = dado.IdSolicitacao,
            RespostaIdFuncionario = dado.IdFuncionario,
            RespostaFuncionario = dado.Funcionario?.Nome ?? string.Empty
        };
        return (dto, mensagem, codigo);
    }
}
