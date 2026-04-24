using GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.TipoImovelUseCase.Queries;

public class PesquisarTodosTipoImovel(IPesquisarTodosRepositorio<TipoImovelModel> pesquisar)
{
    public async Task<(IEnumerable<TipoImovelDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);
        var dtos = dados.Select(t => new TipoImovelDTO { TipoImovelId = t.Id, TipoImovelDescricao = t.Descricao });
        return (dtos, mensagem, codigo);
    }
}
