using GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.ImovelUseCase.Command;

public class ActualizarImovel(
    IPesquisarPorIdRepositorio<ImovelModel> pesquisarPorId,
    IActualizarRepositorio<ImovelModel> actualizar)
{
    public async Task<(ActualizarImovelDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarImovelDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Imovel nao encontrado", 404);

        var model = new ImovelModel
        {
            Descricao = dto.ImovelDescricao,
            Tipologia = dto.ImovelTipologia,
            Preco = dto.ImovelPreco,
            Estado = dto.ImovelEstado,
            IdFuncionario = dto.ImovelIdFuncionario,
            IdTipoImovel = dto.ImovelIdTipoImovel
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
