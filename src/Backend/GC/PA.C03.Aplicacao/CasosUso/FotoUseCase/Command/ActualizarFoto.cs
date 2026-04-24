using GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.FotoUseCase.Command;

public class ActualizarFoto(
    IPesquisarPorIdRepositorio<FotoModel> pesquisarPorId,
    IActualizarRepositorio<FotoModel> actualizar)
{
    public async Task<(ActualizarFotoDTO? dados, string mensagem, int codigo)> Executar(int id, ActualizarFotoDTO dto)
    {
        var (existente, _, _) = await pesquisarPorId.PesquisarPorIdAsync(id);
        if (existente is null) return (null, "Foto nao encontrada", 404);

        var model = new FotoModel
        {
            IdImovel = dto.FotoIdImovel,
            Ficheiro = dto.FotoFicheiro
        };
        var (dado, mensagem, codigo) = await actualizar.ActualizarAsync(id, model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
