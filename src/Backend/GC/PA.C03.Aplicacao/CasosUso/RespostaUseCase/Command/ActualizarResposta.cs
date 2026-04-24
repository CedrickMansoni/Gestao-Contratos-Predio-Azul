using GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.RespostaUseCase.Command;

public class ActualizarResposta(
    IPesquisarPorIdRepositorio<RespostaModel> pesquisarPorId,
    IActualizarRepositorio<RespostaModel> actualizar)
{
    public async Task<(ActualizarRespostaDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarRespostaDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Resposta nao encontrada", 404);

        var model = new RespostaModel
        {
            Resposta = dto.RespostaTexto,
            IdSolicitacao = dto.RespostaIdSolicitacao,
            IdFuncionario = dto.RespostaIdFuncionario
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
