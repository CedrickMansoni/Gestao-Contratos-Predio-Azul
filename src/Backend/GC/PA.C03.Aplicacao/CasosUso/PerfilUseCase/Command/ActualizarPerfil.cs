using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Command;

public class ActualizarPerfil(
    IPesquisarPorIdRepositorio<PerfilModel> pesquisarPorId,
    IActualizarRepositorio<PerfilModel> actualizar)
{
    public async Task<(ActualizarPerfilDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarPerfilDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Perfil nao encontrado", 404);

        var model = new PerfilModel { Descricao = dto.PerfilDescricao };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
