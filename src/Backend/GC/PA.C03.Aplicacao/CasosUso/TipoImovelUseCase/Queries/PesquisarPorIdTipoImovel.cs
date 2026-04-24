using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Queries;

public class PesquisarPorIdTipoImovel(IPesquisarPorIdRepositorio<TipoImovelModel> pesquisar)
{
    public async Task<(TipoImovelDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new TipoImovelDTO { TipoImovelId = dado.Id, TipoImovelDescricao = dado.Descricao };
        return (dto, mensagem, codigo);
    }
}
