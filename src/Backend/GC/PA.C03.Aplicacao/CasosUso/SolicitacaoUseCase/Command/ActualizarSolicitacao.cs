using GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.SolicitacaoUseCase.Command;

public class ActualizarSolicitacao(
    IPesquisarPorIdRepositorio<SolicitacaoModel> pesquisarPorId,
    IActualizarRepositorio<SolicitacaoModel> actualizar)
{
    public async Task<(ActualizarSolicitacaoDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarSolicitacaoDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Solicitacao nao encontrada", 404);

        var model = new SolicitacaoModel
        {
            Nome = dto.SolicitacaoNome,
            Telefone = dto.SolicitacaoTelefone,
            Data = existente.Data,
            Estado = dto.SolicitacaoEstado
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
