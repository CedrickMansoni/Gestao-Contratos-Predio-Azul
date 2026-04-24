using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Command;

public class CadastrarTipoImovel(ICadastrarRepositorio<TipoImovelModel> cadastrar)
{
    public async Task<(CadastrarTipoImovelDTO? dados, string mensagem, int codigo)> Executar(CadastrarTipoImovelDTO dto)
    {
        var model = new TipoImovelModel { Descricao = dto.TipoImovelDescricao };
        var (dado, mensagem, codigo) = await cadastrar.CadastrarAsync(model);
        if (dado is null) return (null, mensagem, codigo);
        return (dto, mensagem, codigo);
    }
}
