using GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.DTOs;
using GC.PA.C04.Dominio.Interfaces;

namespace GC.PA.C03.Aplicacao.CasosUso.PerfilUseCase.Queries;

public class PesquisarPorIdPerfil(IPesquisarPorIdRepositorio<PerfilModel> pesquisar)
{
    public async Task<(PerfilDTO? dados, string mensagem, int codigo)> Executar(int id)
    {
        var (dado, mensagem, codigo) = await pesquisar.PesquisarPorIdAsync(id);
        if (dado is null) return (null, mensagem, codigo);

        var dto = new PerfilDTO { PerfilId = dado.Id, PerfilDescricao = dado.Descricao };
        return (dto, mensagem, codigo);
    }
}
