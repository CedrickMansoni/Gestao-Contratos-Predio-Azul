using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Command;

public class ActualizarTipoImovel(
    IPesquisarPorIdRepositorio<TipoImovelModel> pesquisarPorId,
    IActualizarRepositorio<TipoImovelModel> actualizar)
{
    public async Task<(ActualizarTipoImovelDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarTipoImovelDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Tipo de imovel nao encontrado", 404);

        var model = new TipoImovelModel { Descricao = dto.TipoImovelDescricao };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
