using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Queries;

public class PesquisarTodosPerfil(IPesquisarTodosRepositorio<PerfilModel> pesquisar)
{
    public async Task<(IEnumerable<PerfilDTO> dados, string mensagem, int codigo)> Executar(int pagina = 1, int quantidade = 20)
    {
        var (dados, mensagem, codigo) = await pesquisar.PesquisarTodosAsync(pagina, quantidade);
        var dtos = dados.Select(p => new PerfilDTO { PerfilId = p.Id, PerfilDescricao = p.Descricao });
        return (dtos, mensagem, codigo);
    }
}
